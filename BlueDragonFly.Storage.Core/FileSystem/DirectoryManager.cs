namespace BlueDragonFly.Storage.Core.FileSystem;

public static class DirectoryManager
{
    public static void Create(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        Directory.CreateDirectory(path);
    }

    public static Task CreateAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Create(path);
        return Task.CompletedTask;
    }

    public static void Delete(string path)
    {
        Delete(path, recursive: true);
    }

    public static Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Delete(path);
        return Task.CompletedTask;
    }

    public static void Delete(string path, bool recursive)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive);
        }
    }

    public static bool Exists(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return Directory.Exists(path);
    }

    public static Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Exists(path));
    }

    public static string[] GetFiles(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return Directory.GetFiles(path);
    }

    public static Task<string[]> GetFilesAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetFiles(path));
    }

    public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(searchPattern);

        return Directory.GetFiles(path, searchPattern, searchOption);
    }

    public static string[] GetDirectories(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return Directory.GetDirectories(path);
    }

    public static Task<string[]> GetDirectoriesAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetDirectories(path));
    }

    public static string[] GetDirectories(string path, string searchPattern, SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(searchPattern);

        return Directory.GetDirectories(path, searchPattern, searchOption);
    }

    public static void Copy(string source, string destination)
    {
        Copy(source, destination, overwrite: false);
    }

    public static Task CopyAsync(string source, string destination, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Copy(source, destination);
        }, cancellationToken);
    }

    public static void Copy(string source, string destination, bool overwrite)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);

        if (!Directory.Exists(source))
        {
            throw new DirectoryNotFoundException($"Source directory was not found: {source}");
        }

        CopyDirectory(source, destination, overwrite);
    }

    private static void CopyDirectory(string source, string destination, bool overwrite)
    {
        Directory.CreateDirectory(destination);

        foreach (string file in Directory.GetFiles(source))
        {
            string targetFile = Path.Combine(destination, Path.GetFileName(file));
            File.Copy(file, targetFile, overwrite);
        }

        foreach (string directory in Directory.GetDirectories(source))
        {
            string targetDirectory = Path.Combine(destination, Path.GetFileName(directory));
            CopyDirectory(directory, targetDirectory, overwrite);
        }
    }
}
