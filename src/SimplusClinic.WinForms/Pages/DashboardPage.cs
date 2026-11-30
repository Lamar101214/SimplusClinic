using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimplusClinic.Domain;

namespace SimplusClinic.WinForms;

internal sealed class DashboardPage : PageBase
{
    private readonly AppServices services;

    private readonly Label[] metrics = Enumerable.Range(0, 4)
        .Select(_ => Theme.Label("—", 30))
        .ToArray();

    private readonly Label[] appointmentMetrics = Enumerable.Range(0, 6)
        .Select(_ => Theme.Label("—", 24))
        .ToArray();

    private readonly DataGridView grid = Theme.Grid();
    private readonly Label state = Theme.Label("Loading…", 10, Theme.Muted);

    // Polls the database every 5 seconds for updated counts and schedule rows
    private readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 5000 };

    // Updates real-time status labels and live counters every second without hitting the database
    private readonly System.Windows.Forms.Timer displayTimer = new() { Interval = 1000 };

    private bool refreshing;
    private bool stopping;
    private Appointment[] today = [];
    private Appointment[] overdue = [];
    private DateTime loadedDay;

    public DashboardPage(AppServices services)
    {
        this.services = services;
        SuspendLayout();

        // 7-row layout: title, subtitle, summary cards, appointment status cards, schedule toolbar, grid, and status footer
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int i = 0; i < 5; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var heading = Theme.Label("Your clinic, at a glance", 26);
        heading.Margin = new Padding(0, 0, 0, 4);
        layout.Controls.Add(heading, 0, 0);

        var subtitle = Theme.Label("Welcome back. Here’s what’s happening today.", 11, Theme.Muted);
        subtitle.Margin = new Padding(0, 0, 0, 16);
        layout.Controls.Add(subtitle, 0, 1);

        // Top row of 4 clinic-wide KPI summary cards
        layout.Controls.Add(
            BuildCards(metrics, ["ACTIVE PATIENTS", "ACTIVE DOCTORS", "TODAY’S VISITS", "MEDICAL RECORDS"], 4),
            0,
            2);

        // Second 2x3 grid of live appointment status breakdown cards
        layout.Controls.Add(
            BuildCards(
                appointmentMetrics,
                ["UPCOMING TODAY", "IN PROGRESS TODAY", "PENDING · ALL DATES", "COMPLETED TODAY", "NO-SHOW TODAY", "CANCELLED TODAY"],
                3),
            0,
            3);

        Color[] colors =
        [
            Color.FromArgb(96, 165, 250),
            Color.FromArgb(45, 212, 191),
            Color.FromArgb(250, 204, 21),
            Color.FromArgb(74, 222, 128),
            Color.FromArgb(248, 113, 113),
            Color.FromArgb(161, 161, 170)
        ];

        for (int i = 0; i < colors.Length; i++)
            appointmentMetrics[i].ForeColor = colors[i];

        // Section header and manual refresh button above today's appointment schedule
        var toolbar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 8)
        };
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.Controls.Add(Theme.Label("Today’s appointments", 17), 0, 0);
        toolbar.Controls.Add(Theme.Button("Refresh", async (_, _) => await Ui.RunAsync(this, RefreshAsync)), 1, 0);
        layout.Controls.Add(toolbar, 0, 4);

        // Configure today's schedule grid columns and dynamic status coloring
        grid.Margin = Padding.Empty;
        Theme.Columns(
            grid,
            ("StartAt", "Start", 22),
            ("EndAt", "End", 22),
            ("PatientName", "Patient", 28),
            ("DoctorName", "Doctor", 28),
            ("DisplayStatus", "Status", 30));

        grid.Columns[0].DefaultCellStyle.Format = "dd MMM HH:mm";
        grid.Columns[1].DefaultCellStyle.Format = "dd MMM HH:mm";

        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "DisplayStatus")
                return;

            if (grid.Rows[e.RowIndex].DataBoundItem is not Appointment a)
                return;

            string value = a.DisplayStatus;
            e.Value = value;
            e.FormattingApplied = true;
            e.CellStyle.ForeColor = value switch
            {
                "Scheduled" => colors[0],
                "In progress" => colors[1],
                "Awaiting confirmation" => colors[2],
                "Completed" => colors[3],
                "No-show" => colors[4],
                "Cancelled" => colors[5],
                _ => Theme.Muted
            };
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        };

        layout.Controls.Add(grid, 0, 5);

        state.Margin = new Padding(0, 8, 0, 0);
        layout.Controls.Add(state, 0, 6);

        Controls.Add(layout);

        // Start background polling and perform the initial data load when the view mounts
        Load += async (_, _) =>
        {
            refreshTimer.Start();
            displayTimer.Start();
            await Ui.RunAsync(this, RefreshAsync);
        };

        refreshTimer.Tick += async (_, _) =>
        {
            try
            {
                await RefreshAsync();
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                if (!stopping && !IsDisposed)
                    state.Text = "Automatic refresh failed. Use Refresh to retry.";
            }
        };

        displayTimer.Tick += (_, _) => UpdateLiveDisplay();

        ResumeLayout(true);
    }

    // Arranges an array of metric value labels into a uniform multi-column grid of surface cards
    private static TableLayoutPanel BuildCards(Label[] values, string[] names, int columns)
    {
        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = columns,
            RowCount = (values.Length + columns - 1) / columns,
            Margin = new Padding(0, 0, 0, 10)
        };

        for (int i = 0; i < columns; i++)
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));

        for (int i = 0; i < cards.RowCount; i++)
            cards.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        for (int i = 0; i < values.Length; i++)
        {
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Theme.Surface,
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 0, i % columns == columns - 1 ? 0 : 10, 8)
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var caption = Theme.Label(names[i], 9, Theme.Muted);
            caption.BackColor = Theme.Surface;

            values[i].BackColor = Theme.Surface;
            values[i].Margin = Padding.Empty;

            card.Controls.Add(caption, 0, 0);
            card.Controls.Add(values[i], 0, 1);

            cards.Controls.Add(card, i % columns, i / columns);
        }

        return cards;
    }

    // Fetches current summary KPIs, today's schedule, and all overdue appointments from the database
    private async Task RefreshAsync()
    {
        if (refreshing || stopping || IsDisposed)
            return;

        refreshing = true;
        try
        {
            DateTime day = DateTime.Today;
            var summary = await services.Overview.SummaryAsync(day, Lifetime.Token);
            var rows = await services.Overview.ScheduleAsync(day, Lifetime.Token);
            var pending = await services.Appointments.GetOverdueAppointmentsAsync(Lifetime.Token);

            if (stopping || IsDisposed)
                return;

            // ScheduleAsync must return Appointment entities for the live display.
            today = rows.Cast<object>().OfType<Appointment>().ToArray();
            if (today.Length != rows.Count)
                throw new InvalidOperationException("ScheduleAsync must return Appointment entities for live status monitoring.");

            overdue = pending.ToArray();
            loadedDay = day;

            int[] values = [summary.Patients, summary.Doctors, summary.TodayAppointments, summary.MedicalRecords];
            for (int i = 0; i < metrics.Length; i++)
                metrics[i].Text = values[i].ToString("N0");

            grid.DataSource = today.ToList();
            UpdateLiveDisplay();

            state.Text = (today.Length == 0 ? "No appointments scheduled for today. · " : "")
                + "Updated " + DateTime.Now.ToString("HH:mm:ss") + " · Clinic local time";
        }
        finally
        {
            refreshing = false;
        }
    }

    // Recalculates real-time appointment state counters and repaints the schedule grid as clock time advances
    private void UpdateLiveDisplay()
    {
        if (stopping || IsDisposed || loadedDay == default)
            return;

        if (loadedDay != DateTime.Today)
            return;

        DateTime now = DateTime.Now;
        int[] counts =
        [
            today.Count(a => AppointmentRules.IsUpcoming(a, now)),
            today.Count(a => AppointmentRules.IsInProgress(a, now)),
            overdue.Concat(today).GroupBy(a => a.Id).Select(g => g.Last()).Count(a => AppointmentRules.IsOverdue(a, now)),
            today.Count(a => a.Status == "Completed"),
            today.Count(a => a.Status == "No-show"),
            today.Count(a => a.Status == "Cancelled")
        ];

        for (int i = 0; i < counts.Length; i++)
            appointmentMetrics[i].Text = counts[i].ToString("N0");

        grid.Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !stopping)
        {
            stopping = true;
            refreshTimer.Stop();
            displayTimer.Stop();
            refreshTimer.Dispose();
            displayTimer.Dispose();
        }

        base.Dispose(disposing);
    }
}   