using SimplusClinic.Domain;

namespace SimplusClinic.Application;

public interface IAuthenticationRepository
{
    // Checks if initial system setup is required (e.g., no admin user exists yet)
    Task<bool> NeedsSetupAsync(CancellationToken ct = default);

    // Retrieves the password salt and iteration count for a given user prior to authentication
    Task<LoginChallenge> ChallengeAsync(string username, CancellationToken ct = default);

    // Verifies the derived password proof and registers a new session token on success
    Task<LoginSession?> SignInAsync(string username, byte[] proof, byte[] token, CancellationToken ct = default);

    // Creates the initial administrator account during first-time system setup
    Task BootstrapAsync(string username, string displayName, byte[] salt, byte[] hash, int iterations, CancellationToken ct = default);

    // Returns all clinic user accounts (requires a valid admin session token)
    Task<IReadOnlyList<ClinicUser>> UsersAsync(byte[] token, CancellationToken ct = default);

    // Provisions a new clinic user with the specified role and password credentials
    Task CreateUserAsync(byte[] token, string username, string displayName, string role, byte[] salt, byte[] hash, int iterations, CancellationToken ct = default);

    // Enables or disables a user account by ID
    Task SetActiveAsync(byte[] token, int id, bool active, CancellationToken ct = default);

    // Invalidates the active session associated with the provided token
    Task SignOutAsync(byte[] token, CancellationToken ct = default);
}