# Rodrigo.PRO Utilities

[![CI](https://github.com/rodrigopro/utilities/actions/workflows/ci.yml/badge.svg)](https://github.com/rodrigopro/utilities/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Rodrigo.PRO.Utilities.svg)](https://www.nuget.org/packages/Rodrigo.PRO.Utilities)

Utilities for .NET applications in the Brazilian context: CPF/CNPJ validation,
string normalization, RSA encryption and configuration loading.

## Installation

```shell
dotnet add package Rodrigo.PRO.Utilities
```

Requires .NET 10 or later.

## Usage

### Brazilian documents

```csharp
using RodrigoPRO.Utilities.Extensions;

bool validCpf = "529.982.247-25".IsCpf();       // true (mask is optional)
bool validCnpj = "12.ABC.345/01DE-35".IsCnpj();  // true (numeric or alphanumeric)

string cpf = "529.982.247-25".NormalizeCpf();    // "52998224725"
string cnpj = "12.abc.345/01de-35".NormalizeCnpj(); // "12ABC34501DE35"
```

Only the separators `.`, `/`, `-` and space are ignored: any other character makes the document invalid.
Documents made of a single repeated character (such as `000.000.000-00`) are rejected.
`NormalizeCpf` and `NormalizeCnpj` throw `FormatException` for invalid documents.

#### Alphanumeric CNPJ

Since July 2026 the Receita Federal issues alphanumeric CNPJs (IN RFB nº 2.229/2024): the first 12 positions
may contain the letters `A` to `Z`, while the last two check digits remain numeric. `IsCnpj` accepts both
formats and letters in any case.

Alphanumeric CNPJs do not fit in numeric columns (`bigint`, `decimal`). Store the value returned by
`NormalizeCnpj` as a 14-character text (for example, `char(14)`) and migrate existing numeric columns,
left-padding them with zeros.

### Strings

```csharp
using RodrigoPRO.Utilities.Extensions;

bool isEmail = "contato@exemplo.com.br".IsEmail();                 // true
string email = " Fulano@Exemplo.COM ".NormalizeEmail();            // "fulano@exemplo.com"
string name = "RODRIGO DA SILVA".ToFullName(StringExtension.FullNameFormat.TitleCase); // "Rodrigo da Silva"
string slug = "Ação Rápida em São Paulo!".ToSlug();                // "acao-rapida-em-sao-paulo"
string digits = "(11) 98765-4321".DigitsOnly();                    // "11987654321"
string plain = "Coração".RemoveDiacritics();                       // "Coracao"
```

### Configuration

```csharp
using RodrigoPRO.Utilities;

var configuration = Configuration.LoadFromJsonFile("appsettings.json");
```

### RSA encryption

```csharp
using RodrigoPRO.Utilities.Security.Cryptography;

IAsymmetricCryptoCodec codec = new RSACodec(configuration);

string encrypted = codec.Encode("secret");
string decrypted = codec.Decode(encrypted);
```

The private key (Base64 of an encrypted PKCS#8 key) and its password are read from
`Cryptography:RSAPrivateKey` and `Cryptography:RSAPassword` when a debugger is attached,
and from the `RSA_PRIVATE_KEY` and `RSA_PASSWORD` environment variables otherwise.

## Migrating from 1.x to 2.0

| 1.x | 2.0 |
|---|---|
| Targets .NET 8 | Targets .NET 10 (.NET 8 reached end of support on 2026-11-10) |
| `using Utilities;` | `using RodrigoPRO.Utilities;` |
| `using Utilities.Extensions;` | `using RodrigoPRO.Utilities.Extensions;` |
| `using Utilities.Security.Cryptography;` | `using RodrigoPRO.Utilities.Security.Cryptography;` |
| `IsCPF()` / `IsCNPJ()` | `IsCpf()` / `IsCnpj()` (old names are obsolete) |

The package ID (`Rodrigo.PRO.Utilities`) is unchanged. See [CHANGELOG.md](CHANGELOG.md) for the full list of changes.

## Versioning

This project follows [Semantic Versioning](https://semver.org/). Versions are derived from
`v*` git tags; breaking changes always increment the major version and are listed in the changelog.

## Development

```shell
dotnet build
dotnet test
dotnet test -- --coverage --coverage-output-format cobertura
dotnet format --verify-no-changes
```

Planned changes are specified in [`openspec/changes`](openspec/changes).

### Releasing

Pushing a `v*` tag (for example `v2.0.0`) runs the full CI pipeline and, if it succeeds,
publishes the package to NuGet using [trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing).
One-time setup:

1. On nuget.org, add a trusted publishing policy for this repository and the `release.yml` workflow.
2. On GitHub, create the `nuget` environment and the `NUGET_USER` secret with the nuget.org user name.

## License

[MIT](LICENSE)
