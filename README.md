# BlueDragonFly.Storage

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4.svg)](https://dotnet.microsoft.com/)

Librería .NET para gestión de archivos, hashing, cifrado, compresión, monitoreo de carpetas y pipelines fluidos de archivos. Diseñada para ser simple, inmutable y sin dependencias externas.

- [Core.md](docs/Core.md) — guía de uso detallada con todos los ejemplos
- [Architecture.md](docs/Architecture.md) — diseño técnico y referencia de namespaces
- [Changelog.md](docs/Changelog.md) — historial de versiones
- [LICENSE](LICENSE) — MIT License

## Características principales

- **Gestión de archivos y directorios**: crear, copiar, mover, reemplazar, eliminar, leer y escribir texto/bytes.
- **Hashing**: soporte para `MD5`, `SHA1`, `SHA256`, `SHA384` y `SHA512`, con comparación de archivos.
- **Cifrado AES-256**: cifrado de archivos y arrays de bytes usando PBKDF2 con 100,000 iteraciones.
- **Compresión ZIP**: comprimir carpetas completas o archivos individuales y extraer archivos `.zip`.
- **Watcher**: monitorizar cambios en archivos de una carpeta mediante eventos.
- **API fluida**: encadena operaciones como `Compress().Encrypt().Hash().Save()`.
- **Async**: casi todos los métodos exponen variantes asíncronas con `CancellationToken`.
- **Sin dependencias de terceros**: el proyecto `Core` solo usa APIs del .NET Base Class Library.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) o superior.

## Instalación

### Opción 1: Referencia local al proyecto

```xml
<ItemGroup>
  <ProjectReference Include="..\BlueDragonFly.Storage.Core\BlueDragonFly.Storage.Core.csproj" />
</ItemGroup>
```

### Opción 2: Paquete NuGet (próximamente)

> Aún no se ha publicado en NuGet. Cuando esté disponible, se podrá instalar con:

```bash
dotnet add package BlueDragonFly.Storage.Core
```

O agregarlo manualmente al archivo `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="BlueDragonFly.Storage.Core" Version="1.0.0" />
</ItemGroup>
```

## Ejemplo rápido de uso

```csharp
using BlueDragonFly.Storage.Core.FileSystem;
using BlueDragonFly.Storage.Core.Hashing;
using BlueDragonFly.Storage.Core.Encryption;
using BlueDragonFly.Storage.Core.Compression;

// Crear y copiar un archivo
FileManager.WriteText(@"C:\Temp\a.txt", "hello world");
FileManager.Copy(@"C:\Temp\a.txt", @"D:\Backup\a.txt");

// Calcular hash SHA-256
string hash = FileHash.SHA256(@"C:\Temp\a.txt");

// Cifrar un archivo
Aes256Encryption.EncryptFile(
    @"C:\Temp\a.txt",
    @"C:\Temp\a.txt.aes",
    "password");

// Comprimir una carpeta
ZipManager.Compress(@"C:\Temp\Folder", @"C:\Temp\Folder.zip");

// API fluida
BlueDragonFly.Storage.Core.Fluent.Storage
    .File(@"C:\Temp\a.txt")
    .Compress()
    .Encrypt("password")
    .Save(@"C:\Temp\a.txt.zip.aes");
```

## Estructura del repositorio

```text
BlueDragonFly.Storage.slnx
├── BlueDragonFly.Storage.Core/        # Librería principal (net10.0)
│   ├── Compression/
│   │   └── ZipManager.cs
│   ├── Encryption/
│   │   ├── Aes256Encryption.cs
│   │   ├── EncryptionKey.cs
│   │   ├── EncryptionResult.cs
│   │   ├── KeyGenerator.cs
│   │   └── SecurePassword.cs
│   ├── FileSystem/
│   │   ├── DirectoryManager.cs
│   │   ├── FileCopier.cs
│   │   ├── FileInfoEx.cs
│   │   ├── FileManager.cs
│   │   ├── FileMover.cs
│   │   └── FileWatcher.cs
│   ├── Fluent/
│   │   ├── Storage.cs
│   │   └── StorageFilePipeline.cs
│   └── Hashing/
│       ├── FileHash.cs
│       ├── HashAlgorithmType.cs
│       └── HashComparer.cs
├── BlueDragonFly.Storage.Demo/        # Aplicación de consola de demostración
├── BlueDragonFly.Storage.Tests/       # Tests unitarios con xUnit
├── docs/
│   ├── Architecture.md                # Documentación técnica
│   ├── Changelog.md                   # Historial de cambios
│   └── Core.md                        # Guía de uso detallada
└── LICENSE                            # Licencia MIT
```

## Compilar y ejecutar la demo

Desde la raíz del repositorio:

```bash
# Restaurar dependencias
dotnet restore

# Compilar toda la solución
dotnet build

# Ejecutar tests
dotnet test

# Ejecutar la aplicación de demostración
dotnet run --project BlueDragonFly.Storage.Demo
```

## Licencia

Este proyecto está licenciado bajo la [MIT License](LICENSE).

Copyright (c) 2026 Javier Rivera.
