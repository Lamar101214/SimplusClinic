using System.Security.Cryptography;
using SimplusClinic.Application;
using SimplusClinic.Domain;
using SimplusClinic.Infrastructure;

namespace SimplusClinic.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Catch unhandled UI thread exceptions globally and display a friendly error dialog
        System.Windows.Forms.Application.ThreadException += (_, e) => Ui.ShowError(null, e.Exception);

        var auth = new AuthenticationService(new AuthenticationRepository());

        // Loop between the login dialog and main workspace until the user closes the app rather than logging out
        while (true)
        {
            using var login = new LoginForm(auth);
            if (login.ShowDialog() != DialogResult.OK || login.Session is null)
                break;

            var session = login.Session;

            using var main = new MainForm(new AppServices(), auth, session);
            main.ShowDialog();

            // Scrub the session token from process memory once the workspace closes
            CryptographicOperations.ZeroMemory(session.Token);

            if (!main.ReturnToLogin)
                break;
        }
    }
}

// Composition root wiring application services to their SQL Server repository implementations
internal sealed class AppServices
{
    public EntityService<Patient> Patients { get; } = new(new PatientRepository());
    public EntityService<Doctor> Doctors { get; } = new(new DoctorRepository());
    public EntityService<MedicalRecord> Records { get; } = new(new MedicalRecordRepository());
    public AppointmentService Appointments { get; } = new(new AppointmentRepository());
    public IOverviewRepository Overview { get; } = new OverviewRepository();
}