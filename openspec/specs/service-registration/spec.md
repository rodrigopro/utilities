# service-registration Specification

## Purpose
Permite registrar os serviços da biblioteca em um contêiner de injeção de dependência com uma única chamada, com configuração validada na inicialização da aplicação.

## Requirements

### Requirement: Registro dos serviços da biblioteca
A extensão de registro SHALL disponibilizar `IAsymmetricCryptoCodec` como singleton configurado a partir da seção `Cryptography` da configuração informada, sempre que houver chave RSA configurada (na seção ou nas variáveis legadas `RSA_PRIVATE_KEY`).

#### Scenario: Resolução do codec
- **WHEN** a aplicação chama a extensão de registro com uma configuração contendo chave válida e resolve `IAsymmetricCryptoCodec`
- **THEN** uma instância funcional é retornada e a mesma instância é retornada em resoluções seguintes

#### Scenario: Sem chave RSA
- **WHEN** a aplicação chama a extensão de registro geral sem chave RSA configurada
- **THEN** `IAsymmetricCryptoCodec` não é registrado e a inicialização não falha por isso

### Requirement: Validação na inicialização
Configurações inválidas dos serviços registrados MUST impedir a inicialização da aplicação hospedada, com mensagem que identifique a chave de configuração problemática.

#### Scenario: Chave ausente no startup
- **WHEN** um host é iniciado com o registro explícito do codec RSA e sem chave RSA configurada
- **THEN** a inicialização falha com `OptionsValidationException` mencionando `Cryptography:RSAPrivateKey`

#### Scenario: Chave simétrica inválida no startup
- **WHEN** um host é iniciado com a seção `Cryptography:Symmetric` contendo uma chave de 128 bits
- **THEN** a inicialização falha com `OptionsValidationException` mencionando a chave configurada

### Requirement: Registro não destrutivo
A extensão de registro MUST NOT substituir implementações já registradas pelo consumidor e SHALL poder ser chamada mais de uma vez sem duplicar registros.

#### Scenario: Implementação própria preservada
- **WHEN** o consumidor registra sua própria implementação de `IAsymmetricCryptoCodec` antes de chamar a extensão
- **THEN** a implementação do consumidor é a resolvida

### Requirement: Registro dos serviços de proteção de dados
A extensão de registro SHALL disponibilizar como singletons os serviços de cifragem híbrida, cifragem simétrica e hash de senhas, configurados a partir das seções `Cryptography`, `Cryptography:Symmetric` e `Cryptography:PasswordHashing`, registrando cada serviço somente quando sua seção estiver presente.

#### Scenario: Seção simétrica configurada
- **WHEN** a configuração contém `Cryptography:Symmetric` válida e a extensão é chamada
- **THEN** o serviço de cifragem simétrica pode ser resolvido do contêiner

#### Scenario: Seção ausente
- **WHEN** a configuração não contém `Cryptography:Symmetric`
- **THEN** o serviço de cifragem simétrica não é registrado e a inicialização não falha por isso

### Requirement: Registro individual por serviço
A biblioteca SHALL oferecer uma extensão de registro para cada serviço (codec RSA e cifragem híbrida, cifragem simétrica, hash de senhas), que registra o serviço mesmo sem a seção correspondente e valida sua configuração na inicialização.

#### Scenario: Registro explícito do codec RSA
- **WHEN** a aplicação registra apenas o codec RSA com configuração contendo chave válida
- **THEN** o codec RSA e o serviço de cifragem híbrida podem ser resolvidos, e os demais serviços não são registrados
