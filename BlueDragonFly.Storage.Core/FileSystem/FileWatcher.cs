namespace BlueDragonFly.Storage.Core.FileSystem;

public sealed class FileWatcher : IDisposable
{
    private readonly FileSystemWatcher watcher;

    public FileWatcher(string path, string filter = "*.*", bool includeSubdirectories = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(filter);

        watcher = new FileSystemWatcher(path, filter)
        {
            IncludeSubdirectories = includeSubdirectories,
            EnableRaisingEvents = false
        };
    }

    public event FileSystemEventHandler? Created
    {
        add => watcher.Created += value;
        remove => watcher.Created -= value;
    }

    public event FileSystemEventHandler? FileCreated
    {
        add => watcher.Created += value;
        remove => watcher.Created -= value;
    }

    public event FileSystemEventHandler? Deleted
    {
        add => watcher.Deleted += value;
        remove => watcher.Deleted -= value;
    }

    public event FileSystemEventHandler? FileDeleted
    {
        add => watcher.Deleted += value;
        remove => watcher.Deleted -= value;
    }

    public event FileSystemEventHandler? Changed
    {
        add => watcher.Changed += value;
        remove => watcher.Changed -= value;
    }

    public event FileSystemEventHandler? FileChanged
    {
        add => watcher.Changed += value;
        remove => watcher.Changed -= value;
    }

    public event RenamedEventHandler? Renamed
    {
        add => watcher.Renamed += value;
        remove => watcher.Renamed -= value;
    }

    public bool IsRunning => watcher.EnableRaisingEvents;

    public void Start()
    {
        watcher.EnableRaisingEvents = true;
    }

    public void Stop()
    {
        watcher.EnableRaisingEvents = false;
    }

    public void Dispose()
    {
        watcher.Dispose();
    }
}
