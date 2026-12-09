# Proposal

## Why

O `RSACodec` tem problemas de segurança e de usabilidade confirmados por execução:

- **Padding PKCS#1 v1.5** (`OAEP = false`) na cifragem, esquema sujeito a ataques de oráculo de padding (Bleichenbacher). O padrão atual é OAEP com SHA-256.
- **`KeyGen` gera uma chave que o próprio codec não carrega**: a saída é PEM (`-----BEGIN PRIVATE KEY-----`), mas o carregamento faz `Convert.FromBase64String` direto e lança `FormatException`. O rótulo PEM também está errado para PKCS#8 cifrado (deveria ser `ENCRYPTED PRIVATE KEY`).
- **Origem da chave depende de `Debugger.IsAttached`**: com depurador lê `IConfiguration`; sem depurador lê variáveis de ambiente. O comportamento muda entre a máquina do desenvolvedor e produção, e testes automatizados nunca exercitam o caminho de produção.
- **Custo por operação**: cada `Encode`/`Decode` cria um `RSACryptoServiceProvider` (API legada) e decifra a chave PKCS#8 com 100.000 iterações de PBKDF2.
- **Falhas tardias e obscuras**: chave ausente só falha na primeira operação; textos acima do limite do RSA (~446 bytes) falham com exceção de plataforma (`AppleCFErrorCryptographicException` no macOS); `Encode("   ")` retorna `""`, perdendo o dado silenciosamente.

## What Changes

- **BREAKING** cifragem passa a usar exclusivamente RSA-OAEP-SHA256; textos cifrados pela 1.x só podem ser decifrados com a opção explícita de compatibilidade (ver design).
- **BREAKING** `Encode`/`Decode` renomeados para `Encrypt`/`Decrypt` na interface; `IsEncoded` substituído por `TryDecrypt`. Os nomes antigos ficam `[Obsolete]` na classe concreta.
- Chave aceita em PEM (cifrado ou não) e em Base64 DER; geração de chaves movida para um gerador estático que produz par de chaves PEM compatível com o codec.
- Configuração sempre via `IConfiguration`/Options, sem `Debugger.IsAttached`; variáveis legadas `RSA_PRIVATE_KEY`/`RSA_PASSWORD` continuam aceitas como fallback durante a 2.x.
- Modo somente-cifragem com chave pública.
- Validação na construção (fail fast) e erros claros para chave inválida, senha incorreta e tamanho máximo excedido.
- Chave decifrada uma única vez; instância segura para uso concorrente (registro como singleton).

Fora do escopo: cifragem de textos de tamanho arbitrário (híbrida) — change `add-data-protection-utilities`; registro em DI — change `modernize-configuration-loading`.

## Capabilities

### New Capabilities
- `asymmetric-encryption`: cifragem e decifragem de textos curtos com par de chaves RSA, geração e carregamento de chaves.

### Modified Capabilities

## Impact

- `RSACodec.cs`, `IAsymmetricCryptoCodec.cs`; nova classe de opções e gerador de chaves.
- Dados cifrados pela 1.x precisam de migração (decifrar com o modo legado e recifrar).
- Variáveis de ambiente passam a seguir o padrão do `IConfiguration` (`Cryptography__RSAPrivateKey`).
