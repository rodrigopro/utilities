# Proposal

## Why

`Configuration.LoadFromJsonFile(path)` carrega um único JSON obrigatório e nada mais: não há camada por ambiente (`appsettings.Production.json`), nem variáveis de ambiente — o que levou o `RSACodec` a ler variáveis por conta própria. O caminho relativo é resolvido contra o diretório de trabalho do processo, que em serviços (systemd, Windows Service, containers) costuma ser diferente da pasta da aplicação. Além disso, não existe forma idiomática de registrar os serviços da biblioteca em injeção de dependência, e o nome da classe (`Configuration`) colide com usos comuns em projetos consumidores.

## What Changes

- Novo `ConfigurationLoader` que monta a configuração em camadas: arquivo base, arquivo do ambiente, variáveis de ambiente e argumentos de linha de comando, nessa ordem de precedência.
- Caminhos relativos resolvidos a partir da pasta da aplicação (`AppContext.BaseDirectory`).
- Erro claro, com o caminho absoluto resolvido, quando o arquivo obrigatório não existe ou o JSON é inválido.
- **BREAKING** classe `Configuration` renomeada para `ConfigurationLoader`; `LoadFromJsonFile` permanece como método `[Obsolete]` com o comportamento original.
- Extensão `AddRodrigoPROUtilities(IServiceCollection, IConfiguration)` que registra o codec RSA como singleton, com validação das opções na inicialização da aplicação.

Fora do escopo: integração com cofres de segredos específicos (Azure Key Vault, AWS Secrets Manager) — o consumidor adiciona o provedor ao `IConfigurationBuilder` retornado.

## Capabilities

### New Capabilities
- `configuration`: montagem da configuração da aplicação a partir de arquivos, ambiente e linha de comando.
- `service-registration`: registro dos serviços da biblioteca em contêiner de injeção de dependência.

### Modified Capabilities

## Impact

- `Configuration.cs` substituído; novo arquivo de extensões de DI.
- Novas dependências: `Microsoft.Extensions.Configuration.EnvironmentVariables`, `Microsoft.Extensions.Configuration.CommandLine`, `Microsoft.Extensions.Options.ConfigurationExtensions`, `Microsoft.Extensions.DependencyInjection.Abstractions` (todas da linha 10.x, alinhadas ao alvo `net10.0`).
- Depende de `harden-rsa-codec` (opções tipadas do codec).
