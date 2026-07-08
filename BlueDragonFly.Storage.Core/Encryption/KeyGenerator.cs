namespace BlueDragonFly.Storage.Core.Encryption;

using System.Security.Cryptography;

public static class KeyGenerator
{
    public const int Aes256KeySize = 32;
    public const int AesBlockSize = 16;

    public static string Generate(int length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), length, "Length must be greater than zero.");
        }

        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(length));
    }

    public static string GenerateIV()
    {
        return Generate(AesBlockSize);
    }

    public static EncryptionKey CreateAes256()
    {
        return new EncryptionKey(
            RandomNumberGenerator.GetBytes(Aes256KeySize),
            RandomNumberGenerator.GetBytes(AesBlockSize));
    }
}
