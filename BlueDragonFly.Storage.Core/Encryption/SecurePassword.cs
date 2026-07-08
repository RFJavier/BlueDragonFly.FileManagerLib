namespace BlueDragonFly.Storage.Core.Encryption;

using System.Security.Cryptography;
using System.Text;

public static class SecurePassword
{
    public const int DefaultSaltSize = 16;
    public const int DefaultKeySize = 32;
    public const int DefaultIterations = 100_000;

    public static byte[] GenerateSalt()
    {
        return RandomNumberGenerator.GetBytes(DefaultSaltSize);
    }

    public static byte[] DeriveKey(string password, byte[] salt)
    {
        return DeriveKey(password, salt, DefaultKeySize, DefaultIterations);
    }

    public static byte[] DeriveKey(string password, byte[] salt, int keySize, int iterations)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        ArgumentNullException.ThrowIfNull(salt);

        if (salt.Length == 0)
        {
            throw new ArgumentException("Salt cannot be empty.", nameof(salt));
        }

        if (keySize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(keySize), keySize, "Key size must be greater than zero.");
        }

        if (iterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iterations), iterations, "Iterations must be greater than zero.");
        }

        return Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            keySize);
    }
}
