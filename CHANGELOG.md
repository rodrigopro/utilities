# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- **BREAKING**: the package now targets .NET 10. .NET 8 reached end of support on 2026-11-10.
- **BREAKING**: the root namespace changed from `Utilities` to `RodrigoPRO.Utilities`. The package ID is unchanged.
- `Microsoft.Extensions.Configuration.Json` updated to 10.0.16.

### Added

- XML documentation for all public APIs.
- Symbol package (`.snupkg`) and Source Link.
- README and license included in the package.

## [1.0.2-preview-20240306-02] - 2024-03-06

### Added

- CPF and CNPJ validation.
- E-mail and string extensions.
- RSA codec and configuration loader.
