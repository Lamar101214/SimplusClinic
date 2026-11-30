using System.Data;
using Microsoft.Data.SqlClient;
using SimplusClinic.Application;
using SimplusClinic.Domain;

namespace SimplusClinic.Infrastructure;

public sealed class AuthenticationRepository : IAuthenticationRepository
{
    // Checks whether the database still needs its initial administrator account
    public async Task<bool> NeedsSetupAsync(CancellationToken ct = default)
        => (await DatabaseHelper.QueryAsync(
            "EXEC dbo.AuthNeedsSetup",
            r => (bool)r[0],
            [],
            ct))[0];

    // Fetches the salt and iteration count for a user (or dummy values if unknown to prevent user enumeration)
    public async Task<LoginChallenge> ChallengeAsync(string username, CancellationToken ct = default)
        => (await DatabaseHelper.QueryAsync(
            "EXEC dbo.AuthChallenge @Username",
            r => new LoginChallenge((byte[])r[0], (int)r[1]),
            [S("@Username", username, 50)],
            ct))[0];

    // Validates the derived password proof and returns a new UTC-stamped session on success
    public async Task<LoginSession?> SignInAsync(string username, byte[] proof, byte[] token, CancellationToken ct = default)
        => (await DatabaseHelper.QueryAsync(
            "EXEC dbo.AuthSignIn @Username, @Proof, @Token",
            r => new LoginSession(
                User(r),
                token,
                DateTime.SpecifyKind((DateTime)r["ExpiresAtUtc"], DateTimeKind.Utc)),
            [S("@Username", username, 50), B("@Proof", proof, 32), B("@Token", token, 32)],
            ct)).SingleOrDefault();

    // Creates the first administrator account during initial setup
    public async Task BootstrapAsync(string username, string displayName, byte[] salt, byte[] hash, int iterations, CancellationToken ct = default)
        => _ = await DatabaseHelper.SaveAsync(
            "dbo.AuthBootstrap",
            [
                S("@Username", username, 50),
                S("@DisplayName", displayName, 100),
                B("@Salt", salt, 16),
                B("@Hash", hash, 32),
                DatabaseHelper.P("@Iterations", SqlDbType.Int, iterations)
            ],
            ct);

    // Retrieves all clinic users after verifying the caller's session token
    public async Task<IReadOnlyList<ClinicUser>> UsersAsync(byte[] token, CancellationToken ct = default)
        => await DatabaseHelper.QueryAsync(
            "EXEC dbo.AuthListUsers @Token",
            User,
            [B("@Token", token, 32)],
            ct);

    // Registers a new clinic user account under an active administrator session
    public async Task CreateUserAsync(byte[] token, string username, string displayName, string role, byte[] salt, byte[] hash, int iterations, CancellationToken ct = default)
        => _ = await DatabaseHelper.SaveAsync(
            "dbo.AuthCreateUser",
            [
                B("@Token", token, 32),
                S("@Username", username, 50),
                S("@DisplayName", displayName, 100),
                S("@Role", role, 10),
                B("@Salt", salt, 16),
                B("@Hash", hash, 32),
                DatabaseHelper.P("@Iterations", SqlDbType.Int, iterations)
            ],
            ct);

    // Enables or disables a target user account
    public async Task SetActiveAsync(byte[] token, int id, bool active, CancellationToken ct = default)
        => _ = await DatabaseHelper.SaveAsync(
            "dbo.AuthSetActive",
            [
                B("@Token", token, 32),
                DatabaseHelper.P("@Id", SqlDbType.Int, id),
                DatabaseHelper.P("@Active", SqlDbType.Bit, active)
            ],
            ct);

    // Revokes the active session token in the database
    public async Task SignOutAsync(byte[] token, CancellationToken ct = default)
        => _ = await DatabaseHelper.SaveAsync(
            "dbo.AuthSignOut",
            [B("@Token", token, 32)],
            ct);

    // Shorthand helpers for fixed-size string and binary SQL parameters
    private static SqlParameter S(string name, string value, int length)
        => DatabaseHelper.P(name, SqlDbType.NVarChar, value, length);

    private static SqlParameter B(string name, byte[] value, int length)
        => DatabaseHelper.P(name, SqlDbType.VarBinary, value, length);

    // Maps a SQL data reader row into a ClinicUser record
    private static ClinicUser User(SqlDataReader r)
        => new(
            (int)r["Id"],
            (string)r["Username"],
            (string)r["DisplayName"],
            (string)r["Role"],
            (bool)r["IsActive"]);
}