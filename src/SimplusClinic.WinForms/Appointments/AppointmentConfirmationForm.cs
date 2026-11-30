
using SimplusClinic.Domain;
using System.Drawing.Drawing2D;

namespace SimplusClinic.WinForms;

internal sealed partial class AppointmentConfirmationForm : Form
{
    public string SelectedOutcome { get; private set; }
        = "RemindLater";

    public AppointmentConfirmationForm(Appointment appointment)
    {
        InitializeComponent();

        Theme.Apply(this);

        lblAppointmentId.Text = $"#{appointment.Id:D5}";
        lblPatient.Text = appointment.PatientName;
        lblDoctor.Text = appointment.DoctorName;

        lblStart.Text =
            appointment.StartAt.ToString("MMM dd, yyyy • hh:mm tt");

        lblEnd.Text =
            appointment.EndAt.ToString("MMM dd, yyyy • hh:mm tt");

        lblOverdue.Text = appointment.OverdueText;

        btnCompleted.Click += (_, _) =>
            SelectOutcome("Completed");

        btnNoShow.Click += (_, _) =>
            SelectOutcome("No-show");

        btnReschedule.Click += (_, _) =>
            SelectOutcome("Reschedule");

        btnRemindLater.Click += (_, _) =>
            SelectOutcome("RemindLater");
    }

    private void SelectOutcome(string outcome)
    {
        SelectedOutcome = outcome;
        DialogResult = DialogResult.OK;
        Close();
    }
}
