namespace BlueDragonFly.Storage.Core.Fluent;

public static class Storage
{
    public static StorageFilePipeline File(string path)
    {
        return StorageFilePipeline.FromFile(path);
    }
}
