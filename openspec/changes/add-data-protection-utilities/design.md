# Design

## Context

Após `harden-rsa-codec`, há carregamento de chaves RSA confiável e opções tipadas; após `modernize-configuration-loading`, existe a extensão de DI. Ver proposal.md — Why.

## Goals / Non-Goals

**Goals:**
- Padrões seguros por omissão: o consumidor não escolhe algoritmo, modo, nonce ou iterações.
- Formatos de saída versionados, para permitir evolução de algoritmo sem perder dados antigos.

**Non-Goals:**
- Streaming de arquivos muito grandes (> memória disponível); a API trabalha com `string`/`byte[]`.
- Gestão/armazenamento de chaves (fica com o provedor de configuração ou cofre do consumidor).

## Decisions

1. **Envelope binário versionado, codificado em Base64**:
   - Híbrido: `versão(1) | tamanho da chave envolvida(2) | chave AES envolvida por RSA-OAEP-SHA256 | nonce(12) | tag(16) | conteúdo cifrado`.
   - Simétrico: `versão(1) | id da chave(1..n, prefixado por tamanho) | nonce(12) | tag(16) | conteúdo cifrado`.
   A versão permite trocar algoritmos no futuro mantendo a decifragem do legado.
2. **AES-GCM da BCL** (`System.Security.Cryptography.AesGcm`) com nonce aleatório de 96 bits por mensagem. Alternativa: AES-CBC + HMAC — mais código e mais chances de erro. Limite de mensagens por chave com nonce aleatório (~2³²) documentado como motivo para rotação.
3. **Rotação de chaves simétricas**: opções com lista `Keys` (id → chave Base64 de 32 bytes) e `CurrentKeyId`; cifra sempre com a atual, decifra com qualquer uma presente.
4. **PBKDF2-HMAC-SHA256 com 600.000 iterações** (recomendação OWASP atual), salt de 16 bytes, hash de 32 bytes, formato `$pbkdf2-sha256$v=1$i=600000$<salt>$<hash>`. Argon2id seria preferível, mas não existe na BCL e a regra do projeto é usar apenas primitivas da plataforma; o formato autodescritivo permite adicionar Argon2id depois e migrar via rehash no login.
5. **Comparação em tempo constante** com `CryptographicOperations.FixedTimeEquals`.
6. **Tokens** com `RandomNumberGenerator.GetBytes` + Base64Url; códigos numéricos com `RandomNumberGenerator.GetInt32` para evitar viés de módulo.

## Risks / Trade-offs

- [Chave simétrica vazada compromete todos os dados] → rotação suportada e documentada; recomenda-se armazenar chaves em cofre.
- [600.000 iterações custam ~centenas de ms por login em hardware modesto] → parâmetro configurável com mínimo de 210.000; `NeedsRehash` permite ajustar sem invalidar senhas.
- [Envelope proprietário não interoperável com outras linguagens] → formato documentado no README para permitir implementações compatíveis.
