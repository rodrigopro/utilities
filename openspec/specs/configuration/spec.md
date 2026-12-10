# configuration Specification

## Purpose
Monta a configuração de aplicações sem host genérico a partir de arquivos JSON, variáveis de ambiente e argumentos de linha de comando, com precedência previsível.

## Requirements

### Requirement: Configuração em camadas
O carregador SHALL combinar, em ordem crescente de precedência, o arquivo JSON base, o arquivo JSON do ambiente corrente, as variáveis de ambiente e os argumentos de linha de comando.

#### Scenario: Variável de ambiente sobrescreve arquivo
- **WHEN** `appsettings.json` define `Cryptography:RSAPassword` como `"a"` e a variável `Cryptography__RSAPassword` vale `"b"`
- **THEN** o valor carregado é `"b"`

#### Scenario: Arquivo do ambiente sobrescreve base
- **WHEN** `DOTNET_ENVIRONMENT` é `Staging` e `appsettings.Staging.json` redefine uma chave do arquivo base
- **THEN** o valor carregado é o do arquivo `appsettings.Staging.json`

#### Scenario: Linha de comando tem precedência máxima
- **WHEN** a mesma chave é definida em arquivo, ambiente e no argumento `--Chave=valor`
- **THEN** o valor carregado é `"valor"`

### Requirement: Determinação do ambiente
O ambiente corrente SHALL ser obtido de `DOTNET_ENVIRONMENT`, depois de `ASPNETCORE_ENVIRONMENT`, e MUST ser `Production` quando nenhuma das duas estiver definida, salvo se informado explicitamente nas opções.

#### Scenario: Nenhuma variável definida
- **WHEN** nenhuma variável de ambiente de ambiente está definida
- **THEN** o arquivo de ambiente procurado é `appsettings.Production.json`

### Requirement: Resolução de caminhos relativos
Caminhos de arquivo relativos SHALL ser resolvidos a partir da pasta da aplicação, independentemente do diretório de trabalho do processo, salvo quando um caminho base for informado.

#### Scenario: Diretório de trabalho diferente
- **WHEN** o processo é iniciado com diretório de trabalho `/` e o arquivo está na pasta da aplicação
- **THEN** o arquivo é encontrado e carregado

### Requirement: Erros de carregamento descritivos
O carregador MUST lançar exceção contendo o caminho absoluto resolvido quando o arquivo obrigatório não existir, e contendo o arquivo e a posição do erro quando o JSON for inválido.

#### Scenario: Arquivo obrigatório ausente
- **WHEN** o arquivo base obrigatório não existe
- **THEN** uma `FileNotFoundException` é lançada com o caminho absoluto procurado

#### Scenario: Arquivo de ambiente ausente
- **WHEN** o arquivo do ambiente corrente não existe
- **THEN** a configuração é carregada sem erro a partir das demais fontes
