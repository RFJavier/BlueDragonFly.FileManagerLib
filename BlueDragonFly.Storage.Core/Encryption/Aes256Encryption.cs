namespace BlueDragonFly.Storage.Core.Encryption;

using System.Security.Cryptography;
using System.Text;

public static class Aes256Encryption
{
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("BDFAES256");
    private const byte Version = 1;

    public static void EncryptFile(string input, string output, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);
        ArgumentException.ThrowIfNullOrWhiteSpace(output);

        byte[] data = File.ReadAllBytes(input);
        byte[] encrypted = Encrypt(data, password);
        EnsureParentDirectory(output);
        File.WriteAllBytes(output, encrypted);
    }

    public static async Task EncryptFileAsync(
        string input,
        string output,
        string password,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);
        ArgumentException.ThrowIfNullOrWhiteSpace(output);

        byte[] data = await File.ReadAllBytesAsync(input, cancellationToken);
        byte[] encrypted = Encrypt(data, password);
        EnsureParentDirectory(output);
        await File.WriteAllBytesAsync(output, encrypted, cancellationToken);
    }

    public static void DecryptFile(string input, string output, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);
        ArgumentException.ThrowIfNullOrWhiteSpace(output);

        byte[] encrypted = File.ReadAllBytes(input);
        byte[] data = Decrypt(encrypted, password);
        EnsureParentDirectory(output);
        File.WriteAllBytes(output, data);
    }

    public static async Task DecryptFileAsync(
        string input,
        string output,
        string password,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);
        ArgumentException.ThrowIfNullOrWhiteSpace(output);

        byte[] encrypted = await File.ReadAllBytesAsync(input, cancellationToken);
        byte[] data = Decrypt(encrypted, password);
        EnsureParentDirectory(output);
        await File.WriteAllBytesAsync(output, data, cancellationToken);
    }

    public static byte[] Encrypt(byte[] data, string password)
    {
        EncryptionResult result = EncryptToResult(data, password);

        return Pack(result);
    }

    public static byte[] Decrypt(byte[] encryptedData, string password)
    {
        ArgumentNullException.ThrowIfNull(encryptedData);

        EncryptionResult result = Unpack(encryptedData);
        byte[] key = SecurePassword.DeriveKey(password, result.Salt);

        using Aes aes = CreateAes(key, result.IV);
        using ICryptoTransform decryptor = aes.CreateDecryptor();

        return decryptor.TransformFinalBlock(result.Data, 0, result.Data.Length);
    }

    public static EncryptionResult EncryptToResult(byte[] data, string password)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        byte[] salt = SecurePassword.GenerateSalt();
        byte[] key = SecurePassword.DeriveKey(password, salt);
        byte[] iv = RandomNumberGenerator.GetBytes(KeyGenerator.AesBlockSize);

        using Aes aes = CreateAes(key, iv);
        using ICryptoTransform encryptor = aes.CreateEncryptor();
        byte[] encrypted = encryptor.TransformFinalBlock(data, 0, data.Length);

        return new EncryptionResult(encrypted, salt, iv);
    }

    private static Aes CreateAes(byte[] key, byte[] iv)
    {
        Aes aes = Aes.Create();
        aes.KeySize = 256;
        aes.BlockSize = 128;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = key;
        aes.IV = iv;

        return aes;
    }

    private static byte[] Pack(EncryptionResult result)
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream, Encoding.UTF8, leaveOpen: true);

        writer.Write(Magic);
        writer.Write(Version);
        writer.Write(result.Salt.Length);
        writer.Write(result.Salt);
        writer.Write(result.IV.Length);
        writer.Write(result.IV);
        writer.Write(result.Data.Length);
        writer.Write(result.Data);
        writer.Flush();

        return stream.ToArray();
    }

    private static EncryptionResult Unpack(byte[] encryptedData)
    {
        using MemoryStream stream = new(encryptedData);
        using BinaryReader reader = new(stream, Encoding.UTF8);

        byte[] magic = reader.ReadBytes(Magic.Length);

        if (!magic.SequenceEqual(Magic))
        {
            throw new CryptographicException("Invalid encrypted payload.");
        }

        byte version = reader.ReadByte();

        if (version != Version)
        {
            throw new CryptographicException($"Unsupported encrypted payload version: {version}.");
        }

        byte[] salt = reader.ReadBytes(ReadPositiveLength(reader, nameof(EncryptionResult.Salt)));
        byte[] iv = reader.ReadBytes(ReadPositiveLength(reader, nameof(EncryptionResult.IV)));
        byte[] data = reader.ReadBytes(ReadPositiveLength(reader, nameof(EncryptionResult.Data)));

        return new EncryptionResult(data, salt, iv);
    }

    private static int ReadPositiveLength(BinaryReader reader, string field)
    {
        int length = reader.ReadInt32();

        if (length <= 0)
        {
            throw new CryptographicException($"Invalid encrypted payload field length: {field}.");
        }

        return length;
    }

    private static void EnsureParentDirectory(string path)
    {
        string? directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
