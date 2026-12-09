# Tasks

## 1. Chaves e opções

- [ ] 1.1 Criar `RsaCodecOptions` com binding da seção `Cryptography` e fallback para `RSA_PRIVATE_KEY`/`RSA_PASSWORD`; verificar com testes de "Configuração independente do ambiente de execução"
- [ ] 1.2 Implementar `RsaKeyGenerator.Generate` (PEM cifrado PBKDF2-SHA256 600k, chave pública PEM, mínimo 2048 bits); verificar com testes de "Geração de par de chaves"
- [ ] 1.3 Implementar importação com detecção de formato (PEM cifrado, PEM, Base64 PKCS#8) e validação na construção; verificar com testes de "Formatos de chave aceitos" e "Falha imediata para configuração inválida"

## 2. Operações

- [ ] 2.1 Reescrever cifragem/decifragem com `RSA.Create()` e OAEP-SHA256, incluindo política de vazio/nulo e limite de tamanho; verificar com testes de "Cifragem com padding OAEP", "Preservação de conteúdo" e "Limite de tamanho explícito"
- [ ] 2.2 Renomear na interface para `Encrypt`/`Decrypt`/`TryDecrypt` e manter `Encode`/`Decode`/`IsEncoded` como `[Obsolete]` na classe; verificar com teste de "Verificação de texto cifrado" e compilação de um consumidor usando os nomes antigos (com aviso)
- [ ] 2.3 Implementar modo somente-cifragem com chave pública; verificar com teste de "Modo somente cifragem"
- [ ] 2.4 Implementar `AllowLegacyPkcs1Decryption` com fixture de texto cifrado gerado pela 1.x; verificar com testes de "Decifragem legada opcional"

## 3. Robustez e documentação

- [ ] 3.1 Garantir segurança para uso concorrente; verificar com teste de "Uso concorrente" (1.000 operações paralelas)
- [ ] 3.2 Adicionar benchmark (BenchmarkDotNet) comparando custo por operação antes/depois; verificar que a decifragem da chave não ocorre por operação
- [ ] 3.3 Escrever guia de migração 1.x → 2.0 do codec (modo legado e recifragem) no README e CHANGELOG; verificar que o exemplo do guia é executado por um teste
