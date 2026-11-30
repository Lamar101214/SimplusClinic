namespace SimplusClinic.Domain;

// Represents an authenticated staff or administrator account in the clinic system
public sealed record ClinicUser(int Id, string Username, string DisplayName, string Role, bool IsActive);

// Holds the user's password salt and PBKDF2 iteration count needed to compute a login proof
public sealed record LoginChallenge(byte[] Salt, int Iterations);

// Tracks an active authenticated user session along with its security token and expiration timestamp
public sealed record LoginSession(ClinicUser User, byte[] Token, DateTime ExpiresAtUtc);