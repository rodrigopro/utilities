# Tasks

## 1. Estrutura da solução

- [x] 1.1 Mover o projeto para `src/RodrigoPRO.Utilities/` e atualizar `Utilities.sln`; verificar com `dotnet build`
- [x] 1.2 Criar `Directory.Build.props` com `TargetFramework=net10.0`, Nullable, `AnalysisLevel`, `TreatWarningsAsErrors`, `GenerateDocumentationFile` e build determinístico; verificar com `dotnet build` sem avisos
- [x] 1.3 Adicionar `.editorconfig` e `global.json` fixando o SDK 10; verificar `dotnet format --verify-no-changes`
- [x] 1.4 Renomear o namespace raiz para `RodrigoPRO.Utilities` em todos os arquivos; verificar por busca que não resta `namespace Utilities`

## 2. Testes

- [x] 2.1 Criar `tests/RodrigoPRO.Utilities.Tests` (xUnit) referenciando o projeto e um teste de fumaça; verificar com `dotnet test`
- [x] 2.2 Configurar coleta de cobertura (Microsoft.Testing.Extensions.CodeCoverage) e gerar relatório; verificar arquivo de cobertura gerado localmente

## 3. Empacotamento

- [x] 3.1 Remover versão fixa e `GeneratePackageOnBuild`; adicionar MinVer; verificar que `dotnet pack` numa tag local `v2.0.0-alpha.1` gera essa versão
- [x] 3.2 Habilitar SourceLink (embutido no SDK), `.snupkg`, `PackageReadmeFile`, `PackageLicenseExpression`, `RepositoryUrl` e tags; verificar o `.nupkg` com `unzip -l` (README, XML docs)
- [x] 3.3 Adicionar `LICENSE`, reescrever o `README.md` (instalação, exemplos, guia de migração 1.x → 2.0) e criar `CHANGELOG.md`; verificar que os exemplos do README compilam no teste de fumaça

## 4. Integração contínua

- [x] 4.1 Criar `.github/workflows/ci.yml` (restore, build, test, pack) para push e pull request; verificar execução verde num PR
- [ ] 4.2 Criar `.github/workflows/release.yml` disparado por tags `v*`, dependente do sucesso de build e testes; verificar com uma tag de pré-release publicando em feed de teste
- [x] 4.3 Habilitar Dependabot para NuGet e GitHub Actions; verificar criação do `.github/dependabot.yml` e primeira varredura

## Workflow follow-up

- Arquivar a change após o primeiro PR com CI verde.

## Notas de implementação

- O SDK 10 exige a Microsoft.Testing.Platform para `dotnet test`; ela foi habilitada no `global.json` e a cobertura usa `Microsoft.Testing.Extensions.CodeCoverage` (o coverlet.collector depende do VSTest).
- `nuget.config` na raiz limita as origens ao nuget.org, para que o build não dependa de feeds configurados na máquina.
- SourceLink só é gerado quando o remoto `origin` usa um host reconhecido (`github.com`); na CI isso é garantido. Verificado num clone com remoto HTTPS.
- Grupo 4: CI verde no PR #1. A release (4.2) depende da configuração de trusted publishing no nuget.org e da primeira tag; o Dependabot (4.3) fez a primeira varredura após o merge (PR #2, que propunha a 11.x e motivou a regra que ignora atualizações major de `Microsoft.Extensions.*`).
