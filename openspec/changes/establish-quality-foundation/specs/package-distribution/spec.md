# Spec Delta

## Purpose

Define o contrato de distribuição do pacote NuGet: frameworks suportados, artefatos publicados junto com o pacote e a política de versionamento que os consumidores podem esperar.

## ADDED Requirements

### Requirement: Framework de destino suportado
O pacote MUST ter como alvo uma versão do .NET com suporte oficial vigente na data de cada release, e MUST NOT declarar alvos cujo suporte já tenha encerrado.

#### Scenario: Instalação em projeto .NET 10
- **WHEN** um projeto `net10.0` instala o pacote
- **THEN** a restauração e a compilação concluem sem avisos de incompatibilidade

### Requirement: Namespace raiz alinhado ao pacote
Todos os tipos públicos SHALL residir sob o namespace raiz `RodrigoPRO.Utilities`, evitando colisão com namespaces genéricos do projeto consumidor.

#### Scenario: Tipo público acessado pelo namespace raiz
- **WHEN** o consumidor declara `using RodrigoPRO.Utilities.Extensions;`
- **THEN** as extensões de string e de documentos ficam disponíveis

#### Scenario: Ausência do namespace legado
- **WHEN** o assembly publicado é inspecionado
- **THEN** nenhum tipo público existe sob o namespace `Utilities`

### Requirement: Artefatos de documentação e depuração
Cada release SHALL publicar a documentação XML de todas as APIs públicas, o README e a licença dentro do pacote, além de um pacote de símbolos com SourceLink apontando para o commit de origem.

#### Scenario: IntelliSense disponível
- **WHEN** o consumidor posiciona o cursor sobre um método público do pacote na IDE
- **THEN** a descrição, os parâmetros e o retorno documentados são exibidos

#### Scenario: Depuração do código-fonte
- **WHEN** o consumidor entra (step into) em um método do pacote durante a depuração
- **THEN** o depurador baixa o código-fonte correspondente ao commit da release

### Requirement: Versionamento semântico
As versões SHALL seguir SemVer 2.0: mudanças incompatíveis na API pública MUST incrementar a versão major, e cada release MUST ter uma entrada correspondente no CHANGELOG.

#### Scenario: Release com mudança incompatível
- **WHEN** uma release remove ou altera a assinatura de um membro público
- **THEN** a versão major é incrementada e o CHANGELOG descreve a migração

### Requirement: Releases verificadas
Nenhuma versão SHALL ser publicada sem que a compilação e a suíte de testes completa tenham sido aprovadas para o mesmo commit.

#### Scenario: Teste falhando bloqueia publicação
- **WHEN** um teste falha no commit marcado com a tag de release
- **THEN** o pacote não é publicado no NuGet
