# string-extensions Specification

## Purpose
Oferece extensões de string para sanitizar, normalizar e validar textos de entrada de forma correta para o português, incluindo acentuação.

## Requirements

### Requirement: Extração de dígitos
`DigitsOnly` SHALL retornar somente os dígitos ASCII (`0`–`9`) da entrada, na ordem original, sem inserir nenhum outro caractere.

#### Scenario: Telefone formatado
- **WHEN** `DigitsOnly` é aplicado a `"(11) 9876-5432"`
- **THEN** o resultado é `"1198765432"`

#### Scenario: Entrada sem dígitos
- **WHEN** `DigitsOnly` é aplicado a `"abc"`
- **THEN** o resultado é uma string vazia

### Requirement: Extração de letras
`LettersOnly` SHALL retornar somente as letras da entrada, incluindo letras acentuadas, e `LettersAndDigitsOnly` SHALL retornar letras e dígitos ASCII, ambos removendo os demais caracteres.

#### Scenario: Letras acentuadas preservadas
- **WHEN** `LettersOnly` é aplicado a `"São João, 123!"`
- **THEN** o resultado é `"SãoJoão"`

#### Scenario: Letras e dígitos
- **WHEN** `LettersAndDigitsOnly` é aplicado a `"Ação-2024!"`
- **THEN** o resultado é `"Ação2024"`

### Requirement: Remoção de diacríticos
`RemoveDiacritics` SHALL substituir caracteres acentuados pela letra base correspondente, preservando os demais caracteres.

#### Scenario: Texto em português
- **WHEN** `RemoveDiacritics` é aplicado a `"Ação, Pão e Coração"`
- **THEN** o resultado é `"Acao, Pao e Coracao"`

### Requirement: Geração de slug
`ToSlug` SHALL produzir um texto em minúsculas, sem diacríticos, contendo apenas letras ASCII, dígitos e hífens simples entre palavras, sem hífen no início ou no fim.

#### Scenario: Título acentuado
- **WHEN** `ToSlug` é aplicado a `"Ação Rápida em São Paulo!"`
- **THEN** o resultado é `"acao-rapida-em-sao-paulo"`

#### Scenario: Separadores repetidos
- **WHEN** `ToSlug` é aplicado a `"  --Olá___Mundo--  "`
- **THEN** o resultado é `"ola-mundo"`

### Requirement: Normalização de espaços
`RemoveDoubleSpacing` SHALL substituir cada sequência de caracteres de espaço em branco (incluindo tabulações e quebras de linha) por um único espaço e remover espaços no início e no fim.

#### Scenario: Espaços mistos
- **WHEN** `RemoveDoubleSpacing` é aplicado a `"  Maria \t da\n  Silva  "`
- **THEN** o resultado é `"Maria da Silva"`

### Requirement: Formatação de nomes próprios
`ToFullName` com o formato `TitleCase` SHALL capitalizar a primeira letra de cada palavra e colocar o restante em minúsculas, independentemente da caixa original, mantendo as partículas `da`, `de`, `do`, `das`, `dos` e `e` em minúsculas quando não forem a primeira palavra.

#### Scenario: Nome em caixa alta
- **WHEN** `ToFullName(FullNameFormat.TitleCase)` é aplicado a `"RODRIGO DA SILVA"`
- **THEN** o resultado é `"Rodrigo da Silva"`

#### Scenario: Partícula como primeira palavra
- **WHEN** `ToFullName(FullNameFormat.TitleCase)` é aplicado a `"de oliveira"`
- **THEN** o resultado é `"De Oliveira"`

#### Scenario: Formatos de caixa
- **WHEN** `ToFullName` é aplicado a `" maria  souza "` com `UpperCase`
- **THEN** o resultado é `"MARIA SOUZA"`

### Requirement: Validação de e-mail
`IsEmail` SHALL retornar `true` somente para um endereço puro (sem nome de exibição nem espaços), com parte local não vazia, domínio contendo ao menos um ponto e tamanho total de no máximo 254 caracteres.

#### Scenario: Endereço válido
- **WHEN** `IsEmail` é aplicado a `"contato@exemplo.com.br"`
- **THEN** o resultado é `true`

#### Scenario: Nome de exibição rejeitado
- **WHEN** `IsEmail` é aplicado a `"Fulano <fulano@exemplo.com>"`
- **THEN** o resultado é `false`

#### Scenario: Domínio não qualificado rejeitado
- **WHEN** `IsEmail` é aplicado a `"fulano@exemplo"`
- **THEN** o resultado é `false`

### Requirement: Normalização de e-mail
`NormalizeEmail` SHALL remover todos os espaços em branco e converter o endereço para minúsculas de forma independente de cultura.

#### Scenario: Endereço com espaços e maiúsculas
- **WHEN** `NormalizeEmail` é aplicado a `"  Fulano.Silva @Exemplo.COM "`
- **THEN** o resultado é `"fulano.silva@exemplo.com"`

#### Scenario: Independência de cultura
- **WHEN** a cultura corrente é `tr-TR` e `NormalizeEmail` é aplicado a `"INFO@EXEMPLO.COM"`
- **THEN** o resultado é `"info@exemplo.com"`

### Requirement: Tratamento de nulos
Predicados de validação (`Is*`) SHALL retornar `false` para entrada `null`, e extensões de transformação MUST lançar `ArgumentNullException` para entrada `null`.

#### Scenario: Predicado com nulo
- **WHEN** `IsEmail` é aplicado a uma referência `null`
- **THEN** o resultado é `false`

#### Scenario: Transformação com nulo
- **WHEN** `ToSlug` é aplicado a uma referência `null`
- **THEN** uma `ArgumentNullException` é lançada
