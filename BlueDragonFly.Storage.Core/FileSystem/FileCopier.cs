namespace BlueDragonFly.Storage.Core.FileSystem;

public static class FileCopier
{
    public static void Copy(string source, string destination)
    {
        Copy(source, destination, overwrite: false);
    }

    public static async Task CopyAsync(string source, string destination, CancellationToken cancellationToken = default)
    {
        await FileManager.CopyAsync(source, destination, cancellationToken);
    }

    public static void Copy(string source, string destination, bool overwrite)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        FileManager.EnsureParentDirectory(destination);

        File.Copy(source, destination, overwrite);
    }
}
