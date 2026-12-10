# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- **BREAKING**: the package now targets .NET 10. .NET 8 reached end of support on 2026-11-10.
- **BREAKING**: the root namespace changed from `Utilities` to `RodrigoPRO.Utilities`. The package ID is unchanged.
- `Microsoft.Extensions.Configuration.Json` updated to 10.0.16.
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
- CNPJs made of a single repeated character (such as `00000000000000`) are now rejected.

### Deprecated

- `FormatEmail`: use `NormalizeEmail`, which is also culture-independent.
- `FullNameFormat.CamelCase`: use `FullNameFormat.TitleCase`.
- `IsCPF` and `IsCNPJ`: use `IsCpf` and `IsCnpj`.

### Added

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
