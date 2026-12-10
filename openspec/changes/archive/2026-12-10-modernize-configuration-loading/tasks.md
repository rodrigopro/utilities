# Tasks

## 1. Carregador de configuração

- [x] 1.1 Adicionar dependências `Microsoft.Extensions.Configuration.*` 10.x; verificar com `dotnet build`
- [x] 1.2 Implementar `ConfigurationLoaderOptions` e `ConfigurationLoader.CreateBuilder/Load` com camadas e determinação de ambiente; verificar com testes de "Configuração em camadas" e "Determinação do ambiente"
- [x] 1.3 Resolver caminhos relativos via `AppContext.BaseDirectory` e produzir erros descritivos; verificar com testes de "Resolução de caminhos relativos" e "Erros de carregamento descritivos"
- [x] 1.4 Manter `Configuration.LoadFromJsonFile` como `[Obsolete]` delegando ao comportamento original; verificar com teste de compatibilidade

## 2. Registro em DI

- [x] 2.1 Implementar `AddRodrigoPROUtilities` com `TryAddSingleton`, binding de `RsaCodecOptions` e `ValidateOnStart`; verificar com testes de "Registro dos serviços da biblioteca" e "Registro não destrutivo"
- [x] 2.2 Implementar `IValidateOptions<RsaCodecOptions>`; verificar com teste de host (`HostApplicationBuilder`) para "Validação na inicialização"

## 3. Documentação

- [x] 3.1 Documentar no README o uso com e sem host genérico e a tabela de precedência; verificar que os exemplos compilam no projeto de testes

## Notas de implementação

- **Premissa corrigida:** a proposta afirmava que `LoadFromJsonFile` resolvia caminhos relativos pelo diretório de trabalho. Na verdade o `ConfigurationBuilder` já usa `AppContext.BaseDirectory` como base quando nenhuma é definida (verificado executando a partir de outro diretório). O método obsoleto foi mantido sem alteração de comportamento e a documentação XML, que repetia a premissa errada, foi corrigida. O `ConfigurationLoader` mantém a mesma regra, agora explícita e configurável por `BasePath`.
- O arquivo base obrigatório é verificado em `CreateBuilder`, lançando `FileNotFoundException` com o caminho absoluto e `FileName` preenchido.
- Em JSON inválido, `Load` reúne as mensagens da cadeia de exceções do provedor (arquivo na externa, linha e posição na mais interna) em uma única `InvalidDataException`.
- O validador (`RsaCodecOptionsValidator`) carrega a chave para detectar senha errada ou chave ilegível no startup; com chave cifrada, a derivação PBKDF2 ocorre uma vez na validação e outra na criação do codec, custo único por processo.
- `AddRodrigoPROUtilities` usa um marcador interno para tornar chamadas repetidas inócuas (evita registros duplicados de `IConfigureOptions`), além de `TryAdd*` para preservar implementações do consumidor.
- O fallback das variáveis `RSA_PRIVATE_KEY`/`RSA_PASSWORD` também é aplicado no registro em DI, via `PostConfigure`.
- O teste de diretório de trabalho altera estado global do processo e roda em uma coleção sem paralelização.
- Ponto em aberto para `add-data-protection-utilities`: hoje a chave RSA é obrigatória para quem chama `AddRodrigoPROUtilities`; quando houver outros serviços, avaliar registro por serviço (por exemplo, `AddRsaCodec`) para não exigir chave de quem não usa RSA.
