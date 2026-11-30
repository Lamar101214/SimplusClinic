using System.Configuration;
using SimplusClinic.Application;
using SimplusClinic.Domain;
using SimplusClinic.Infrastructure;

internal static class AuthIntegration
{
    public static async Task RunAsync(Action<bool, string> check)
    {
        // Require an explicit disposable database connection string via environment variable
        string connection = Environment.GetEnvironmentVariable("SIMPLUS_TEST_CONNECTION")
            ?? throw new Exception("Set SIMPLUS_TEST_CONNECTION to a disposable database initialized with scripts 01, 02 and 03.");

        // Override the runtime SimplusClinic connection string in memory so repositories target the test database
        var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        config.ConnectionStrings.ConnectionStrings.Remove("SimplusClinic");
        config.ConnectionStrings.ConnectionStrings.Add(new("SimplusClinic", connection, "Microsoft.Data.SqlClient"));
        config.Save(ConfigurationSaveMode.Modified);
        ConfigurationManager.RefreshSection("connectionStrings");

        var repo = new AuthenticationRepository();
        var auth = new AuthenticationService(repo);

        // Guard against accidentally running destructive integration tests against a populated or production database
        if (!await auth.NeedsSetupAsync())
            throw new Exception("Auth integration tests require a disposable database with no AppUsers. Never delete production users to run these tests.");

        // Helper that attempts initial setup and returns false if another concurrent caller finished setup first
        async Task<bool> Bootstrap(string name)
        {
            try
            {
                await auth.BootstrapAsync(name, "Test Admin", "Synthetic admin passphrase");
                return true;
            }
            catch (ClinicException ex) when (ex.Message.Contains("already complete"))
            {
                return false;
            }
        }

        // Verify race-condition safety during first-time setup: only one concurrent bootstrap should succeed
        var setup = await Task.WhenAll(Bootstrap("test.admin1"), Bootstrap("test.admin2"));
        check(setup.Count(x => x) == 1, "SQL auth: exactly one first administrator is created");

        var admin = await auth.SignInAsync(setup[0] ? "test.admin1" : "test.admin2", "Synthetic admin passphrase");

        // Helper asserting that an operation fails with a ClinicException
        async Task Reject(Func<Task> action, string label)
        {
            try
            {
                await action();
            }
            catch (ClinicException)
            {
                check(true, label);
                return;
            }

            throw new Exception(label);
        }

        // Verify user creation and case-insensitive duplicate username enforcement
        await auth.CreateUserAsync(admin, "test.staff", "Test Staff", "Staff", "Synthetic staff passphrase");
        await Reject(
            () => auth.CreateUserAsync(admin, "TEST.STAFF", "Duplicate", "Staff", "Synthetic staff passphrase"),
            "SQL auth: duplicate username blocked");

        var staff = await auth.SignInAsync("test.staff", "Synthetic staff passphrase");

        // Verify server-side authorization rejects non-admin and fabricated session tokens
        await Reject(async () => { await repo.UsersAsync(staff.Token); }, "SQL auth: server rejects staff token for admin operation");
        await Reject(async () => { await repo.UsersAsync(new byte[32]); }, "SQL auth: server rejects fabricated token");

        // Verify disabling an account immediately blocks sign-in, and re-enabling restores access
        var users = await auth.UsersAsync(admin);
        var staffUser = users.Single(u => u.Username == "test.staff");
        await auth.SetActiveAsync(admin, staffUser.Id, false);
        await Reject(async () => { await auth.SignInAsync("test.staff", "Synthetic staff passphrase"); }, "SQL auth: disabled account cannot log in");
        await auth.SetActiveAsync(admin, staffUser.Id, true);

        // Verify brute-force protection locks the account after 5 consecutive failed sign-in attempts
        for (int i = 0; i < 5; i++)
            await Reject(async () => { await auth.SignInAsync("test.staff", "incorrect password"); }, "SQL auth: failed attempt " + (i + 1));

        await Reject(async () => { await auth.SignInAsync("test.staff", "Synthetic staff passphrase"); }, "SQL auth: lockout blocks even correct password");

        // Verify signing out invalidates the session token on the server
        await auth.SignOutAsync(admin);
        await Reject(async () => { await repo.UsersAsync(admin.Token); }, "SQL auth: signed-out session rejected");

        Console.WriteLine("Synthetic auth accounts remain in the disposable database. Drop that test database after inspecting results.");
    }
}