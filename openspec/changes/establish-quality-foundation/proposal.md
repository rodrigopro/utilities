# Proposal

## Why

A biblioteca é publicada no NuGet sem nenhum teste automatizado, sem CI e mirando o .NET 8, cujo suporte terminou em 10/11/2026. Bugs graves (validação de CPF/CNPJ formatados, chave gerada pelo `KeyGen` que o próprio codec não consegue carregar) chegaram ao pacote justamente por falta dessa rede de segurança. Esta change cria a fundação sobre a qual todas as demais correções e funcionalidades serão entregues.

## What Changes

- Criação do projeto de testes unitários e de um pipeline de CI que compila, testa e empacota a cada push/PR.
- **BREAKING**: alvo passa de `net8.0` para `net10.0` (LTS vigente).
- **BREAKING**: namespace raiz passa de `Utilities` (genérico, sujeito a colisão com o projeto consumidor) para `RodrigoPRO.Utilities`. O `PackageId` permanece `Rodrigo.PRO.Utilities` para preservar o histórico no NuGet.
- Centralização das propriedades de build em `Directory.Build.props` (analyzers, `TreatWarningsAsErrors`, build determinístico).
- Empacotamento completo: README e licença dentro do pacote, documentação XML, pacote de símbolos (`.snupkg`) e SourceLink.
- Versão derivada de tags git (SemVer), em vez de versão fixa no `.csproj`; `GeneratePackageOnBuild` desligado — o pacote é gerado apenas pelo pipeline.
- README do repositório com instalação, exemplos de uso e política de versionamento; `CHANGELOG.md`.
- Lançamento resultante: `2.0.0` (acumula as mudanças incompatíveis das changes seguintes).

Fora do escopo: qualquer mudança de comportamento das APIs existentes (tratadas nas changes `fix-*` e `harden-rsa-codec`).

## Capabilities

### New Capabilities
- `package-distribution`: contrato de distribuição do pacote — frameworks suportados, metadados, artefatos publicados (documentação, símbolos, fontes) e política de versionamento.

### Modified Capabilities

## Impact

- `Utilities/Utilities.csproj`, `Utilities.sln`, novos `Directory.Build.props`, `tests/`, `.github/workflows/`, `README.md`, `CHANGELOG.md`, `LICENSE`.
- Consumidores precisam de SDK/runtime .NET 10 e de ajustar `using Utilities...` para `using RodrigoPRO.Utilities...`.
- Nova dependência de build: pacote de versionamento por tag (ex.: MinVer) e `Microsoft.SourceLink.GitHub` (somente build, `PrivateAssets=all`).
