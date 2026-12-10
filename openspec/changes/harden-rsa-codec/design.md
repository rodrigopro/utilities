# Design

## Context

Ver proposal.md — Why. O codec recebe `IConfiguration` no construtor e é consumido via `IAsymmetricCryptoCodec`.

## Goals / Non-Goals

**Goals:**
- Padrões criptográficos atuais sem exigir conhecimento de criptografia do consumidor.
- Mesmo caminho de configuração em desenvolvimento, testes e produção.
- Caminho de migração seguro para dados cifrados pela 1.x.

**Non-Goals:**
- Assinatura digital (pode virar capability própria no futuro).
- Integração com cofres (Key Vault, AWS KMS) — o consumidor injeta a chave via provedores de `IConfiguration`.

## Decisions

1. **`RSA.Create()` em vez de `RSACryptoServiceProvider`.** Usa a implementação nativa de cada SO (CNG, OpenSSL, Apple) e é a API recomendada. Padding fixo `RSAEncryptionPadding.OaepSHA256`.
2. **Opções tipadas (`RsaCodecOptions`)** com `PrivateKey`, `PrivateKeyPassword`, `PublicKey` e `AllowLegacyPkcs1Decryption`, ligadas à seção `Cryptography` mantendo as chaves atuais (`RSAPrivateKey`, `RSAPassword`) para não quebrar arquivos de configuração. Construtores: `RSACodec(IOptions<RsaCodecOptions>)` e `RSACodec(RsaCodecOptions)`; o construtor `RSACodec(IConfiguration)` permanece como conveniência.
3. **Formato de chave detectado automaticamente**: texto com cabeçalho `-----BEGIN` é importado via `ImportFromEncryptedPem`/`ImportFromPem`; caso contrário, Base64 DER PKCS#8 (formato atual, garantindo compatibilidade).
4. **Chave importada uma vez, na construção.** As operações de cifragem/decifragem com a mesma instância `RSA` são protegidas para uso concorrente (instância por operação a partir dos parâmetros já decifrados, ou sincronização — a escolher pelo benchmark da tarefa 3.2). Alternativa descartada: manter importação por operação — custo de PBKDF2 a cada chamada.
5. **Compatibilidade legada só na decifragem e só por opt-in.** Com `AllowLegacyPkcs1Decryption = true`, `Decrypt` tenta OAEP e, em caso de falha, PKCS#1 v1.5. A cifragem é sempre OAEP. O README documenta que o modo existe apenas durante a migração, pois reintroduz o risco de oráculo de padding.
6. **Gerador estático `RsaKeyGenerator.Generate(password, keySize = 4096)`** retorna chave privada em PEM `ENCRYPTED PRIVATE KEY` (PBKDF2-SHA256, AES-256-CBC, 600.000 iterações, conforme recomendação OWASP atual) e chave pública em PEM `PUBLIC KEY`. Tamanho mínimo aceito: 2048 bits.
7. **Limite de tamanho verificado antes de cifrar**: `(keySizeBytes − 2·32 − 2)` bytes UTF-8; excedido → `ArgumentException` indicando o máximo e sugerindo a cifragem híbrida.

## Risks / Trade-offs

- [Consumidores com dados cifrados pela 1.x] → modo legado + utilitário de recifragem descrito no guia de migração.
- [Fallback para PKCS#1 v1.5 expõe oráculo de padding enquanto ativo] → desligado por padrão, aviso em log ao construir com a opção ligada.
- [Mais iterações de PBKDF2 aumentam o tempo de construção] → ocorre uma única vez por processo.

## Migration Plan

1. Atualizar para 2.0 com `AllowLegacyPkcs1Decryption = true`.
2. Executar rotina do consumidor que decifra e recifra os registros.
3. Desligar a opção. Rollback: voltar à 1.x apenas enquanto nenhum dado novo (OAEP) tiver sido gravado.
