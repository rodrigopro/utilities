# Spec Delta

## ADDED Requirements

### Requirement: Registro dos serviços de proteção de dados
A extensão de registro SHALL disponibilizar como singletons os serviços de cifragem híbrida, cifragem simétrica e hash de senhas, configurados a partir das seções `Cryptography`, `Cryptography:Symmetric` e `Cryptography:PasswordHashing`, registrando cada serviço somente quando sua seção estiver presente.

#### Scenario: Seção simétrica configurada
- **WHEN** a configuração contém `Cryptography:Symmetric` válida e a extensão é chamada
- **THEN** o serviço de cifragem simétrica pode ser resolvido do contêiner

#### Scenario: Seção ausente
- **WHEN** a configuração não contém `Cryptography:Symmetric`
- **THEN** o serviço de cifragem simétrica não é registrado e a inicialização não falha por isso
