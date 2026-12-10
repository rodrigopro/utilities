# Design

## Context

Hoje existe um único projeto (`Utilities/Utilities.csproj`) com `GeneratePackageOnBuild=true` e versão fixa `1.0.2-preview-20240306-02`. Não há testes, CI, licença nem README útil. Ver proposal.md — Why.

## Goals / Non-Goals

**Goals:**
- Toda change seguinte poder ser entregue com testes rodando em CI.
- Pacote publicado ser depurável (SourceLink + símbolos) e autoexplicativo (README/XML docs).

**Non-Goals:**
- Publicação automática no NuGet a cada merge (apenas em tags; ver Decisões).
- Benchmarks de desempenho (podem vir em change futura).

## Decisions

1. **Estrutura `src/` + `tests/`.** Mover o projeto para `src/RodrigoPRO.Utilities/` e criar `tests/RodrigoPRO.Utilities.Tests/`. Alternativa: manter `Utilities/` na raiz — descartada porque mistura convenções quando houver mais de um projeto.
2. **xUnit + FluentAssertions-free.** Usar xUnit com asserts nativos para evitar dependência de licença comercial (FluentAssertions 8+ é paga). Alternativa: NUnit/MSTest — equivalentes; xUnit é o padrão de fato no ecossistema.
3. **Somente `net10.0`.** .NET 8 e .NET 9 saíram de suporte em novembro/2026. Multi-target com `net8.0` foi considerado, mas manter um alvo sem patches de segurança numa biblioteca de criptografia não se justifica.
4. **Versionamento por tag (MinVer).** Tag `v2.0.0` gera a versão; commits sem tag geram pré-release automática. Alternativa: GitVersion — mais poderoso, porém mais configuração do que o projeto precisa.
5. **CI em GitHub Actions** com dois workflows: `ci.yml` (build, test, pack, cobertura) em push/PR e `release.yml` (pack + push para NuGet) em tags `v*`, usando *trusted publishing*/segredo de API key no repositório.
6. **Qualidade estática.** `AnalysisLevel=latest-recommended`, `TreatWarningsAsErrors=true`, `GenerateDocumentationFile=true` e `.editorconfig` versionado.
7. **Renomeação de namespace na mesma major.** Como `2.0.0` já é incompatível (alvo .NET 10, mudanças no codec RSA), a troca de namespace é feita agora para não exigir uma `3.0.0` depois.

## Risks / Trade-offs

- [Consumidores em .NET 8 ficam presos à 1.x] → manter a 1.x listada no NuGet e documentar no CHANGELOG; correções críticas de segurança podem ser retroportadas sob demanda.
- [Renomear namespace quebra todo `using`] → guia de migração no README e no CHANGELOG com a troca exata a ser feita.
- [`TreatWarningsAsErrors` pode bloquear builds com analyzers novos do SDK] → fixar `AnalysisLevel` por versão quando necessário.

## Migration Plan

1. Mesclar esta change; a CI passa a rodar em todos os PRs.
2. As changes seguintes são mescladas com testes.
3. Tag `v2.0.0` publica o pacote. Rollback: despublicar (unlist) a versão no NuGet; a 1.x continua disponível.
