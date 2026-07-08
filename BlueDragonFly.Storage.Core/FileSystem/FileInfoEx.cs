namespace BlueDragonFly.Storage.Core.FileSystem;

public sealed record FileInfoEx(
    string Path,
    string Name,
    long Size,
    string Extension,
    DateTime Created,
    DateTime Modified,
    string Hash);
