# BlueDragonFly.Storage

`BlueDragonFly.Storage` is a .NET library for file management, hashing, encryption, compression, watching, and fluent file pipelines.

- [LICENSE](LICENSE) — MIT License
- [Architecture](docs/Architecture.md) — technical design and namespace reference
- [Changelog](docs/Changelog.md) — version history and release notes

## What it includes

- `BlueDragonFly.Storage.Core.FileSystem`
  - `FileManager`
  - `DirectoryManager`
  - `FileCopier`
  - `FileMover`
  - `FileWatcher`
- `BlueDragonFly.Storage.Core.Hashing`
  - `FileHash`
  - `HashAlgorithmType`
  - `HashComparer`
- `BlueDragonFly.Storage.Core.Encryption`
  - `Aes256Encryption`
  - `KeyGenerator`
  - `SecurePassword`
  - `EncryptionKey`
  - `EncryptionResult`
- `BlueDragonFly.Storage.Core.Compression`
  - `ZipManager`
- `BlueDragonFly.Storage.Core.Fluent`
  - `Storage`
  - `StorageFilePipeline`

## Use it in another system

### Option 1: Project reference

If you are working in another solution, add a project reference to `BlueDragonFly.Storage.Core`:

```xml
<ItemGroup>
  <ProjectReference Include="..\BlueDragonFly.Storage.Core\BlueDragonFly.Storage.Core.csproj" />
</ItemGroup>
```

Then import the namespaces you need:

```csharp
using BlueDragonFly.Storage.Core.FileSystem;
using BlueDragonFly.Storage.Core.Hashing;
using BlueDragonFly.Storage.Core.Encryption;
using BlueDragonFly.Storage.Core.Compression;
using BlueDragonFly.Storage.Core.Fluent;
```

### Option 2: Package reference

If you later publish the library as a NuGet package, consume it as a normal package reference from your other system.

## Quick start

### 1. File operations

```csharp
FileManager.WriteText(@"C:\Temp\a.txt", "hello");
FileManager.Copy(@"C:\Temp\a.txt", @"D:\Backup\a.txt");
FileManager.Move(@"D:\Backup\a.txt", @"D:\Backup\a2.txt");
FileManager.Delete(@"D:\Backup\a2.txt");
```

### 2. Read file info

```csharp
FileInfoEx info = FileManager.GetInfo(@"C:\Temp\a.txt");

long size = info.Size;
string extension = info.Extension;
DateTime created = info.Created;
DateTime modified = info.Modified;
string hash = info.Hash;
```

### 3. Hashing

```csharp
string hash = FileHash.SHA256(@"C:\Temp\a.txt");

string hash2 = FileHash.Calculate(
    @"C:\Temp\a.txt",
    HashAlgorithmType.SHA256);

bool same = HashComparer.AreEqual(
    @"C:\Temp\a1.txt",
    @"C:\Temp\a2.txt",
    HashAlgorithmType.SHA256);
```

Supported hash algorithms:

- `MD5`
- `SHA1`
- `SHA256`
- `SHA384`
- `SHA512`

### 4. AES-256 encryption

```csharp
Aes256Encryption.EncryptFile(
    @"C:\Temp\input.txt",
    @"C:\Temp\output.aes",
    "password");

Aes256Encryption.DecryptFile(
    @"C:\Temp\output.aes",
    @"C:\Temp\decrypted.txt",
    "password");

byte[] encrypted = Aes256Encryption.Encrypt(
    FileManager.ReadBytes(@"C:\Temp\input.txt"),
    "password");
```

### 5. Key generation

```csharp
string key = KeyGenerator.Generate(32);
string iv = KeyGenerator.GenerateIV();

EncryptionKey aesKey = KeyGenerator.CreateAes256();
```

### 6. Secure password derivation

```csharp
byte[] salt = SecurePassword.GenerateSalt();
byte[] key = SecurePassword.DeriveKey("password", salt);
```

### 7. Compression

```csharp
ZipManager.Compress(
    @"C:\Temp\Folder",
    @"C:\Temp\Folder.zip");

ZipManager.Extract(
    @"C:\Temp\Folder.zip",
    @"C:\Temp\Extracted");
```

### 8. Watcher

```csharp
using FileWatcher watcher = new(@"C:\Temp");

watcher.FileCreated += (_, e) => Console.WriteLine($"Created: {e.FullPath}");
watcher.FileDeleted += (_, e) => Console.WriteLine($"Deleted: {e.FullPath}");
watcher.FileChanged += (_, e) => Console.WriteLine($"Changed: {e.FullPath}");

watcher.Start();
```

### 9. Fluent API

```csharp
Storage
    .File(@"C:\Temp\input.txt")
    .Encrypt("password")
    .Hash()
    .Save(@"C:\Temp\output.aes");

Storage
    .File(@"C:\Temp\input.txt")
    .Compress()
    .Encrypt("password")
    .Save(@"C:\Temp\output.zip.aes");
```

### 10. Async API

```csharp
await FileManager.CopyAsync(@"C:\Temp\a.txt", @"D:\Backup\a.txt");
await FileManager.DeleteAsync(@"D:\Backup\a.txt");
string hash = await FileHash.CalculateAsync(@"C:\Temp\a.txt", HashAlgorithmType.SHA256);
await Aes256Encryption.EncryptFileAsync(@"C:\Temp\a.txt", @"C:\Temp\a.txt.aes", "password");
await ZipManager.CompressAsync(@"C:\Temp\Folder", @"C:\Temp\Folder.zip");
```

## Example architecture

```text
BlueDragonFly.Storage.Core
├── Compression
│   └── ZipManager
├── Encryption
│   ├── Aes256Encryption
│   ├── KeyGenerator
│   ├── SecurePassword
│   ├── EncryptionKey
│   └── EncryptionResult
├── FileSystem
│   ├── FileManager
│   ├── DirectoryManager
│   ├── FileCopier
│   ├── FileMover
│   ├── FileWatcher
│   └── FileInfoEx
├── Hashing
│   ├── FileHash
│   ├── HashAlgorithmType
│   └── HashComparer
└── Fluent
    ├── Storage
    └── StorageFilePipeline
```

## Notes

- `SHA256` is the recommended default hash algorithm.
- `SecurePassword.DeriveKey` uses PBKDF2 and should be preferred over using the password directly as an AES key.
- `ZipManager.Compress` supports output paths inside the source folder and skips the output archive automatically.

