namespace BlueDragonFly.Storage.Tests;

using BlueDragonFly.Storage.Core.Compression;
using BlueDragonFly.Storage.Core.Encryption;
using BlueDragonFly.Storage.Core.FileSystem;
using BlueDragonFly.Storage.Core.Fluent;
using BlueDragonFly.Storage.Core.Hashing;

public class UnitTest1
{
    [Fact]
    public void FileManagerWritesReadsAndCopiesText()
    {
        string root = CreateTempDirectory();
        string source = Path.Combine(root, "source", "a.txt");
        string destination = Path.Combine(root, "backup", "a.txt");

        FileManager.WriteText(source, "hello storage");
        FileManager.Copy(source, destination);

        Assert.True(FileManager.Exists(source));
        Assert.Equal("hello storage", FileManager.ReadText(destination));
    }

    [Fact]
    public void DirectoryManagerCopiesDirectoryRecursively()
    {
        string root = CreateTempDirectory();
        string source = Path.Combine(root, "source");
        string nestedFile = Path.Combine(source, "nested", "a.txt");
        string destination = Path.Combine(root, "destination");

        FileManager.WriteText(nestedFile, "recursive");

        DirectoryManager.Copy(source, destination);

        Assert.True(DirectoryManager.Exists(destination));
        Assert.Equal("recursive", FileManager.ReadText(Path.Combine(destination, "nested", "a.txt")));
    }

    [Fact]
    public void FileHashCalculatesKnownSha256()
    {
        string root = CreateTempDirectory();
        string file = Path.Combine(root, "hash.txt");

        FileManager.WriteText(file, "abc");

        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", FileHash.SHA256(file));
        Assert.Equal(FileHash.SHA256(file), FileHash.Calculate(file, HashAlgorithmType.SHA256));
    }

    [Fact]
    public void HashComparerDetectsEqualFiles()
    {
        string root = CreateTempDirectory();
        string file1 = Path.Combine(root, "a.txt");
        string file2 = Path.Combine(root, "b.txt");

        FileManager.WriteText(file1, "same");
        FileManager.WriteText(file2, "same");

        Assert.True(HashComparer.AreEqual(file1, file2, HashAlgorithmType.SHA256));
    }

    [Fact]
    public void FileManagerGetsExtendedInfo()
    {
        string root = CreateTempDirectory();
        string file = Path.Combine(root, "info.txt");

        FileManager.WriteText(file, "info");

        FileInfoEx info = FileManager.GetInfo(file);

        Assert.Equal("info.txt", info.Name);
        Assert.Equal(4, info.Size);
        Assert.Equal(".txt", info.Extension);
        Assert.False(string.IsNullOrWhiteSpace(info.Hash));
        Assert.Equal(FileHash.SHA256(file), info.Hash);
    }

    [Fact]
    public void Aes256EncryptionEncryptsAndDecryptsBytes()
    {
        byte[] data = "secret data"u8.ToArray();
        string password = "strong-password";

        byte[] encrypted = Aes256Encryption.Encrypt(data, password);
        byte[] decrypted = Aes256Encryption.Decrypt(encrypted, password);

        Assert.NotEqual(data, encrypted);
        Assert.Equal(data, decrypted);
    }

    [Fact]
    public void Aes256EncryptionEncryptsAndDecryptsFiles()
    {
        string root = CreateTempDirectory();
        string input = Path.Combine(root, "plain.txt");
        string encrypted = Path.Combine(root, "encrypted", "plain.txt.aes");
        string output = Path.Combine(root, "decrypted", "plain.txt");

        FileManager.WriteText(input, "file secret");

        Aes256Encryption.EncryptFile(input, encrypted, "strong-password");
        Aes256Encryption.DecryptFile(encrypted, output, "strong-password");

        Assert.True(FileManager.Exists(encrypted));
        Assert.Equal("file secret", FileManager.ReadText(output));
    }

    [Fact]
    public void KeyGeneratorCreatesAes256KeyAndIV()
    {
        EncryptionKey key = KeyGenerator.CreateAes256();

        Assert.Equal(32, key.Key.Length);
        Assert.Equal(16, key.IV.Length);
        Assert.False(string.IsNullOrWhiteSpace(KeyGenerator.Generate(32)));
        Assert.False(string.IsNullOrWhiteSpace(KeyGenerator.GenerateIV()));
    }

    [Fact]
    public void SecurePasswordDerivesStableKeyForSameSalt()
    {
        byte[] salt = SecurePassword.GenerateSalt();

        byte[] first = SecurePassword.DeriveKey("strong-password", salt);
        byte[] second = SecurePassword.DeriveKey("strong-password", salt);

        Assert.Equal(32, first.Length);
        Assert.Equal(first, second);
    }

    [Fact]
    public void ZipManagerCompressesAndExtractsFolder()
    {
        string root = CreateTempDirectory();
        string folder = Path.Combine(root, "folder");
        string file = Path.Combine(folder, "a.txt");
        string zip = Path.Combine(root, "archive", "files.zip");
        string extracted = Path.Combine(root, "extracted");

        FileManager.WriteText(file, "zip me");

        ZipManager.Compress(folder, zip);
        ZipManager.Extract(zip, extracted);

        Assert.True(FileManager.Exists(zip));
        Assert.Equal("zip me", FileManager.ReadText(Path.Combine(extracted, "a.txt")));
    }

    [Fact]
    public void ZipManagerSkipsOutputZipWhenItIsInsideSourceFolder()
    {
        string root = CreateTempDirectory();
        string file = Path.Combine(root, "a.txt");
        string zip = Path.Combine(root, "storage.zip");
        string extracted = Path.Combine(root, "extracted");

        FileManager.WriteText(file, "inside output case");

        ZipManager.Compress(root, zip);
        ZipManager.Extract(zip, extracted);

        Assert.True(FileManager.Exists(zip));
        Assert.Equal("inside output case", FileManager.ReadText(Path.Combine(extracted, "a.txt")));
        Assert.False(FileManager.Exists(Path.Combine(extracted, "storage.zip")));
    }

    [Fact]
    public void FileWatcherExposesFriendlyEvents()
    {
        string root = CreateTempDirectory();

        using FileWatcher watcher = new(root);
        watcher.FileCreated += (_, _) => { };
        watcher.FileDeleted += (_, _) => { };
        watcher.FileChanged += (_, _) => { };

        Assert.False(watcher.IsRunning);
    }

    [Fact]
    public void FluentStorageCompressesEncryptsHashesAndSaves()
    {
        string root = CreateTempDirectory();
        string file = Path.Combine(root, "source.txt");
        string output = Path.Combine(root, "output", "source.zip.aes");

        FileManager.WriteText(file, "fluent api");

        StorageFilePipeline pipeline = Storage
            .File(file)
            .Compress()
            .Encrypt("strong-password")
            .Hash();

        pipeline.Save(output);

        Assert.True(FileManager.Exists(output));
        Assert.False(string.IsNullOrWhiteSpace(pipeline.HashValue));
    }

    [Fact]
    public async Task AsyncOperationsWork()
    {
        string root = CreateTempDirectory();
        string source = Path.Combine(root, "source.txt");
        string copy = Path.Combine(root, "copy.txt");
        string encrypted = Path.Combine(root, "copy.txt.aes");
        string decrypted = Path.Combine(root, "decrypted.txt");

        await FileManager.WriteTextAsync(source, "async data");
        await FileManager.CopyAsync(source, copy);
        string hash = await FileHash.CalculateAsync(copy, HashAlgorithmType.SHA256);
        await Aes256Encryption.EncryptFileAsync(copy, encrypted, "strong-password");
        await Aes256Encryption.DecryptFileAsync(encrypted, decrypted, "strong-password");

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.True(await FileManager.ExistsAsync(copy));
        Assert.Equal("async data", await FileManager.ReadTextAsync(decrypted));
    }

    private static string CreateTempDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
