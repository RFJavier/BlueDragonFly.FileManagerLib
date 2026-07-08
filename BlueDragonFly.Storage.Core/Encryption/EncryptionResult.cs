namespace BlueDragonFly.Storage.Core.Encryption;

public sealed record EncryptionResult(byte[] Data, byte[] Salt, byte[] IV);
