# Tasks

## 1. Tokens seguros

- [ ] 1.1 Implementar geração de token Base64Url e código numérico; verificar com testes de `secure-tokens`, incluindo o teste qui-quadrado

## 2. Hash de senhas

- [ ] 2.1 Implementar hash PBKDF2-SHA256 com formato autodescritivo e opções validadas (mínimo 210.000 iterações); verificar com testes de "Hash de senha com salt" e "Custo mínimo"
- [ ] 2.2 Implementar verificação em tempo constante e `NeedsRehash`; verificar com testes de "Verificação de senha" e "Detecção de necessidade de rehash"

## 3. Cifragem simétrica

- [ ] 3.1 Implementar opções com múltiplas chaves e validação; verificar com teste de "Validação das chaves configuradas"
- [ ] 3.2 Implementar cifragem AES-256-GCM com envelope versionado e dados associados; verificar com testes de "Cifragem simétrica autenticada" e "Detecção de adulteração"
- [ ] 3.3 Implementar seleção de chave por identificador; verificar com testes de "Rotação de chaves"

## 4. Cifragem híbrida

- [ ] 4.1 Implementar envelope híbrido (RSA-OAEP + AES-GCM) reutilizando o carregamento de chaves do codec RSA; verificar com testes de "Cifragem de conteúdo de tamanho arbitrário"
- [ ] 4.2 Validar integridade e versão do envelope; verificar com testes de "Integridade do conteúdo cifrado" e "Formato versionado"

## 5. Registro e documentação

- [ ] 5.1 Estender `AddRodrigoPROUtilities` para registrar os novos serviços por seção presente; verificar com testes do requisito "Registro dos serviços de proteção de dados"
- [ ] 5.2 Documentar no README quando usar cada primitiva, o formato dos envelopes e a rotação de chaves; verificar que os exemplos são executados em teste
