# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- **BREAKING**: the package now targets .NET 10. .NET 8 reached end of support on 2026-11-10.
- **BREAKING**: the root namespace changed from `Utilities` to `RodrigoPRO.Utilities`. The package ID is unchanged.
- `Microsoft.Extensions.Configuration.Json` updated to 10.0.16; new dependencies (all 10.0.16) on
  `Microsoft.Extensions.Configuration.EnvironmentVariables`, `Microsoft.Extensions.Configuration.CommandLine`,
  `Microsoft.Extensions.Options`, `Microsoft.Extensions.Options.ConfigurationExtensions`,
  `Microsoft.Extensions.DependencyInjection.Abstractions` and `Microsoft.Extensions.Logging.Abstractions`.
- **BREAKING**: `DigitsOnly`, `LettersOnly` and `LettersAndDigitsOnly` now remove the other characters instead of
  replacing them with spaces (`"(11) 9876-5432".DigitsOnly()` returns `"1198765432"` instead of `" 11  9876 5432"`).
- **BREAKING**: `LettersOnly` and `LettersAndDigitsOnly` now keep accented letters (`"São João".LettersOnly()` returns `"SãoJoão"`).
- **BREAKING**: `IsEmail` now accepts only plain addresses with a qualified domain: `"Name <a@b.com>"` and `"a@b"` are rejected.
- **BREAKING**: transformations throw `ArgumentNullException` for `null`; `IsEmail` returns `false`.
- `ToSlug` removes diacritics (`"Ação Rápida"` returns `"acao-rapida"` instead of `"a-o-r-pida"`).
- `ToFullName` with `TitleCase` capitalizes names written in uppercase and keeps the particles `da`, `de`, `do`, `das`,
  `dos` and `e` in lowercase.
- `RemoveDoubleSpacing` collapses any white space, including tabs and line breaks.
- **BREAKING**: CPF and CNPJ validation is strict: documents are accepted with or without mask, but any character
  other than the separators `.`, `/`, `-` and space makes them invalid (`"abc529982247xyz25"` is no longer a CPF).
- **BREAKING**: `RSACodec` encrypts with OAEP-SHA256 instead of PKCS#1 v1.5. Texts encrypted by 1.x can only be
  decrypted with `AllowLegacyPkcs1Decryption` enabled; see the migration guide in the README.
- **BREAKING**: `IAsymmetricCryptoCodec` now exposes `Encrypt`, `Decrypt` and `TryDecrypt`; `KeyGen` was removed from
  the interface.
- **BREAKING**: `RSACodec` reads the key from the `Cryptography` configuration section regardless of a debugger being
  attached. `RSA_PRIVATE_KEY` and `RSA_PASSWORD` are only a fallback.
- **BREAKING**: `RSACodec` validates the key on construction and throws `CryptographicException` when it is missing,
  unreadable or the password is wrong.
- **BREAKING**: `RSACodec` encrypts texts made only of white space instead of returning `""`, throws
  `ArgumentNullException` for `null` and `ArgumentException` when the text exceeds the key capacity.
- **BREAKING**: `RSACodec` is sealed and implements `IDisposable`.
- `RSACodec` decrypts the key once instead of on every operation (encryption is about 700 times faster,
  decryption about 10 times faster with a 4096-bit key) and is safe for concurrent use.
- CNPJs made of a single repeated character (such as `00000000000000`) are now rejected.

### Deprecated

- `FormatEmail`: use `NormalizeEmail`, which is also culture-independent.
- `FullNameFormat.CamelCase`: use `FullNameFormat.TitleCase`.
- `IsCPF` and `IsCNPJ`: use `IsCpf` and `IsCnpj`.
- `RSACodec.Encode`, `Decode` and `IsEncoded`: use `Encrypt`, `Decrypt` and `TryDecrypt`.
- `RSACodec.KeyGen`: use `RsaKeyGenerator.Generate`.
- `Configuration` and `Configuration.LoadFromJsonFile`: use `ConfigurationLoader`.

### Added

- `ConfigurationLoader` and `ConfigurationLoaderOptions`: layered configuration (base JSON, environment JSON,
  environment variables and command line) for applications without the generic host.
- `AddRodrigoPROUtilities`, which registers each service whose configuration is present, and `AddRsaCodec`,
  `AddSymmetricEncryption` and `AddPasswordHasher` to register services individually; options are validated on
  startup.
- `HybridEncryptor` (`IHybridEncryptor`): RSA-OAEP-SHA256 + AES-256-GCM encryption of content of any size, with the
  RSA codec keys.
- `SymmetricEncryptor` (`ISymmetricEncryptor`): AES-256-GCM authenticated encryption with associated data and key
  rotation (section `Cryptography:Symmetric`).
- `PasswordHasher` (`IPasswordHasher`): PBKDF2-HMAC-SHA256 password hashing (600,000 iterations by default, minimum
  210,000), constant-time verification and `NeedsRehash` (section `Cryptography:PasswordHashing`).
- `SecureTokenGenerator`: URL-safe tokens and uniformly distributed numeric verification codes.
- `RsaCodecOptionsValidator`, `SymmetricEncryptionOptionsValidator` and `PasswordHashingOptionsValidator`.
- `RsaKeyGenerator.Generate`, which returns an `ENCRYPTED PRIVATE KEY` PEM (PBKDF2-SHA256 with 600,000 iterations,
  AES-256-CBC) and the matching `PUBLIC KEY` PEM. The key generated by 1.x `KeyGen` could not be loaded by the codec.
- `RsaCodecOptions`, with PEM and Base64 keys, public-key-only (encrypt-only) mode and legacy decryption option.
- `FormatCpf`, `FormatCnpj`, `IsCep`/`NormalizeCep`/`FormatCep`, `IsPis`/`NormalizePis`/`FormatPis` (PIS, PASEP,
  NIS and NIT), `IsBrazilianPhone`/`NormalizeBrazilianPhone`/`FormatBrazilianPhone` and `GetPixKeyType`.
- `Cpf` and `Cnpj` value types (`ISpanParsable<T>`, `ISpanFormattable`, JSON converters).
- `[Cpf]`, `[Cnpj]`, `[Cep]` and `[BrazilianPhone]` validation attributes.
- `BrazilianDocumentGenerator`, which generates valid CPF, CNPJ (numeric or alphanumeric) and PIS for tests.
- LGPD masking: `MaskCpf`, `MaskCnpj`, `MaskEmail`, `MaskBrazilianPhone` and `Mask`.
- Alphanumeric CNPJ support (IN RFB nº 2.229/2024), case-insensitive.
- `IsCpf`, `IsCnpj`, `NormalizeCpf` and `NormalizeCnpj`.
- `RemoveDiacritics` and `NormalizeEmail` string extensions.
- XML documentation for all public APIs.
- Symbol package (`.snupkg`) and Source Link.
- README and license included in the package.

## [1.0.2-preview-20240306-02] - 2024-03-06

### Added

- CPF and CNPJ validation.
- E-mail and string extensions.
- RSA codec and configuration loader.
