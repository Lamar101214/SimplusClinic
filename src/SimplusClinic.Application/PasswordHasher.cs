using System.Security.Cryptography;

namespace SimplusClinic.Application;

public static class PasswordHasher
{
    // OWASP-recommended PBKDF2 iteration baseline for SHA-256
    public const int Iterations = 600_000;

    // Generates a cryptographically secure 128-bit (16-byte) random salt
    public static byte[] NewSalt()
        => RandomNumberGenerator.GetBytes(16);

    // Derives a 256-bit (32-byte) key using PBKDF2-HMAC-SHA256 after validating security parameters
    public static byte[] Derive(string password, byte[] salt, int iterations)
    {
        if (salt.Length != 16 || iterations < 600_000 || iterations > 2_000_000)
            throw new ClinicException("Invalid password hashing configuration.");

        return Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
    }

    // Enforces password/passphrase length boundaries (12–128 characters) and rejects blank strings
    public static void ValidateNewPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 12 || password.Length > 128)
            throw new ClinicException("Use a password or passphrase containing 12–128 characters.");
    }
}