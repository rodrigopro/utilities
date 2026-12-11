# Rodrigo.PRO Utilities

[![CI](https://github.com/rodrigopro/utilities/actions/workflows/ci.yml/badge.svg)](https://github.com/rodrigopro/utilities/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Rodrigo.PRO.Utilities.svg)](https://www.nuget.org/packages/Rodrigo.PRO.Utilities)

Utilities for .NET applications in the Brazilian context: validation and formatting of CPF, CNPJ
(including the alphanumeric CNPJ), CEP, PIS/NIS, phone numbers and Pix keys, LGPD data masking,
string normalization, RSA, hybrid and AES-GCM encryption, password hashing, secure tokens and configuration
loading.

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

#### Formatting, CEP, PIS/NIS, phone and Pix

```csharp
using RodrigoPRO.Utilities.Brazil;
using RodrigoPRO.Utilities.Extensions;

"52998224725".FormatCpf();                    // "529.982.247-25"
"12abc34501de35".FormatCnpj();                // "12.ABC.345/01DE-35"
"01310100".FormatCep();                       // "01310-100"
"12056347638".FormatPis();                    // "120.56347.63-8"

"01310-100".IsCep();                          // true
"120.56347.63-8".IsPis();                     // true (PIS, PASEP, NIS and NIT)
"+55 (11) 98765-4321".IsBrazilianPhone();     // true
"11987654321".FormatBrazilianPhone();         // "(11) 98765-4321"

"+5511987654321".GetPixKeyType();             // PixKeyType.Phone
"123e4567-e89b-12d3-a456-426614174000".GetPixKeyType(); // PixKeyType.Random
```

- Formatting methods throw `FormatException` for invalid values; `Normalize*` methods return the value without mask.
- CEP accepts `00000000` or `00000-000`; only the format is checked.
- Phones need an area code (DDD) in use, according to Anatel, and a mobile number (9 digits starting with 9) or a
  landline number (8 digits starting with 2 to 5). `+55` or `55` is optional.
- Pix phone keys must start with `+55`, so that they are not confused with a CPF. Random keys are UUIDs.

#### `Cpf` and `Cnpj` types

```csharp
Cpf cpf = Cpf.Parse("529.982.247-25");
bool same = cpf == Cpf.Parse("52998224725");  // true
string masked = cpf.ToString();               // "529.982.247-25"
string digits = cpf.ToString("N");            // "52998224725"

if (Cnpj.TryParse(input, out Cnpj cnpj)) { /* valid */ }
```

The types only hold valid documents, are equal regardless of the mask, implement `ISpanParsable<T>` and
`ISpanFormattable`, and are serialized to JSON without mask (reading accepts both forms).

#### Validation attributes

```csharp
public class Customer
{
    [Required, Cpf]
    public string? Cpf { get; set; }

    [Cnpj] public string? Cnpj { get; set; }
    [Cep] public string? Cep { get; set; }
    [BrazilianPhone] public string? Phone { get; set; }
}
```

`null` and empty values are valid; use `[Required]` when the value is mandatory. Messages can be customized or
localized with `ErrorMessage` or `ErrorMessageResourceType`/`ErrorMessageResourceName`.

#### Test data

```csharp
var generator = new BrazilianDocumentGenerator(seed: 42);   // same seed, same sequence
string cpf = generator.GenerateCpf(formatted: true);
string cnpj = generator.GenerateCnpj(alphanumeric: true);
string pis = generator.GeneratePis();
```

Generated documents are mathematically valid and may belong to real people or companies: use them only in tests
and sample data.

### Sensitive data masking (LGPD)

```csharp
using RodrigoPRO.Utilities.Extensions;

"52998224725".MaskCpf();               // "***.982.247-**"
"11.222.333/0001-81".MaskCnpj();       // "11.222.333/****-**"
"fulano@exemplo.com".MaskEmail();      // "f*****@exemplo.com"
"11987654321".MaskBrazilianPhone();    // "(11) *****-4321"
"ABCDEFGHIJ".Mask(2, 2);               // "AB******IJ"
```

Invalid input is never exposed: when the value is not a valid document, e-mail or phone, the whole text is masked
(`"123".MaskCpf()` returns `"***"`).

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

For applications without the .NET generic host (console apps, tools, tests), `ConfigurationLoader` builds the
configuration with the same sources and precedence as the host:

```csharp
using RodrigoPRO.Utilities;

IConfigurationRoot configuration = ConfigurationLoader.Load(args);
```

| Precedence | Source |
|---|---|
| 1 (lowest) | `appsettings.json` (required unless `Optional = true`) |
| 2 | `appsettings.{Environment}.json` (optional) |
| 3 | Environment variables (`Cryptography__RSAPassword`), optionally filtered by `EnvironmentVariablesPrefix` |
| 4 (highest) | Command line arguments (`--Cryptography:RSAPassword=value`) |

The environment comes from `DOTNET_ENVIRONMENT`, then `ASPNETCORE_ENVIRONMENT`, and defaults to `Production`.
Relative file names are resolved against the application folder (`AppContext.BaseDirectory`), not the working
directory. A missing required file throws `FileNotFoundException` with the absolute path, and invalid JSON throws
`InvalidDataException` with the file and the error position.

Use `ConfigurationLoaderOptions` (`BasePath`, `FileName`, `Optional`, `EnvironmentName`,
`EnvironmentVariablesPrefix`, `Args`) to change the defaults, and `ConfigurationLoader.CreateBuilder` to add more
providers (for example, a secret store) before building.

Applications that use the generic host keep using its configuration.

### Dependency injection

```csharp
using RodrigoPRO.Utilities.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

// Registers every service whose configuration is present...
builder.Services.AddRodrigoPROUtilities(builder.Configuration);

// ...or only the services you need, which then require their configuration.
builder.Services.AddRsaCodec(builder.Configuration);            // IAsymmetricCryptoCodec and IHybridEncryptor
builder.Services.AddSymmetricEncryption(builder.Configuration); // ISymmetricEncryptor
builder.Services.AddPasswordHasher(builder.Configuration);      // IPasswordHasher
```

| Service | Registered by `AddRodrigoPROUtilities` when |
|---|---|
| `IAsymmetricCryptoCodec`, `IHybridEncryptor` | `Cryptography:RSAPrivateKey` or `Cryptography:RSAPublicKey` is set (or the legacy `RSA_PRIVATE_KEY` variable) |
| `ISymmetricEncryptor` | the `Cryptography:Symmetric` section exists |
| `IPasswordHasher` | the `Cryptography:PasswordHashing` section exists |

All services are singletons. Their settings are validated when the host starts, so a missing key, a wrong password
or a weak setting stops the application with an `OptionsValidationException` that names the configuration key.
Services you register yourself are kept, and calling the methods more than once has no further effect.

### RSA encryption

`RSACodec` encrypts short texts (tokens, identifiers, secrets) with RSA and OAEP-SHA256 padding.

```csharp
using RodrigoPRO.Utilities.Security.Cryptography;

// Once: generate a key pair and store it in your secret store.
RsaKeyPair keys = RsaKeyGenerator.Generate("key password"); // 4096 bits by default

// Reads the "Cryptography" section of the configuration.
using var codec = new RSACodec(configuration);

string encrypted = codec.Encrypt("secret");
string decrypted = codec.Decrypt(encrypted);
bool ok = codec.TryDecrypt("not encrypted", out string? plainText); // false
```

Configuration (`appsettings.json`, environment variables such as `Cryptography__RSAPrivateKey`, or any other
`IConfiguration` provider):

| Key | Description |
|---|---|
| `Cryptography:RSAPrivateKey` | Private key as PEM (encrypted or not) or Base64 of a PKCS#8 key (the 1.x format). |
| `Cryptography:RSAPassword` | Password of an encrypted private key. |
| `Cryptography:RSAPublicKey` | Public key, to encrypt without being able to decrypt. Optional when the private key is set. |
| `Cryptography:AllowLegacyPkcs1Decryption` | `true` only while migrating data encrypted by 1.x. Default `false`. |

The codec can also be created from `RsaCodecOptions` or `IOptions<RsaCodecOptions>`. The legacy
`RSA_PRIVATE_KEY` and `RSA_PASSWORD` environment variables are still read when the configuration does not
define the key.

Behavior:

- The key is loaded once, on construction. A missing key, an unreadable key or a wrong password throws
  `CryptographicException` immediately, without exposing the key or the password.
- An instance is safe for concurrent use: register it as a singleton.
- A 4096-bit key encrypts at most 446 UTF-8 bytes (`MaxPlainTextBytes`); larger texts throw `ArgumentException`.
- Any non-empty text is encrypted, including white space; `""` is returned as `""` and `null` throws.

### Data protection

Choose the primitive by what you need to protect:

| Need | Use |
|---|---|
| Short secrets for the holder of a private key (tokens, identifiers, up to 446 bytes with RSA-4096) | `IAsymmetricCryptoCodec` (`RSACodec`) |
| Content of any size for the holder of a private key | `IHybridEncryptor` (`HybridEncryptor`) |
| Application data encrypted with the application's own key (for example, database columns) | `ISymmetricEncryptor` (`SymmetricEncryptor`) |
| Passwords | `IPasswordHasher` (`PasswordHasher`): never encrypt passwords |
| Access tokens, confirmation links, one-time codes | `SecureTokenGenerator` |

Defaults are fixed and secure: callers never choose algorithms, modes, nonces or iterations.

#### Hybrid encryption

```csharp
using RodrigoPRO.Utilities.Security.Cryptography;

using var hybrid = new HybridEncryptor(new RsaCodecOptions { PublicKey = publicKeyPem }); // encrypt only
string envelope = hybrid.Encrypt(largeJson);
```

Each message gets a new AES-256-GCM key, wrapped with RSA-OAEP-SHA256. It uses the same keys and configuration as
`RSACodec` (section `Cryptography`). Tampered content, content for another key or an unknown format version throws
`CryptographicException`.

#### Symmetric encryption and key rotation

```json
{
  "Cryptography": {
    "Symmetric": {
      "CurrentKeyId": "2026-12",
      "Keys": {
        "2026-06": "<Base64 of 32 bytes>",
        "2026-12": "<Base64 of 32 bytes>"
      }
    }
  }
}
```

```csharp
string key = SymmetricEncryptor.GenerateKey();   // new Base64 256-bit key

string stored = encryptor.Encrypt(cpf, associatedData: $"customer:{id}");
string cpf = encryptor.Decrypt(stored, associatedData: $"customer:{id}");
```

Values are always encrypted with `CurrentKeyId` and record the key identifier, so values encrypted with an older key
are still decrypted while that key stays in `Keys`. To rotate: add a new key, make it current, re-encrypt existing
data if needed, then remove the old key. Each message uses a random 96-bit nonce, so rotate well before 2^32
messages per key. Associated data (such as the record identifier) is not stored but must match on decryption,
which prevents copying an encrypted value to another record. Keep keys in a secret store.

#### Password hashing

```csharp
var hasher = new PasswordHasher();                     // 600,000 iterations by default

string hash = hasher.HashPassword(password);           // "$pbkdf2-sha256$v=1$i=600000$<salt>$<hash>"

if (hasher.VerifyPassword(attempt, hash) && hasher.NeedsRehash(hash))
{
    hash = hasher.HashPassword(attempt);               // store the stronger hash
}
```

PBKDF2-HMAC-SHA256 with a 16-byte random salt and a 32-byte hash, compared in constant time. Configure
`Cryptography:PasswordHashing:Iterations` (minimum 210,000). Malformed hashes are rejected without exceptions.
Argon2id would be preferable, but it is not available in .NET without external dependencies; the self-describing
format allows adding it later and migrating with `NeedsRehash` on login.

#### Secure tokens

```csharp
using RodrigoPRO.Utilities.Security;

string token = SecureTokenGenerator.GenerateToken();          // 32 random bytes, 43 Base64Url characters
string code = SecureTokenGenerator.GenerateNumericCode(6);    // "042917"
```

Numeric codes are uniformly distributed and keep leading zeros. They are short: limit attempts and validity.

#### Envelope formats

All encrypted values are binary envelopes (Base64 in the string APIs) that start with a format version, so
algorithms can change in future versions without losing existing data.

| Primitive | Envelope (version 1) |
|---|---|
| Hybrid | `version (1) \| wrapped key length (2, big-endian) \| wrapped key (RSA-OAEP-SHA256) \| nonce (12) \| tag (16) \| cipher text (AES-256-GCM)` |
| Symmetric | `version (1) \| key id length (1) \| key id (UTF-8) \| nonce (12) \| tag (16) \| cipher text (AES-256-GCM)` |

In both formats, the bytes before the nonce are authenticated as AES-GCM associated data (in the symmetric format,
followed by the caller's associated data).

## Migrating from 1.x to 2.0

| 1.x | 2.0 |
|---|---|
| Targets .NET 8 | Targets .NET 10 (.NET 8 reached end of support on 2026-11-10) |
| `using Utilities;` | `using RodrigoPRO.Utilities;` |
| `using Utilities.Extensions;` | `using RodrigoPRO.Utilities.Extensions;` |
| `using Utilities.Security.Cryptography;` | `using RodrigoPRO.Utilities.Security.Cryptography;` |
| `IsCPF()` / `IsCNPJ()` | `IsCpf()` / `IsCnpj()` (old names are obsolete) |
| `Configuration.LoadFromJsonFile(path)` | `ConfigurationLoader.Load(...)` (old method is obsolete and unchanged) |
| `codec.Encode()` / `Decode()` / `IsEncoded()` | `Encrypt()` / `Decrypt()` / `TryDecrypt()` (old names are obsolete) |
| `codec.KeyGen(password)` | `RsaKeyGenerator.Generate(password)`, which also returns the public key |
| Key read from configuration only with a debugger attached | Key always read from configuration, environment variables as fallback |

### Re-encrypting RSA data

Version 1.x encrypted with PKCS#1 v1.5 padding, which is vulnerable to padding oracle attacks. Version 2.0
encrypts only with OAEP-SHA256 and, by default, rejects texts encrypted by 1.x. To migrate existing data:

1. Enable `Cryptography:AllowLegacyPkcs1Decryption` (the codec logs a warning while it is enabled).
2. Re-encrypt the stored values:

   ```csharp
   string reEncrypted = codec.Encrypt(codec.Decrypt(storedValue));
   ```

3. Disable the option. Rolling back to 1.x is only possible while no value has been re-encrypted.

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
dotnet run -c Release --project benchmarks/RodrigoPRO.Utilities.Benchmarks -- --filter '*'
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
