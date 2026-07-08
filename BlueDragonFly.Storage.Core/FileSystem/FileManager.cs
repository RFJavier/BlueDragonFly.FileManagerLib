namespace BlueDragonFly.Storage.Core.FileSystem;

using BlueDragonFly.Storage.Core.Hashing;

public static class FileManager
{
    public static void Create(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        EnsureParentDirectory(path);

        using FileStream _ = File.Create(path);
    }

    public static Task CreateAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Create(path);
        return Task.CompletedTask;
    }

    public static void Delete(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    public static Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Delete(path);
        return Task.CompletedTask;
    }

    public static void Copy(string source, string destination)
    {
        FileCopier.Copy(source, destination);
    }

    public static async Task CopyAsync(string source, string destination, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        EnsureParentDirectory(destination);

        await using FileStream sourceStream = File.OpenRead(source);
        await using FileStream destinationStream = File.Create(destination);
        await sourceStream.CopyToAsync(destinationStream, cancellationToken);
    }

    public static void Move(string source, string destination)
    {
        FileMover.Move(source, destination);
    }

    public static Task MoveAsync(string source, string destination, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Move(source, destination);
        return Task.CompletedTask;
    }

    public static void Replace(string source, string destination)
    {
        FileCopier.Copy(source, destination, overwrite: true);
    }

    public static async Task ReplaceAsync(string source, string destination, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        EnsureParentDirectory(destination);

        await using FileStream sourceStream = File.OpenRead(source);
        await using FileStream destinationStream = File.Create(destination);
        await sourceStream.CopyToAsync(destinationStream, cancellationToken);
    }

    public static bool Exists(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return File.Exists(path);
    }

    public static Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Exists(path));
    }

    public static string ReadText(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return File.ReadAllText(path);
    }

    public static async Task<string> ReadTextAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return await File.ReadAllTextAsync(path, cancellationToken);
    }

    public static void WriteText(string path, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(text);
        EnsureParentDirectory(path);

        File.WriteAllText(path, text);
    }

    public static async Task WriteTextAsync(string path, string text, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(text);
        EnsureParentDirectory(path);

        await File.WriteAllTextAsync(path, text, cancellationToken);
    }

    public static byte[] ReadBytes(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return File.ReadAllBytes(path);
    }

    public static async Task<byte[]> ReadBytesAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return await File.ReadAllBytesAsync(path, cancellationToken);
    }

    public static void WriteBytes(string path, byte[] data)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(data);
        EnsureParentDirectory(path);

        File.WriteAllBytes(path, data);
    }

    public static async Task WriteBytesAsync(string path, byte[] data, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(data);
        EnsureParentDirectory(path);

        await File.WriteAllBytesAsync(path, data, cancellationToken);
    }

    public static FileInfoEx GetInfo(string path)
    {
        return GetInfo(path, HashAlgorithmType.SHA256);
    }

    public static Task<FileInfoEx> GetInfoAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        return GetInfoAsync(path, HashAlgorithmType.SHA256, cancellationToken);
    }

    public static async Task<FileInfoEx> GetInfoAsync(
        string path,
        HashAlgorithmType algorithmType,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        FileInfo fileInfo = new(path);

        if (!fileInfo.Exists)
        {
            throw new FileNotFoundException($"File was not found: {path}", path);
        }

        return new FileInfoEx(
            fileInfo.FullName,
            fileInfo.Name,
            fileInfo.Length,
            fileInfo.Extension,
            fileInfo.CreationTime,
            fileInfo.LastWriteTime,
            await FileHash.CalculateAsync(fileInfo.FullName, algorithmType, cancellationToken));
    }

    public static FileInfoEx GetInfo(string path, HashAlgorithmType algorithmType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        FileInfo fileInfo = new(path);

        if (!fileInfo.Exists)
        {
            throw new FileNotFoundException($"File was not found: {path}", path);
        }

        return new FileInfoEx(
            fileInfo.FullName,
            fileInfo.Name,
            fileInfo.Length,
            fileInfo.Extension,
            fileInfo.CreationTime,
            fileInfo.LastWriteTime,
            FileHash.Calculate(fileInfo.FullName, algorithmType));
    }

    internal static void EnsureParentDirectory(string path)
    {
        string? directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
