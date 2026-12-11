# Tasks

## 1. Tokens seguros

- [x] 1.1 Implementar geração de token Base64Url e código numérico; verificar com testes de `secure-tokens`, incluindo o teste qui-quadrado

## 2. Hash de senhas

- [x] 2.1 Implementar hash PBKDF2-SHA256 com formato autodescritivo e opções validadas (mínimo 210.000 iterações); verificar com testes de "Hash de senha com salt" e "Custo mínimo"
- [x] 2.2 Implementar verificação em tempo constante e `NeedsRehash`; verificar com testes de "Verificação de senha" e "Detecção de necessidade de rehash"

## 3. Cifragem simétrica

- [x] 3.1 Implementar opções com múltiplas chaves e validação; verificar com teste de "Validação das chaves configuradas"
- [x] 3.2 Implementar cifragem AES-256-GCM com envelope versionado e dados associados; verificar com testes de "Cifragem simétrica autenticada" e "Detecção de adulteração"
- [x] 3.3 Implementar seleção de chave por identificador; verificar com testes de "Rotação de chaves"

## 4. Cifragem híbrida

- [x] 4.1 Implementar envelope híbrido (RSA-OAEP + AES-GCM) reutilizando o carregamento de chaves do codec RSA; verificar com testes de "Cifragem de conteúdo de tamanho arbitrário"
- [x] 4.2 Validar integridade e versão do envelope; verificar com testes de "Integridade do conteúdo cifrado" e "Formato versionado"

## 5. Registro e documentação

- [x] 5.1 Estender `AddRodrigoPROUtilities` para registrar os novos serviços por seção presente; verificar com testes do requisito "Registro dos serviços de proteção de dados"
- [x] 5.2 Documentar no README quando usar cada primitiva, o formato dos envelopes e a rotação de chaves; verificar que os exemplos são executados em teste

## Notas de implementação

- **Registro por serviço** (decisão tomada nesta change): além de `AddRodrigoPROUtilities`, que passou a registrar apenas os serviços cuja configuração está presente, há `AddRsaCodec` (codec RSA e cifragem híbrida, que compartilham as chaves), `AddSymmetricEncryption` e `AddPasswordHasher`, que registram o serviço e exigem configuração válida no startup. Com isso, quem chama `AddRodrigoPROUtilities` sem chave RSA não tem mais o startup interrompido; o cenário de falha por chave ausente passou para `AddRsaCodec` (delta MODIFIED de `service-registration`). Cada registro é idempotente por um marcador próprio.
- O carregamento de chaves RSA foi extraído do `RSACodec` para a classe interna `RsaKeyMaterial`, reaproveitada pela cifragem híbrida, com as mesmas mensagens de erro.
- Nos dois envelopes, os bytes anteriores ao nonce (versão, id da chave ou chave envolvida) entram como dados associados do AES-GCM; no simétrico, seguidos dos dados associados do chamador. Assim, trocar o id da chave ou a chave envolvida invalida a autenticação.
- Hash de senha: salt e hash em Base64 sem preenchimento, como no formato PHC; a verificação aceita qualquer quantidade de iterações entre 1 e 100.000.000 (limite contra hashes forjados que travariam o servidor), e `NeedsRehash` indica rehash quando as iterações são menores que as atuais ou o hash é malformado.
- Tokens: `RandomNumberGenerator.GetString` com o alfabeto `0-9` gera códigos uniformes sem viés de módulo e com zeros à esquerda, inclusive para 10 dígitos. O teste qui-quadrado (1%, 9 graus de liberdade) só falha se três execuções independentes falharem, para não tornar a suíte instável (probabilidade de falha falsa de 1 em 1.000.000).
- Opções simétricas: `Keys` é um dicionário somente leitura preenchido pelo binder de configuração; chaves inválidas, id atual ausente e ids com mais de 255 bytes são rejeitados com o caminho da chave de configuração na mensagem.
