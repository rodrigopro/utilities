# Proposal

## Why

O codec RSA só cifra textos de até ~446 bytes (chave de 4096 bits com OAEP-SHA256): um JSON, um documento ou um token um pouco maior já falha. Além disso, consumidores da biblioteca recorrem ao RSA para casos em que ele não é a ferramenta adequada — cifrar colunas de banco com uma chave da própria aplicação (simétrico é ordens de grandeza mais rápido) ou "cifrar" senhas, que devem ser armazenadas com hash lento e salt, nunca de forma reversível. Oferecer as primitivas corretas, com padrões seguros, evita que cada projeto improvise.

## What Changes

- Cifragem híbrida (RSA-OAEP envolve uma chave AES-256-GCM aleatória) para textos e bytes de tamanho arbitrário, usando o mesmo par de chaves do codec RSA.
- Cifragem simétrica autenticada AES-256-GCM com suporte a rotação de chaves (identificador de chave no texto cifrado) e dados associados opcionais.
- Hash de senhas com PBKDF2-HMAC-SHA256, salt aleatório, formato autodescritivo, verificação em tempo constante e detecção de necessidade de rehash.
- Geração de tokens seguros (URL-safe) e códigos numéricos de verificação (OTP de uso único por e-mail/SMS).
- Registro dos novos serviços na extensão de DI.

Fora do escopo: Argon2id/bcrypt (exigiriam dependência externa; ver design), TOTP/2FA por aplicativo autenticador, assinatura digital.

## Capabilities

### New Capabilities
- `hybrid-encryption`: cifragem de conteúdo de tamanho arbitrário com par de chaves assimétricas.
- `symmetric-encryption`: cifragem autenticada com chave secreta da aplicação e rotação de chaves.
- `password-hashing`: armazenamento e verificação seguros de senhas.
- `secure-tokens`: geração de valores aleatórios imprevisíveis para tokens e códigos de verificação.

### Modified Capabilities
- `service-registration`: passa a registrar também os serviços de cifragem simétrica, híbrida e hash de senhas. (Capability criada por `modernize-configuration-loading`.)

## Impact

- Novos tipos em `Security/Cryptography/`; opções em `Cryptography:Symmetric` e `Cryptography:PasswordHashing`.
- Nenhuma dependência externa (somente `System.Security.Cryptography`).
- Depende de `harden-rsa-codec` e `modernize-configuration-loading`.
