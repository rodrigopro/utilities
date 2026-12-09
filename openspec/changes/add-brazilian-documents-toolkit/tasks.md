# Tasks

## 1. Novos documentos e formatação

- [ ] 1.1 Implementar formatação de CPF, CNPJ, CEP e PIS/NIS sobre o núcleo de normalização; verificar com testes de "Formatação de documentos"
- [ ] 1.2 Implementar validação de CEP e PIS/NIS; verificar com testes de "Validação de CEP" e "Validação de PIS/PASEP/NIS"
- [ ] 1.3 Implementar validação e formatação de telefone com tabela de DDDs (fonte Anatel documentada); verificar com testes de "Validação de telefone brasileiro"
- [ ] 1.4 Implementar identificação de chave Pix; verificar com testes de "Identificação de chave Pix"

## 2. Tipos de valor e integração

- [ ] 2.1 Implementar `Cpf` e `Cnpj` (`ISpanParsable`, `ISpanFormattable`, igualdade); verificar com testes de "Tipos de valor para CPF e CNPJ"
- [ ] 2.2 Implementar `JsonConverter` para os tipos de valor; verificar com teste de "Serialização JSON" e leitura com/sem máscara
- [ ] 2.3 Implementar atributos de validação (CPF, CNPJ, CEP, telefone) com mensagens localizáveis; verificar com testes via `Validator.TryValidateObject`

## 3. Geração para testes

- [ ] 3.1 Implementar gerador com semente opcional para CPF, CNPJ (numérico/alfanumérico) e PIS/NIS; verificar com testes de "Geração de documentos para testes"

## 4. Mascaramento

- [ ] 4.1 Implementar mascaramento genérico; verificar com testes de "Mascaramento genérico"
- [ ] 4.2 Implementar mascaramento de CPF, CNPJ, e-mail e telefone com política de dados inválidos; verificar com todos os cenários de `sensitive-data-masking`

## 5. Documentação

- [ ] 5.1 Documentar APIs com XML docs e adicionar seções "Documentos brasileiros" e "LGPD: mascaramento" ao README; verificar build sem avisos e exemplos executados em teste
