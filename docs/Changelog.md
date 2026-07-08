# Changelog

All notable changes to `BlueDragonFly.Storage` are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-07-08

### Added

- Initial release of `BlueDragonFly.Storage`.
- `BlueDragonFly.Storage.Core` library targeting .NET 10.
- File system management API:
  - `FileManager` for create, delete, copy, move, replace, read/write text and bytes, existence checks, and file metadata.
  - `DirectoryManager` for create, delete, list, and recursive copy of directories.
  - `FileCopier` and `FileMover` helpers with optional overwrite.
  - `FileWatcher` wrapper over `FileSystemWatcher` with explicit start/stop.
  - `FileInfoEx` immutable record for file metadata including SHA-256 hash.
- Hashing API:
  - `FileHash` with support for `MD5`, `SHA1`, `SHA256`, `SHA384`, and `SHA512`.
  - `HashComparer` for comparing two files by hash.
  - `HashAlgorithmType` enum.
- Encryption API:
  - `Aes256Encryption` for AES-256-CBC file and byte-array encryption/decryption.
  - `SecurePassword` for salt generation and PBKDF2 key derivation (100,000 iterations, SHA-256).
  - `KeyGenerator` for random keys, IVs, and AES-256 key pairs.
  - `EncryptionKey` and `EncryptionResult` immutable records.
- Compression API:
  - `ZipManager` for folder compression, archive extraction, and in-memory single-file compression.
- Fluent API:
  - `Storage` entry point and `StorageFilePipeline` for chaining `Compress`, `Encrypt`, `Hash`, and `Save` operations.
- Async variants for most public APIs with `CancellationToken` support.
- `BlueDragonFly.Storage.Demo` console application demonstrating usage.
- `BlueDragonFly.Storage.Tests` unit test project.

## [Unreleased]

### Planned

- Additional compression formats.
- Streaming encryption to support large files without loading them entirely in memory.
- Configuration options for PBKDF2 iteration count and key size.
