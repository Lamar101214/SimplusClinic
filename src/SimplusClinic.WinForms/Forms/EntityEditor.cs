using System.ComponentModel.DataAnnotations;
using System.Reflection;
using SimplusClinic.Application;
using SimplusClinic.Domain;

namespace SimplusClinic.WinForms;

internal sealed class EntityEditor<T> : Form where T : Entity
{
    private readonly T entity;
    private readonly EntityService<T> service;
    private readonly AppServices services;
    private readonly bool readOnly;

    private readonly Dictionary<string, Control> inputs = [];

    private readonly Label status = Theme.Label("* Required fields", 10, Theme.Muted);
    private readonly Button save = Theme.Button("Save changes");

    // Debounces live schedule conflict checks while the user edits appointment fields
    private readonly System.Windows.Forms.Timer debounce = new() { Interval = 400 };
    private CancellationTokenSource? check;
    private readonly CancellationTokenSource lifetime = new();

    private int generation;
    private bool saving;

    public EntityEditor(
        T value,
        EntityService<T> service,
        AppServices services,
        bool readOnly = false)
    {
        entity = value;
        this.service = service;
        this.services = services;
        this.readOnly = readOnly;

        Theme.Apply(this);

        Text = (readOnly
            ? "View"
            : entity.Id == 0
                ? "Add"
                : "Edit") + " " + typeof(T).Name;

        ClientSize = new Size(950, 800);
        MinimumSize = new Size(800, 650);
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;

        // Top-level 4-row grid: header title, scrollable form fields, validation/conflict banner, and action buttons
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            RowCount = 4,
            ColumnCount = 1
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        layout.Controls.Add(
            Theme.Label(Text + (entity.Id > 0 ? "  #" + entity.Id : ""), 20),
            0,
            0);

        var scroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true
        };

        // Two-column responsive field grid built dynamically from EditorFields metadata
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            GrowStyle = TableLayoutPanelGrowStyle.AddRows,
            Padding = new Padding(0, 4, 12, 10)
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        int i = 0;

        foreach (var spec in EditorFields.For(typeof(T)))
        {
            var property = typeof(T).GetProperty(spec.Property)!;
            Control input = CreateInput(spec, property.GetValue(entity));

            input.Name = spec.Property;
            input.AccessibleName = spec.Label;
            input.Dock = DockStyle.Top;
            input.Enabled = !readOnly;

            // Mirror [StringLength] data annotations onto TextBox.MaxLength
            if (input is TextBox text)
            {
                text.MaxLength = property
                    .GetCustomAttribute<StringLengthAttribute>()
                    ?.MaximumLength ?? 250;
            }

            inputs.Add(spec.Property, input);

            int cellHeight = spec.Kind switch
            {
                FieldKind.Address => 560,
                FieldKind.Multiline => 150,
                _ => 84
            };

            var cell = new Panel
            {
                Dock = DockStyle.Fill,
                Height = cellHeight,
                MinimumSize = new Size(0, cellHeight),
                Margin = new Padding(0, 0, 18, 8)
            };

            var label = Theme.Label(spec.Label, 10, Theme.Muted);
            label.Dock = DockStyle.Top;
            label.Height = 26;
            label.AutoSize = false;

            cell.Controls.Add(input);
            cell.Controls.Add(label);

            // Span both grid columns when rendering the full Philippine address selector
            if (spec.Kind == FieldKind.Address)
            {
                if (i % 2 != 0)
                    i++;

                fields.Controls.Add(cell, 0, i / 2);
                fields.SetColumnSpan(cell, 2);
                i += 2;
            }
            else
            {
                fields.Controls.Add(cell, i % 2, i / 2);
                i++;
            }

            // Wire change notifications for live appointment conflict checking
            if (input is TextBox tb)
                tb.TextChanged += Changed;

            if (input is ComboBox cb)
                cb.SelectedIndexChanged += Changed;

            if (input is DateTimePicker dp)
                dp.ValueChanged += Changed;
        }

        scroll.Controls.Add(fields);
        layout.Controls.Add(scroll, 0, 1);

        status.Dock = DockStyle.Fill;
        status.AutoSize = false;
        layout.Controls.Add(status, 0, 2);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        save.Enabled = false;
        save.Visible = !readOnly;
        save.Click += async (_, _) => await Ui.RunAsync(this, SaveAsync);

        var cancel = Theme.Button(readOnly ? "Close" : "Cancel");
        cancel.BackColor = Theme.Elevated;
        cancel.DialogResult = DialogResult.Cancel;
        CancelButton = cancel;

        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 3);

        Controls.Add(layout);

        debounce.Tick += async (_, _) =>
        {
            debounce.Stop();
            await Ui.RunAsync(this, CheckAsync);
        };

        Shown += async (_, _) => await Ui.RunAsync(this, InitializeAsync);

        // Prevent the user from closing the dialog mid-save
        FormClosing += (_, e) =>
        {
            if (saving)
                e.Cancel = true;
        };
    }

    // Instantiates and configures the appropriate WinForms control for a given FieldSpec
    private Control CreateInput(FieldSpec spec, object? value)
    {
        // Doctors choose from the SQL-backed Philippine directory.
        if (typeof(T) == typeof(Doctor) && spec.Property == nameof(Doctor.Specialization))
        {
            var combo = new SpecializationComboBox();
            combo.Text = value as string ?? "";
            return combo;
        }

        if (spec.Kind == FieldKind.Address)
        {
            var selector = new AddressSelector
            {
                Height = 510,
                MinimumSize = new Size(0, 510),
                Dock = DockStyle.Top,
                Margin = new Padding(0, 10, 0, 20)
            };

            if (entity is Patient patient)
                selector.LoadPatientAddress(patient);
            else if (entity is Doctor doctor)
                selector.LoadDoctorAddress(doctor);
            else
                throw new InvalidOperationException("Unsupported address entity.");

            return selector;
        }

        if (spec.Kind is FieldKind.Date or FieldKind.DateTime)
        {
            var picker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = spec.Kind == FieldKind.Date
                    ? "dd MMM yyyy"
                    : "dd MMM yyyy  HH:mm",
                ShowUpDown = spec.Kind == FieldKind.DateTime
            };

            if (value is DateTime date)
                picker.Value = date;

            return picker;
        }

        if (spec.Kind is FieldKind.Gender or FieldKind.Status or FieldKind.Patient or FieldKind.Doctor)
        {
            var combo = Theme.Combo();

            // Enable type-ahead autocomplete for patient and doctor lookup dropdowns
            if (spec.Kind is FieldKind.Patient or FieldKind.Doctor)
            {
                combo.DropDownStyle = ComboBoxStyle.DropDown;
                combo.AutoCompleteSource = AutoCompleteSource.ListItems;
                combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            else
            {
                combo.Items.AddRange(
                    spec.Kind == FieldKind.Gender
                        ? ["Female", "Male", "Other", "Prefer not to say"]
                        : ["Scheduled", "Completed", "Cancelled", "No-show"]);

                if (spec.Kind == FieldKind.Status)
                    combo.DropDownStyle = ComboBoxStyle.DropDownList;

                if (value is string selectedValue)
                {
                    if (spec.Kind != FieldKind.Status && !combo.Items.Contains(selectedValue))
                        combo.Items.Add(selectedValue);

                    combo.SelectedItem = selectedValue;
                }
            }

            return combo;
        }

        var text = Theme.Input();
        text.Text = value as string ?? "";

        if (spec.Kind == FieldKind.Multiline)
        {
            text.Multiline = true;
            text.Height = 112;
            text.ScrollBars = ScrollBars.Vertical;
            text.AcceptsReturn = true;
        }

        return text;
    }

    // Asynchronously populates Patient and Doctor lookup dropdowns after the dialog is shown
    private async Task InitializeAsync()
    {
        if (typeof(T) == typeof(Doctor) &&
            inputs.TryGetValue(nameof(Doctor.Specialization), out var specializationInput) &&
            specializationInput is SpecializationComboBox specialization)
        {
            var names = await services.Overview.SpecializationsAsync(lifetime.Token);
            if (IsDisposed) return;
            specialization.LoadNames(names, ((Doctor)(object)entity).Specialization);
        }

        var lookupFields = EditorFields.For(typeof(T))
            .Where(f => f.Kind is FieldKind.Patient or FieldKind.Doctor);

        foreach (var spec in lookupFields)
        {
            int id = (int)typeof(T).GetProperty(spec.Property)!.GetValue(entity)!;

            var options = spec.Kind == FieldKind.Patient
                ? await services.Overview.PatientsAsync(id, lifetime.Token)
                : await services.Overview.DoctorsAsync(id, lifetime.Token);

            if (IsDisposed)
                return;

            var combo = (ComboBox)inputs[spec.Property];
            combo.DisplayMember = "Name";
            combo.ValueMember = "Id";
            combo.DataSource = options.ToList();
            combo.SelectedIndex = -1;

            if (id != 0)
                combo.SelectedValue = id;
        }

        if (IsDisposed)
            return;

        save.Enabled = !readOnly;
        Changed(this, EventArgs.Empty);
    }

    // Extracts values from all UI controls and writes them back onto the bound domain entity
    private void ReadInputs(T? target = null)
    {
        target ??= entity;
        foreach (var spec in EditorFields.For(typeof(T)))
        {
            Control input = inputs[spec.Property];

            if (input is AddressSelector selector)
            {
                if (entity is Patient patient)
                    selector.ApplyToPatient(patient);
                else if (entity is Doctor doctor)
                    selector.ApplyToDoctor(doctor);
                else
                    throw new InvalidOperationException("Unsupported address entity.");

                continue;
            }

            object value = input switch
            {
                DateTimePicker d => spec.Kind == FieldKind.Date
                    ? d.Value.Date
                    : entity is Appointment && typeof(T).GetProperty(spec.Property)!.GetValue(entity) is DateTime originalDate
                        && d.Value.Year == originalDate.Year && d.Value.Month == originalDate.Month
                        && d.Value.Day == originalDate.Day && d.Value.Hour == originalDate.Hour
                        && d.Value.Minute == originalDate.Minute
                        ? originalDate
                        : new DateTime(d.Value.Year, d.Value.Month, d.Value.Day, d.Value.Hour, d.Value.Minute, 0),

                ComboBox c when spec.Kind is FieldKind.Patient or FieldKind.Doctor
                    => (c.SelectedItem as LookupItem)?.Id ?? 0,

                SpecializationComboBox c => c.ValidatedName(),

                ComboBox c => c.SelectedItem?.ToString() ?? "",

                _ => input.Text.Trim()
            };

            typeof(T).GetProperty(spec.Property)!.SetValue(target, value);
        }
    }

    private Appointment ReadAppointmentDraft(Appointment original)
    {
        var draft = new Appointment
        {
            Id = original.Id,
            Version = original.Version.ToArray(),
            PatientName = original.PatientName,
            DoctorName = original.DoctorName
        };
        ReadInputs((T)(object)draft);
        return draft;
    }

    private static bool IsOutcome(string status)
        => status is "Completed" or "No-show";

    private static void ValidateAppointmentEdit(Appointment original, Appointment draft)
    {
        if (draft.Status is not ("Scheduled" or "Completed" or "Cancelled" or "No-show"))
            throw new ValidationException("Select a valid appointment status.");

        if (original.Id == 0 && IsOutcome(draft.Status))
            throw new ValidationException("Save the appointment before confirming its outcome.");

        if (original.Id > 0 && IsOutcome(original.Status))
            throw new ValidationException("Resolved appointments cannot be edited here.");

        if (IsOutcome(draft.Status))
        {
            if (!AppointmentRules.CanConfirmOutcome(original))
                throw new ValidationException("Only an ended, scheduled appointment can be confirmed.");

            if (draft.PatientId != original.PatientId || draft.DoctorId != original.DoctorId
                || draft.StartAt != original.StartAt || draft.EndAt != original.EndAt)
                throw new ValidationException("Do not change appointment details while confirming its outcome.");
        }
    }

    // Restarts the debounce timer whenever appointment inputs change so conflict checks don't fire on every keystroke
    private void Changed(object? sender, EventArgs e)
    {
        if (readOnly || saving || entity is not Appointment)
            return;

        generation++;
        check?.Cancel();
        debounce.Stop();

        status.Text = "Checking schedule...";
        status.ForeColor = Theme.Muted;

        debounce.Start();
    }

    // Queries the repository for scheduling conflicts and updates the status banner with availability feedback
    private async Task CheckAsync()
    {
        if (entity is not Appointment appointment || saving || readOnly)
            return;

        check?.Cancel();
        check?.Dispose();
        check = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);

        int current = generation;

        try
        {
            var draft = ReadAppointmentDraft(appointment);
            ValidateAppointmentEdit(appointment, draft);

            if (IsOutcome(draft.Status))
            {
                status.Text = "Ready to confirm appointment outcome.";
                status.ForeColor = Theme.Success;
                return;
            }

            var result = await services.Appointments.CheckConflictAsync(draft, check.Token);

            // Discard stale results if inputs changed while the query was in flight
            if (current != generation || IsDisposed)
                return;

            status.Text = result.Message;
            status.ForeColor = result.HasConflict ? Theme.Danger : Theme.Success;
        }
        catch (OperationCanceledException)
        {
            // Ignore superseded schedule checks
        }
        catch (Exception ex) when (ex is ClinicException or ValidationException)
        {
            if (!IsDisposed && current == generation)
            {
                status.Text = ex.Message;
                status.ForeColor = Theme.Danger;
            }
        }
    }

    // Validates UI inputs and DataAnnotations, then persists the entity via its application service
    private async Task SaveAsync()
    {
        if (saving || readOnly)
            return;

        saving = true;
        save.Enabled = false;

        foreach (var input in inputs.Values)
            input.Enabled = false;

        debounce.Stop();
        check?.Cancel();
        generation++;

        try
        {
            T candidate = entity;
            if (entity is Appointment original)
            {
                var draft = ReadAppointmentDraft(original);
                ValidateAppointmentEdit(original, draft);
                candidate = (T)(object)draft;
            }
            else
            {
                ReadInputs();
            }

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(candidate);

            bool isValid = Validator.TryValidateObject(
                candidate,
                validationContext,
                validationResults,
                validateAllProperties: true);

            if (!isValid)
            {
                string errors = string.Join(
                    Environment.NewLine,
                    validationResults.Select(x => x.ErrorMessage));

                status.Text = errors;
                status.ForeColor = Theme.Danger;

                MessageBox.Show(
                    this,
                    errors,
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (entity is Appointment existing && candidate is Appointment edited
                && IsOutcome(edited.Status))
            {
                await services.Appointments.ConfirmOutcomeAsync(
                    existing, edited.Status, lifetime.Token);
            }
            else
            {
                await service.SaveAsync(candidate, lifetime.Token);
                if (entity is Appointment saved && candidate is Appointment updated)
                {
                    saved.PatientId = updated.PatientId;
                    saved.DoctorId = updated.DoctorId;
                    saved.StartAt = updated.StartAt;
                    saved.EndAt = updated.EndAt;
                    saved.Status = updated.Status;
                }
            }

            saving = false;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ValidationException ex)
        {
            status.Text = ex.Message;
            status.ForeColor = Theme.Danger;

            MessageBox.Show(
                this,
                ex.Message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        finally
        {
            saving = false;

            if (!IsDisposed)
            {
                save.Enabled = !readOnly;

                foreach (var input in inputs.Values)
                    input.Enabled = !readOnly;
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            debounce.Dispose();
            check?.Cancel();
            check?.Dispose();
            lifetime.Cancel();
            lifetime.Dispose();
        }

        base.Dispose(disposing);
    }
}