namespace BlueDragonFly.Storage.Core.FileSystem;

public static class FileMover
{
    public static void Move(string source, string destination)
    {
        Move(source, destination, overwrite: false);
    }

    public static Task MoveAsync(string source, string destination, CancellationToken cancellationToken = default)
    {
        return FileManager.MoveAsync(source, destination, cancellationToken);
    }

    public static void Move(string source, string destination, bool overwrite)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        FileManager.EnsureParentDirectory(destination);

        File.Move(source, destination, overwrite);
    }
}
