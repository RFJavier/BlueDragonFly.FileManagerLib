using BlueDragonFly.Storage.Core.Compression;
using BlueDragonFly.Storage.Core.Encryption;
using BlueDragonFly.Storage.Core.FileSystem;
using BlueDragonFly.Storage.Core.Fluent;
using BlueDragonFly.Storage.Core.Hashing;

string source = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage", "a.txt");
string destination = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage.Backup", "a.txt");
string encryptedFile = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage.Backup", "a.txt.aes");
string decryptedFile = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage.Backup", "a.decrypted.txt");
string zipFile = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage.Backup", "storage.zip");
string zipExtract = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage.Backup", "Extracted");
string fluentFile = Path.Combine(Path.GetTempPath(), "BlueDragonFly.Storage.Backup", "fluent.aes");
string password = "change-this-password";

FileManager.WriteText(source, "BlueDragonFly Storage demo");
await FileManager.ReplaceAsync(source, destination);
await Aes256Encryption.EncryptFileAsync(destination, encryptedFile, password);
await Aes256Encryption.DecryptFileAsync(encryptedFile, decryptedFile, password);
ZipManager.Compress(Path.GetDirectoryName(destination)!, zipFile);
ZipManager.Extract(zipFile, zipExtract);
Storage
    .File(destination)
    .Compress()
    .Encrypt(password)
    .Hash()
    .Save(fluentFile);

string hash = await FileHash.CalculateAsync(destination, HashAlgorithmType.SHA256);
bool same = await HashComparer.AreEqualAsync(source, destination, HashAlgorithmType.SHA256);
FileInfoEx info = await FileManager.GetInfoAsync(destination);
EncryptionKey aesKey = KeyGenerator.CreateAes256();
byte[] encryptedBytes = Aes256Encryption.Encrypt(FileManager.ReadBytes(destination), password);
byte[] derivedKey = SecurePassword.DeriveKey(password, SecurePassword.GenerateSalt());

Console.WriteLine(FileManager.ReadText(destination));
Console.WriteLine($"Decrypted: {FileManager.ReadText(decryptedFile)}");
Console.WriteLine($"SHA256: {hash}");
Console.WriteLine($"Same content: {same}");
Console.WriteLine($"Size: {info.Size}");
Console.WriteLine($"Extension: {info.Extension}");
Console.WriteLine($"Created: {info.Created}");
Console.WriteLine($"Modified: {info.Modified}");
Console.WriteLine($"Info hash: {info.Hash}");
Console.WriteLine($"AES key bytes: {aesKey.Key.Length}");
Console.WriteLine($"AES IV bytes: {aesKey.IV.Length}");
Console.WriteLine($"Encrypted bytes: {encryptedBytes.Length}");
Console.WriteLine($"Derived key bytes: {derivedKey.Length}");
Console.WriteLine($"Zip exists: {FileManager.Exists(zipFile)}");
Console.WriteLine($"Fluent output exists: {FileManager.Exists(fluentFile)}");
