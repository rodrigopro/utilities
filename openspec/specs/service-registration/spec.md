# service-registration Specification

## Purpose
Permite registrar os serviços da biblioteca em um contêiner de injeção de dependência com uma única chamada, com configuração validada na inicialização da aplicação.

## Requirements

### Requirement: Registro dos serviços da biblioteca
A extensão de registro SHALL disponibilizar `IAsymmetricCryptoCodec` como singleton configurado a partir da seção `Cryptography` da configuração informada.

#### Scenario: Resolução do codec
- **WHEN** a aplicação chama a extensão de registro com uma configuração contendo chave válida e resolve `IAsymmetricCryptoCodec`
- **THEN** uma instância funcional é retornada e a mesma instância é retornada em resoluções seguintes

### Requirement: Validação na inicialização
Configurações inválidas dos serviços registrados MUST impedir a inicialização da aplicação hospedada, com mensagem que identifique a chave de configuração problemática.

#### Scenario: Chave ausente no startup
- **WHEN** um host é iniciado com a extensão registrada e sem chave RSA configurada
- **THEN** a inicialização falha com `OptionsValidationException` mencionando `Cryptography:RSAPrivateKey`

### Requirement: Registro não destrutivo
A extensão de registro MUST NOT substituir implementações já registradas pelo consumidor e SHALL poder ser chamada mais de uma vez sem duplicar registros.

#### Scenario: Implementação própria preservada
- **WHEN** o consumidor registra sua própria implementação de `IAsymmetricCryptoCodec` antes de chamar a extensão
- **THEN** a implementação do consumidor é a resolvida
