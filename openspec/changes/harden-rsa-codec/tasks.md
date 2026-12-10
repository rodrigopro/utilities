# Tasks

## 1. Chaves e opções

- [x] 1.1 Criar `RsaCodecOptions` com binding da seção `Cryptography` e fallback para `RSA_PRIVATE_KEY`/`RSA_PASSWORD`; verificar com testes de "Configuração independente do ambiente de execução"
- [x] 1.2 Implementar `RsaKeyGenerator.Generate` (PEM cifrado PBKDF2-SHA256 600k, chave pública PEM, mínimo 2048 bits); verificar com testes de "Geração de par de chaves"
- [x] 1.3 Implementar importação com detecção de formato (PEM cifrado, PEM, Base64 PKCS#8) e validação na construção; verificar com testes de "Formatos de chave aceitos" e "Falha imediata para configuração inválida"

## 2. Operações

- [x] 2.1 Reescrever cifragem/decifragem com `RSA.Create()` e OAEP-SHA256, incluindo política de vazio/nulo e limite de tamanho; verificar com testes de "Cifragem com padding OAEP", "Preservação de conteúdo" e "Limite de tamanho explícito"
- [x] 2.2 Renomear na interface para `Encrypt`/`Decrypt`/`TryDecrypt` e manter `Encode`/`Decode`/`IsEncoded` como `[Obsolete]` na classe; verificar com teste de "Verificação de texto cifrado" e compilação de um consumidor usando os nomes antigos (com aviso)
- [x] 2.3 Implementar modo somente-cifragem com chave pública; verificar com teste de "Modo somente cifragem"
- [x] 2.4 Implementar `AllowLegacyPkcs1Decryption` com fixture de texto cifrado gerado pela 1.x; verificar com testes de "Decifragem legada opcional"

## 3. Robustez e documentação

- [x] 3.1 Garantir segurança para uso concorrente; verificar com teste de "Uso concorrente" (1.000 operações paralelas)
- [x] 3.2 Adicionar benchmark (BenchmarkDotNet) comparando custo por operação antes/depois; verificar que a decifragem da chave não ocorre por operação
- [x] 3.3 Escrever guia de migração 1.x → 2.0 do codec (modo legado e recifragem) no README e CHANGELOG; verificar que o exemplo do guia é executado por um teste

## Notas de implementação

- Concorrência (decisão 4 do design): medição com 1.000 decifragens paralelas e chave de 4096 bits mostrou instância compartilhada com `lock` em ~5,2 s e instância `RSA` por operação, importada da chave já decifrada (`ImportRSAPrivateKey`, ~25 µs), em ~0,95 s — igual ao uso sem sincronização. Adotada a instância por operação: segura por construção e sem contenção.
- Benchmark (`benchmarks/RodrigoPRO.Utilities.Benchmarks`, job curto, 4096 bits, macOS arm64): cifragem 47,8 ms → 0,07 ms; decifragem 52,8 ms → 4,8 ms por operação. O custo restante da decifragem é a própria operação RSA; a decifragem da chave (PBKDF2) não ocorre mais por operação.
- A chave pública é opcional quando a privada está configurada; se as duas forem informadas, a construção verifica que pertencem ao mesmo par.
- `RSACodec` passou a ser `sealed` e `IDisposable` (zera a chave privada em memória no descarte).
- A fixture da tarefa 2.4 (`LegacyRsaFixture`) foi gerada com o código da 1.x antes da reescrita: chave de 2048 bits em Base64 de PKCS#8 cifrado e texto cifrado com PKCS#1 v1.5.
- O alerta de modo legado usa `ILogger<RSACodec>` opcional no construtor; nova dependência `Microsoft.Extensions.Logging.Abstractions`, além de `Microsoft.Extensions.Options`.
- A verificação de consumidor com nomes antigos (tarefa 2.2) é coberta pelo teste dos membros obsoletos, que compila com aviso CS0618 suprimido explicitamente.
