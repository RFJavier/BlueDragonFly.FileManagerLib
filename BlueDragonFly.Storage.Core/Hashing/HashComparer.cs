namespace BlueDragonFly.Storage.Core.Hashing;

public static class HashComparer
{
    public static bool AreEqual(string file1, string file2, HashAlgorithmType algorithmType)
    {
        string firstHash = FileHash.Calculate(file1, algorithmType);
        string secondHash = FileHash.Calculate(file2, algorithmType);

        return StringComparer.OrdinalIgnoreCase.Equals(firstHash, secondHash);
    }

    public static async Task<bool> AreEqualAsync(
        string file1,
        string file2,
        HashAlgorithmType algorithmType,
        CancellationToken cancellationToken = default)
    {
        string firstHash = await FileHash.CalculateAsync(file1, algorithmType, cancellationToken);
        string secondHash = await FileHash.CalculateAsync(file2, algorithmType, cancellationToken);

        return StringComparer.OrdinalIgnoreCase.Equals(firstHash, secondHash);
    }
}
