using System.Runtime.InteropServices;
using SimplusClinic.Application;
using SimplusClinic.Domain;
using SimplusClinic.WinForms.Appointments;

namespace SimplusClinic.WinForms;

internal sealed class MainForm : Form
{
    private readonly Panel content = new() { Dock = DockStyle.Fill };
    private readonly Label time = Theme.Label("", 10, Theme.Muted);
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };

    // Polls every minute for overdue appointments requiring staff outcome confirmation
    private readonly System.Windows.Forms.Timer appointmentTimer = new() { Interval = 60000 };
    private readonly AppointmentMonitorService appointmentMonitor;

    private readonly List<Button> navigation = [];

    private readonly AppServices services;
    private readonly AuthenticationService auth;
    private readonly LoginSession session;

    private bool closingSession;
    private bool allowClose;
    private bool checkingAppointments;

    private DateTime nextMonitorErrorNotice = DateTime.MinValue;

    // Signals Program.cs whether the user logged out (re-open LoginForm) or exited the application
    public bool ReturnToLogin { get; private set; }

    public MainForm(
        AppServices services,
        AuthenticationService auth,
        LoginSession session)
    {
        this.services = services;
        this.auth = auth;
        this.session = session;

        appointmentMonitor = new AppointmentMonitorService(services.Appointments);

        Theme.Apply(this);
        Text = "Simplus Clinic";
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(1100, 740);
        Size = new Size(1440, 900);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;

        // Left navigation sidebar
        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = Theme.Surface,
            Padding = new Padding(18, 30, 18, 20)
        };

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        nav.Controls.Add(Theme.Label("+ SIMPLUS", 20, Theme.Accent));
        nav.Controls.Add(Theme.Label("CLINIC MANAGEMENT", 9, Theme.Muted));
        nav.Controls.Add(new Panel { Height = 32, Width = 180 });

        // Helper that creates a sidebar navigation button, highlights the active view, and swaps page content
        void Add(string title, Func<UserControl> factory)
        {
            var button = Theme.Button(title);
            button.Size = new Size(184, 46);
            button.Margin = new Padding(0, 0, 0, 12);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(14, 0, 0, 0);
            button.BackColor = Theme.Surface;

            button.Click += (_, _) =>
            {
                foreach (var b in navigation)
                    b.BackColor = Theme.Surface;

                button.BackColor = Theme.Accent;
                Switch(factory());
            };

            navigation.Add(button);
            nav.Controls.Add(button);
        }

        Add("Overview", () => new DashboardPage(services));
        Add("Patients", () => new EntityPage<Patient>(services, services.Patients));
        Add("Doctors", () => new EntityPage<Doctor>(services, services.Doctors));
        Add("Medical records", () => new EntityPage<MedicalRecord>(services, services.Records));
        Add("Appointments", () => new EntityPage<Appointment>(services, services.Appointments));
        Add("Reports", () => new ReportsPage(services));

        // Show user account management only for Administrators
        if (session.User.Role == "Admin")
            Add("User accounts", () => new UsersPage(auth, session));

        var logout = Theme.Button("Log out", (_, _) =>
        {
            if (Ui.Confirm(this, "Log out", "Return to the sign-in screen?"))
            {
                ReturnToLogin = true;
                Close();
            }
        });
        logout.Size = new Size(184, 42);
        logout.BackColor = Theme.Elevated;

        nav.Controls.Add(logout);
        sidebar.Controls.Add(nav);

        // Top custom title bar displaying active user identity, live clock, and window controls
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Theme.Surface,
            Padding = new Padding(28, 18, 15, 10)
        };

        var account = Theme.Label(session.User.DisplayName + "  /  " + session.User.Role, 11);
        account.Dock = DockStyle.Left;
        header.Controls.Add(account);

        var right = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 490,
            FlowDirection = FlowDirection.RightToLeft
        };

        var close = Theme.Button("×", (_, _) => Close());
        close.Width = 42;
        close.BackColor = Theme.Elevated;

        var maximize = Theme.Button("□", (_, _) =>
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        });
        maximize.Width = 42;
        maximize.BackColor = Theme.Elevated;

        var minimize = Theme.Button("−", (_, _) =>
        {
            WindowState = FormWindowState.Minimized;
        });
        minimize.Width = 42;
        minimize.BackColor = Theme.Elevated;

        time.Margin = new Padding(0, 10, 15, 0);
        right.Controls.AddRange([close, maximize, minimize, time]);
        header.Controls.Add(right);

        // Allow dragging the borderless window by grabbing the top header bar
        header.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, new IntPtr(2), IntPtr.Zero);
            }
        };

        var main = new Panel { Dock = DockStyle.Fill };
        main.Controls.Add(content);
        main.Controls.Add(header);

        Controls.Add(main);
        Controls.Add(sidebar);

        // Update the header clock every second and automatically log out once the session token expires
        clock.Tick += (_, _) =>
        {
            time.Text = DateTime.Now.ToString("ddd, dd MMM  •  HH:mm");
        };

        clock.Tick += (_, _) =>
        {
            if (!closingSession
                && session.ExpiresAtUtc <= DateTime.UtcNow
                && OwnedForms.Length == 0)
            {
                ReturnToLogin = true;
                Close();
            }
        };

        clock.Start();
        time.Text = DateTime.Now.ToString("ddd, dd MMM  •  HH:mm");

        // Trigger periodic checks for overdue appointments needing staff confirmation
        appointmentTimer.Tick += async (_, _) =>
        {
            await CheckOverdueAppointmentsAsync();
        };

        // Open the Overview dashboard on startup, then begin background overdue appointment monitoring
        Shown += async (_, _) =>
        {
            navigation[0].PerformClick();
            appointmentTimer.Start();
            await CheckOverdueAppointmentsAsync();
        };

        FormClosing += EndSessionAsync;
    }

    // Prompts staff to confirm the outcome of any overdue appointment when the main window is active and unobstructed
    private async Task CheckOverdueAppointmentsAsync()
    {
        if (closingSession
            || IsDisposed
            || Disposing
            || checkingAppointments
            || !Enabled
            || OwnedForms.Length > 0
            || Form.ActiveForm != this
            || WindowState == FormWindowState.Minimized
            || session.ExpiresAtUtc <= DateTime.UtcNow)
        {
            return;
        }

        checkingAppointments = true;
        Appointment? appointment = null;

        try
        {
            appointment = await appointmentMonitor.GetNextAppointmentAsync();

            // Re-verify window state after the async query in case a modal dialog opened or the form minimized
            if (appointment is null
                || closingSession
                || IsDisposed
                || Disposing
                || !Enabled
                || OwnedForms.Length > 0
                || Form.ActiveForm != this
                || WindowState == FormWindowState.Minimized
                || session.ExpiresAtUtc <= DateTime.UtcNow)
            {
                return;
            }

            using var dialog = new AppointmentConfirmationForm(appointment);
            var result = dialog.ShowDialog(this);

            if (closingSession
                || IsDisposed
                || session.ExpiresAtUtc <= DateTime.UtcNow)
            {
                return;
            }

            // Closing or dismissing the prompt snoozes the reminder for later
            if (result != DialogResult.OK)
            {
                appointmentMonitor.RemindLater(appointment.Id);
                return;
            }

            switch (dialog.SelectedOutcome)
            {
                case "Completed":
                    await appointmentMonitor.ConfirmAsync(appointment, "Completed");

                    if (!closingSession && !IsDisposed)
                        RefreshAppointmentViews();

                    break;

                case "No-show":
                    await appointmentMonitor.ConfirmAsync(appointment, "No-show");

                    if (!closingSession && !IsDisposed)
                        RefreshAppointmentViews();

                    break;

                case "Reschedule":
                    appointmentMonitor.RemindLater(appointment.Id);

                    if (!closingSession && !IsDisposed)
                    {
                        OpenAppointmentsPage();

                        if (content.Controls.Count > 0 &&
                            content.Controls[0] is EntityPage<Appointment> appointmentPage)
                        {
                            await appointmentPage.RescheduleAsync(appointment);
                        }
                    }

                    break;

                default:
                    appointmentMonitor.RemindLater(appointment.Id, 15);
                    break;
            }
        }
        catch (OperationCanceledException)
        {
            // Monitoring was cancelled during shutdown
        }
        catch (Exception ex)
        {
            if (appointment is not null)
                appointmentMonitor.RemindLater(appointment.Id, 1);

            System.Diagnostics.Debug.WriteLine(ex);

            // Throttle monitoring error popups to at most once every 5 minutes
            if (!closingSession
                && !IsDisposed
                && Form.ActiveForm == this
                && DateTime.Now >= nextMonitorErrorNotice)
            {
                nextMonitorErrorNotice = DateTime.Now.AddMinutes(5);

                MessageBox.Show(
                    this,
                    "The appointment operation could not be completed. Refresh and try again.",
                    "Appointment monitoring",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        finally
        {
            checkingAppointments = false;
        }
    }

    // Reloads the currently visible view if it displays appointment statuses (Dashboard or Appointments list)
    private void RefreshAppointmentViews()
    {
        if (closingSession || IsDisposed || content.Controls.Count == 0)
            return;

        if (content.Controls[0] is DashboardPage)
        {
            Switch(new DashboardPage(services));
        }
        else if (content.Controls[0] is EntityPage<Appointment>)
        {
            Switch(new EntityPage<Appointment>(services, services.Appointments));
        }
    }

    // Programmatically switches the active sidebar tab to the Appointments view
    private void OpenAppointmentsPage()
    {
        var button = navigation.FirstOrDefault(b => b.Text == "Appointments");
        button?.PerformClick();
    }

    // Intercepts window closing to stop background timers and asynchronously revoke the server session
    private async void EndSessionAsync(object? sender, FormClosingEventArgs e)
    {
        if (allowClose)
            return;

        e.Cancel = true;
        if (closingSession)
            return;

        closingSession = true;
        Enabled = false;

        clock.Stop();
        appointmentTimer.Stop();
        appointmentMonitor.Stop();

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await auth.SignOutAsync(session, timeout.Token);
        }
        catch
        {
            // Always close the local session; an unreachable server session expires after 8 hours
        }
        finally
        {
            allowClose = true;
            Close();
        }
    }

    // Disposes the currently active view before mounting the newly selected page
    private void Switch(UserControl page)
    {
        foreach (Control old in content.Controls.Cast<Control>().ToArray())
            old.Dispose();

        content.Controls.Clear();
        content.Controls.Add(page);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            clock.Dispose();
            appointmentTimer.Stop();
            appointmentTimer.Dispose();
            appointmentMonitor.Dispose();
        }

        base.Dispose(disposing);
    }

    // Enables edge and corner hit-testing so the borderless window remains resizable with the mouse
    protected override void WndProc(ref Message m)
    {
        const int WM_NCHITTEST = 0x84;
        base.WndProc(ref m);

        if (m.Msg == WM_NCHITTEST
            && WindowState == FormWindowState.Normal
            && (int)m.Result == 1)
        {
            long packed = m.LParam.ToInt64();
            var point = PointToClient(
                new Point(
                    unchecked((short)(packed & 0xffff)),
                    unchecked((short)((packed >> 16) & 0xffff))));

            bool l = point.X < 7;
            bool r = point.X > ClientSize.Width - 7;
            bool t = point.Y < 7;
            bool b = point.Y > ClientSize.Height - 7;

            m.Result = (IntPtr)(
                l && t ? 13 :
                r && t ? 14 :
                l && b ? 16 :
                r && b ? 17 :
                l ? 10 :
                r ? 11 :
                t ? 12 :
                b ? 15 : 1);
        }
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}