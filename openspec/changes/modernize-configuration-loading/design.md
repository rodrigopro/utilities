# Design

## Context

Ver proposal.md — Why. Após `harden-rsa-codec`, o codec é configurado por `RsaCodecOptions`.

## Goals / Non-Goals

**Goals:**
- Mesmo comportamento de configuração que o host genérico do .NET, para aplicações que não usam o host (console, ferramentas, testes).

**Non-Goals:**
- Substituir o `Host.CreateApplicationBuilder`; aplicações com host continuam usando a configuração dele e apenas chamam `AddRodrigoPROUtilities`.

## Decisions

1. **Precedência igual à do host genérico** (`appsettings.json` < `appsettings.{Ambiente}.json` < variáveis de ambiente < linha de comando), para não surpreender quem já conhece o .NET. Ambiente lido de `DOTNET_ENVIRONMENT`, depois `ASPNETCORE_ENVIRONMENT`, padrão `Production`.
2. **API em duas camadas**: `ConfigurationLoader.CreateBuilder(ConfigurationLoaderOptions)` devolve o `IConfigurationBuilder` (permite adicionar provedores extras) e `ConfigurationLoader.Load(...)` devolve o `IConfigurationRoot` pronto.
3. **Arquivo base obrigatório por padrão, arquivo de ambiente opcional**, configurável em `ConfigurationLoaderOptions` (`BasePath`, `FileName`, `Optional`, `EnvironmentName`, `EnvironmentVariablesPrefix`, `Args`).
4. **Opções validadas na inicialização** (`ValidateOnStart`) com `IValidateOptions<RsaCodecOptions>`: a aplicação falha ao subir, e não na primeira requisição que cifra algo.
5. **Registro idempotente** com `TryAdd*`, permitindo que o consumidor substitua implementações antes ou depois da chamada.

## Risks / Trade-offs

- [Mudança da base de caminhos relativos (diretório de trabalho → pasta da aplicação)] → o método obsoleto mantém o comportamento antigo; o novo documenta a regra e aceita `BasePath` explícito.
- [Mais dependências transitivas] → todas são pacotes `Microsoft.Extensions.*` já presentes em qualquer aplicação ASP.NET Core/Worker.
