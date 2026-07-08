namespace BlueDragonFly.Storage.Core.Fluent;

using BlueDragonFly.Storage.Core.Compression;
using BlueDragonFly.Storage.Core.Encryption;
using BlueDragonFly.Storage.Core.Hashing;

public sealed class StorageFilePipeline
{
    private readonly byte[] data;

    private StorageFilePipeline(string sourcePath, byte[] data, string? hash)
    {
        SourcePath = sourcePath;
        this.data = data;
        HashValue = hash;
    }

    public string SourcePath { get; }

    public string? HashValue { get; }

    public static StorageFilePipeline FromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return new StorageFilePipeline(path, System.IO.File.ReadAllBytes(path), hash: null);
    }

    public StorageFilePipeline Compress()
    {
        return new StorageFilePipeline(SourcePath, ZipManager.CompressFileToBytes(SourcePath), HashValue);
    }

    public StorageFilePipeline Encrypt(string password)
    {
        return new StorageFilePipeline(SourcePath, Aes256Encryption.Encrypt(data, password), HashValue);
    }

    public StorageFilePipeline Hash(HashAlgorithmType algorithmType = HashAlgorithmType.SHA256)
    {
        string hash = CalculateHash(data, algorithmType);

        return new StorageFilePipeline(SourcePath, data, hash);
    }

    public void Save(string output)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(output);
        EnsureParentDirectory(output);
        System.IO.File.WriteAllBytes(output, data);
    }

    public async Task SaveAsync(string output, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(output);
        EnsureParentDirectory(output);
        await System.IO.File.WriteAllBytesAsync(output, data, cancellationToken);
    }

    public byte[] ToArray()
    {
        return data.ToArray();
    }

    private static string CalculateHash(byte[] value, HashAlgorithmType algorithmType)
    {
        using System.Security.Cryptography.HashAlgorithm algorithm = algorithmType switch
        {
            HashAlgorithmType.MD5 => System.Security.Cryptography.MD5.Create(),
            HashAlgorithmType.SHA1 => System.Security.Cryptography.SHA1.Create(),
            HashAlgorithmType.SHA256 => System.Security.Cryptography.SHA256.Create(),
            HashAlgorithmType.SHA384 => System.Security.Cryptography.SHA384.Create(),
            HashAlgorithmType.SHA512 => System.Security.Cryptography.SHA512.Create(),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithmType), algorithmType, null)
        };

        return Convert.ToHexString(algorithm.ComputeHash(value)).ToLowerInvariant();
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
