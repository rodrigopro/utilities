# Tasks

## 1. Carregador de configuração

- [ ] 1.1 Adicionar dependências `Microsoft.Extensions.Configuration.*` 10.x; verificar com `dotnet build`
- [ ] 1.2 Implementar `ConfigurationLoaderOptions` e `ConfigurationLoader.CreateBuilder/Load` com camadas e determinação de ambiente; verificar com testes de "Configuração em camadas" e "Determinação do ambiente"
- [ ] 1.3 Resolver caminhos relativos via `AppContext.BaseDirectory` e produzir erros descritivos; verificar com testes de "Resolução de caminhos relativos" e "Erros de carregamento descritivos"
- [ ] 1.4 Manter `Configuration.LoadFromJsonFile` como `[Obsolete]` delegando ao comportamento original; verificar com teste de compatibilidade

## 2. Registro em DI

- [ ] 2.1 Implementar `AddRodrigoPROUtilities` com `TryAddSingleton`, binding de `RsaCodecOptions` e `ValidateOnStart`; verificar com testes de "Registro dos serviços da biblioteca" e "Registro não destrutivo"
- [ ] 2.2 Implementar `IValidateOptions<RsaCodecOptions>`; verificar com teste de host (`HostApplicationBuilder`) para "Validação na inicialização"

## 3. Documentação

- [ ] 3.1 Documentar no README o uso com e sem host genérico e a tabela de precedência; verificar que os exemplos compilam no projeto de testes
