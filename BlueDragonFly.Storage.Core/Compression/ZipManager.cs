namespace BlueDragonFly.Storage.Core.Compression;

using System.IO.Compression;

public static class ZipManager
{
    public static void Compress(string folder, string outputZip)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputZip);

        if (!Directory.Exists(folder))
        {
            throw new DirectoryNotFoundException($"Folder was not found: {folder}");
        }

        EnsureParentDirectory(outputZip);

        string sourceRoot = Path.GetFullPath(folder);
        string destinationZip = Path.GetFullPath(outputZip);

        if (File.Exists(destinationZip))
        {
            File.Delete(destinationZip);
        }

        using FileStream zipStream = new(destinationZip, FileMode.CreateNew);
        using ZipArchive archive = new(zipStream, ZipArchiveMode.Create);

        foreach (string file in Directory.EnumerateFiles(sourceRoot, "*", SearchOption.AllDirectories))
        {
            string fullPath = Path.GetFullPath(file);

            if (string.Equals(fullPath, destinationZip, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string entryName = Path.GetRelativePath(sourceRoot, fullPath);
            archive.CreateEntryFromFile(fullPath, entryName, CompressionLevel.Optimal);
        }
    }

    public static Task CompressAsync(string folder, string outputZip, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Compress(folder, outputZip);
        }, cancellationToken);
    }

    public static void Extract(string zip, string destination)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zip);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);

        Directory.CreateDirectory(destination);
        ZipFile.ExtractToDirectory(zip, destination, overwriteFiles: true);
    }

    public static Task ExtractAsync(string zip, string destination, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Extract(zip, destination);
        }, cancellationToken);
    }

    internal static byte[] CompressFileToBytes(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);

        using MemoryStream stream = new();

        using (ZipArchive archive = new(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            archive.CreateEntryFromFile(file, Path.GetFileName(file), CompressionLevel.Optimal);
        }

        return stream.ToArray();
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
