
namespace SimplusClinic.WinForms;

partial class AppointmentConfirmationForm
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblAppointmentId = null!;
    private Label lblPatient = null!;
    private Label lblDoctor = null!;
    private Label lblStart = null!;
    private Label lblEnd = null!;
    private Label lblOverdue = null!;

    private Button btnCompleted = null!;
    private Button btnNoShow = null!;
    private Button btnReschedule = null!;
    private Button btnRemindLater = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "Appointment Confirmation";
        ClientSize = new Size(620, 550);
        MinimumSize = new Size(580, 550);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        AutoScaleMode = AutoScaleMode.Dpi;

        BackColor = Color.FromArgb(30, 30, 46);
        ForeColor = Color.FromArgb(238, 238, 238);

        Font = new Font("Segoe UI", 10F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 5
        };

        root.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 45));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 45));

        root.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 40));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 110));

        // Title

        var title = new Label
        {
            Text = "Appointment confirmation",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(234, 179, 8),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        root.Controls.Add(title, 0, 0);

        // Subtitle

        var subtitle = new Label
        {
            Text = "The scheduled appointment has ended. "
                 + "Please confirm its outcome.",
            ForeColor = Color.FromArgb(170, 170, 190),
            Dock = DockStyle.Fill
        };

        root.Controls.Add(subtitle, 0, 1);

        // Appointment details

        var details = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(16),
            BackColor = Color.FromArgb(37, 37, 56)
        };

        details.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 35));

        details.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 65));

        for (int i = 0; i < 6; i++)
        {
            details.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F / 6F));
        }

        Label AddDetail(string caption, int row)
        {
            var label = new Label
            {
                Text = caption,
                ForeColor = Color.FromArgb(170, 170, 190),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var value = new Label
            {
                ForeColor = Color.FromArgb(238, 238, 238),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            details.Controls.Add(label, 0, row);
            details.Controls.Add(value, 1, row);

            return value;
        }

        lblAppointmentId = AddDetail("Appointment ID", 0);
        lblPatient = AddDetail("Patient", 1);
        lblDoctor = AddDetail("Doctor", 2);
        lblStart = AddDetail("Scheduled start", 3);
        lblEnd = AddDetail("Scheduled end", 4);
        lblOverdue = AddDetail("Overdue", 5);

        lblOverdue.ForeColor =
            Color.FromArgb(234, 179, 8);

        root.Controls.Add(details, 0, 2);

        // Confirmation question

        var question = new Label
        {
            Text = "What was the outcome of this appointment?",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        root.Controls.Add(question, 0, 3);

        // Action buttons

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };

        actions.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        actions.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        actions.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        actions.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        Button CreateButton(string text, Color color)
        {
            var button = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(5),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        btnCompleted = CreateButton(
            "Mark as Completed",
            Color.FromArgb(22, 101, 52));

        btnNoShow = CreateButton(
            "Mark as No-show",
            Color.FromArgb(153, 27, 27));

        btnReschedule = CreateButton(
            "Reschedule",
            Color.FromArgb(30, 64, 175));

        btnRemindLater = CreateButton(
            "Remind me later",
            Color.FromArgb(65, 65, 83));

        actions.Controls.Add(btnCompleted, 0, 0);
        actions.Controls.Add(btnNoShow, 1, 0);
        actions.Controls.Add(btnReschedule, 0, 1);
        actions.Controls.Add(btnRemindLater, 1, 1);

        root.Controls.Add(actions, 0, 4);

        Controls.Add(root);

        ResumeLayout(false);
    }
}
