namespace BlueDragonFly.Storage.Core.Hashing;

using System.Security.Cryptography;

public static class FileHash
{
    public static string MD5(string file)
    {
        return Calculate(file, HashAlgorithmType.MD5);
    }

    public static string SHA1(string file)
    {
        return Calculate(file, HashAlgorithmType.SHA1);
    }

    public static string SHA256(string file)
    {
        return Calculate(file, HashAlgorithmType.SHA256);
    }

    public static string SHA384(string file)
    {
        return Calculate(file, HashAlgorithmType.SHA384);
    }

    public static string SHA512(string file)
    {
        return Calculate(file, HashAlgorithmType.SHA512);
    }

    public static string Calculate(string file, HashAlgorithmType algorithmType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);

        using HashAlgorithm algorithm = CreateAlgorithm(algorithmType);
        using FileStream stream = File.OpenRead(file);
        byte[] hash = algorithm.ComputeHash(stream);

        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static async Task<string> CalculateAsync(
        string file,
        HashAlgorithmType algorithmType,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);

        using HashAlgorithm algorithm = CreateAlgorithm(algorithmType);
        await using FileStream stream = File.OpenRead(file);
        byte[] hash = await algorithm.ComputeHashAsync(stream, cancellationToken);

        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static HashAlgorithm CreateAlgorithm(HashAlgorithmType algorithmType)
    {
        return algorithmType switch
        {
            HashAlgorithmType.MD5 => System.Security.Cryptography.MD5.Create(),
            HashAlgorithmType.SHA1 => System.Security.Cryptography.SHA1.Create(),
            HashAlgorithmType.SHA256 => System.Security.Cryptography.SHA256.Create(),
            HashAlgorithmType.SHA384 => System.Security.Cryptography.SHA384.Create(),
            HashAlgorithmType.SHA512 => System.Security.Cryptography.SHA512.Create(),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithmType), algorithmType, null)
        };
    }
}
