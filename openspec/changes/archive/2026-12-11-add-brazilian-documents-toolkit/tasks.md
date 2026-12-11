# Tasks

## 1. Novos documentos e formatação

- [x] 1.1 Implementar formatação de CPF, CNPJ, CEP e PIS/NIS sobre o núcleo de normalização; verificar com testes de "Formatação de documentos"
- [x] 1.2 Implementar validação de CEP e PIS/NIS; verificar com testes de "Validação de CEP" e "Validação de PIS/PASEP/NIS"
- [x] 1.3 Implementar validação e formatação de telefone com tabela de DDDs (fonte Anatel documentada); verificar com testes de "Validação de telefone brasileiro"
- [x] 1.4 Implementar identificação de chave Pix; verificar com testes de "Identificação de chave Pix"

## 2. Tipos de valor e integração

- [x] 2.1 Implementar `Cpf` e `Cnpj` (`ISpanParsable`, `ISpanFormattable`, igualdade); verificar com testes de "Tipos de valor para CPF e CNPJ"
- [x] 2.2 Implementar `JsonConverter` para os tipos de valor; verificar com teste de "Serialização JSON" e leitura com/sem máscara
- [x] 2.3 Implementar atributos de validação (CPF, CNPJ, CEP, telefone) com mensagens localizáveis; verificar com testes via `Validator.TryValidateObject`

## 3. Geração para testes

- [x] 3.1 Implementar gerador com semente opcional para CPF, CNPJ (numérico/alfanumérico) e PIS/NIS; verificar com testes de "Geração de documentos para testes"

## 4. Mascaramento

- [x] 4.1 Implementar mascaramento genérico; verificar com testes de "Mascaramento genérico"
- [x] 4.2 Implementar mascaramento de CPF, CNPJ, e-mail e telefone com política de dados inválidos; verificar com todos os cenários de `sensitive-data-masking`

## 5. Documentação

- [x] 5.1 Documentar APIs com XML docs e adicionar seções "Documentos brasileiros" e "LGPD: mascaramento" ao README; verificar build sem avisos e exemplos executados em teste

## Notas de implementação

- As regras de todos os documentos ficam em uma classe interna (`Brazil/DocumentRules`), usada por extensões, tipos de valor, atributos, gerador e mascaramento; o núcleo de CPF/CNPJ da change anterior foi movido para ela e passou a operar sobre `ReadOnlySpan<char>`.
- Nomes públicos: `FormatCpf`, `FormatCnpj`, `IsCep`/`NormalizeCep`/`FormatCep`, `IsPis`/`NormalizePis`/`FormatPis` (cobre PIS, PASEP, NIS e NIT), `IsBrazilianPhone`/`NormalizeBrazilianPhone`/`FormatBrazilianPhone`, `GetPixKeyType` (enum `PixKeyType`, com `Invalid = 0`), `MaskCpf`, `MaskCnpj`, `MaskEmail`, `MaskBrazilianPhone` e `Mask`.
- `Cpf`/`Cnpj`: as sobrecargas com `IFormatProvider` exigidas por `ISpanParsable`/`ISpanFormattable` foram implementadas explicitamente. Se fossem públicas, o analisador CA1305 alertaria em todo consumidor que chamasse `Cpf.Parse(string)`; a API pública expõe `Parse`, `TryParse`, `ToString(format)` e `TryFormat` sem provider (o provider seria ignorado de qualquer forma). Os conversores JSON também suportam os tipos como chave de dicionário.
- PIS/NIS: sequências repetidas são rejeitadas, como em CPF/CNPJ (a spec não exigia; `00000000000` passaria pelo cálculo).
- Telefone: o prefixo `55` sem `+` só é tratado como código do país quando há mais de 11 dígitos, evitando confusão com o DDD 55; serviços especiais (0800, 4004) ficam fora. Na chave Pix, o telefone exige `+55` e aceita separadores.
- E-mail: com parte local de um caractere, o caractere também é mascarado (`*@exemplo.com`), para não exibir a parte local inteira.
- Mascaramento genérico conta unidades UTF-16; `null` resulta em texto vazio em todos os métodos de mascaramento.
- `IsEmail` passou a declarar `[NotNullWhen(true)]`, como os demais validadores.
