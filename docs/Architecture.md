# BlueDragonFly.Storage - Architecture

## Overview

`BlueDragonFly.Storage` is a .NET 10 class library that provides a cohesive, easy-to-use API for common file-system operations. It wraps the standard .NET file I/O, cryptographic, and compression APIs behind static helpers, immutable data records, and a small fluent pipeline, so consumers can perform file management, hashing, encryption, compression, and watching without reimplementing boilerplate.

## Project structure

```text
BlueDragonFly.Storage.slnx
├── BlueDragonFly.Storage.Core          Core library (net10.0)
│   ├── Compression
│   │   └── ZipManager.cs
│   ├── Encryption
│   │   ├── Aes256Encryption.cs
│   │   ├── EncryptionKey.cs
│   │   ├── EncryptionResult.cs
│   │   ├── KeyGenerator.cs
│   │   └── SecurePassword.cs
│   ├── FileSystem
│   │   ├── DirectoryManager.cs
│   │   ├── FileCopier.cs
│   │   ├── FileInfoEx.cs
│   │   ├── FileManager.cs
│   │   ├── FileMover.cs
│   │   └── FileWatcher.cs
│   ├── Fluent
│   │   ├── Storage.cs
│   │   └── StorageFilePipeline.cs
│   └── Hashing
│       ├── FileHash.cs
│       ├── HashAlgorithmType.cs
│       └── HashComparer.cs
├── BlueDragonFly.Storage.Demo          Console demo application
└── BlueDragonFly.Storage.Tests         Unit tests
```

## Design principles

| Principle | Description |
|-----------|-------------|
| **Static facades** | Most features are exposed through static classes (`FileManager`, `DirectoryManager`, `FileHash`, `ZipManager`, etc.) for discoverability and low ceremony. |
| **Async parity** | Every non-trivial synchronous method has an async counterpart that accepts a `CancellationToken`. |
| **Immutability** | Data records (`FileInfoEx`, `EncryptionKey`, `EncryptionResult`) are immutable C# records. The fluent pipeline is also immutable: each step returns a new `StorageFilePipeline` instance. |
| **Safe defaults** | SHA-256 is the default hash algorithm, AES-256-CBC is the only encryption mode, and PBKDF2 with 100,000 iterations derives keys from passwords. |
| **Fail fast** | Public entry points validate arguments with `ArgumentException.ThrowIfNullOrWhiteSpace`, `ArgumentNullException.ThrowIfNull`, and explicit guard clauses. |
| **No external dependencies** | The core library relies exclusively on the .NET base class libraries (`System.IO`, `System.IO.Compression`, `System.Security.Cryptography`). |

## Namespace reference

### `BlueDragonFly.Storage.Core.FileSystem`

Covers file and directory I/O, metadata, copying, moving, and filesystem watching.

- **`FileManager`** — central static facade for creating, deleting, copying, moving, replacing, reading, writing, and inspecting files.
- **`DirectoryManager`** — static facade for creating, deleting, listing, and recursively copying directories.
- **`FileCopier`** / **`FileMover`** — thin static wrappers over `System.IO.File.Copy` and `System.IO.File.Move` with optional overwrite.
- **`FileWatcher`** — wrapper around `System.IO.FileSystemWatcher` that exposes `Created`, `Deleted`, `Changed`, and `Renamed` events and explicit `Start`/`Stop` methods.
- **`FileInfoEx`** — immutable record that aggregates full path, name, size, extension, creation time, last-write time, and a content hash.

### `BlueDragonFly.Storage.Core.Hashing`

Provides file hashing and hash comparison.

- **`HashAlgorithmType`** — enum with `MD5`, `SHA1`, `SHA256`, `SHA384`, and `SHA512`.
- **`FileHash`** — static helpers `MD5`, `SHA1`, `SHA256`, `SHA384`, `SHA512`, plus `Calculate`/`CalculateAsync` for any algorithm.
- **`HashComparer`** — compares two files by computing and comparing their hashes.

Hashes are returned as lowercase hex strings.

### `BlueDragonFly.Storage.Core.Encryption`

Implements AES-256 file and byte-array encryption with PBKDF2 key derivation.

- **`Aes256Encryption`** — `EncryptFile`/`DecryptFile` and `Encrypt`/`Decrypt` for byte arrays, plus async variants.
- **`SecurePassword`** — generates random salts and derives AES keys using `Rfc2898DeriveBytes.Pbkdf2` (SHA-256, 100,000 iterations, 32-byte key).
- **`KeyGenerator`** — generates random keys, IVs, and ready-to-use `EncryptionKey` records.
- **`EncryptionKey`** — immutable record that holds `Key` and `IV` byte arrays.
- **`EncryptionResult`** — immutable record that holds encrypted `Data`, `Salt`, and `IV`.

Encrypted payloads are self-describing: a short ASCII magic header (`BDFAES256`), a version byte, and length-prefixed salt, IV, and ciphertext.

### `BlueDragonFly.Storage.Core.Compression`

- **`ZipManager`** — compresses a folder to a `.zip` file, extracts a `.zip` file, and compresses a single file to a byte array (used by the fluent pipeline).

The folder compressor skips the output archive if it resides inside the source folder, preventing self-inclusion.

### `BlueDragonFly.Storage.Core.Fluent`

- **`Storage`** — entry point for the fluent API (`Storage.File(path)`).
- **`StorageFilePipeline`** — immutable chain that currently supports `Compress`, `Encrypt`, `Hash`, `Save`, `SaveAsync`, and `ToArray`.

## Data flow examples

### File hash

```text
file path ──▶ File.OpenRead ──▶ HashAlgorithm.ComputeHash ──▶ Convert.ToHexString (lowercase)
```

### AES-256 encryption

```text
plaintext bytes
       │
       ▼
RandomNumberGenerator.GetBytes ──▶ salt + iv
       │
       ▼
PBKDF2(password, salt) ──▶ 256-bit key
       │
       ▼
Aes.Create (CBC, PKCS7) ──▶ ciphertext
       │
       ▼
Pack(magic, version, salt, iv, ciphertext)
```

### Fluent pipeline

```text
Storage.File(path)
    │  reads source bytes into an immutable pipeline
    ▼
Compress() / Encrypt(password) / Hash()
    │  each step returns a new StorageFilePipeline
    ▼
Save(output) / SaveAsync(output)
```

## Async patterns

- Methods that are true I/O operations (`CopyAsync`, `ReadTextAsync`, `WriteTextAsync`, `CalculateAsync`, `EncryptFileAsync`, etc.) use the corresponding `FileStream`, `File`, or `HashAlgorithm` async APIs.
- Thin synchronous wrappers (`CreateAsync`, `DeleteAsync`, `MoveAsync`, `ExistsAsync`) check cancellation and return `Task.CompletedTask` or `Task.FromResult` when no async primitive exists in the BCL.
- CPU-bound operations that are not natively async (`CompressAsync`, `DirectoryManager.CopyAsync`) are executed on the thread pool with `Task.Run` while honoring the `CancellationToken`.

## Extensibility

The library is intentionally small and focused. Future additions can be introduced by:

1. Adding new static helper classes under an appropriate namespace.
2. Extending `StorageFilePipeline` with new immutable transformation steps.
3. Adding new values to `HashAlgorithmType` and updating the switch expressions in `FileHash` and `StorageFilePipeline`.

Because the core library has no external dependencies, new features should continue to prefer built-in .NET APIs.
