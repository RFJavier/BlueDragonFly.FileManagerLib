namespace BlueDragonFly.Storage.Core.Encryption;

public sealed record EncryptionKey(byte[] Key, byte[] IV);
