# brazilian-documents Specification

## Purpose
Valida e normaliza documentos de identificação brasileiros (CPF e CNPJ, inclusive o CNPJ alfanumérico), aceitando as formas em que são digitados por usuários.

## Requirements

### Requirement: Validação de CPF
`IsCpf` SHALL retornar `true` somente quando a entrada, com ou sem a máscara `000.000.000-00`, contiver exatamente 11 dígitos cujos dois dígitos verificadores estejam corretos pelo cálculo de módulo 11.

#### Scenario: CPF sem máscara
- **WHEN** `IsCpf` é aplicado a `"52998224725"`
- **THEN** o resultado é `true`

#### Scenario: CPF com máscara
- **WHEN** `IsCpf` é aplicado a `"529.982.247-25"`
- **THEN** o resultado é `true`

#### Scenario: Dígito verificador incorreto
- **WHEN** `IsCpf` é aplicado a `"529.982.247-26"`
- **THEN** o resultado é `false`

### Requirement: Validação de CNPJ
`IsCnpj` SHALL retornar `true` somente quando a entrada, com ou sem a máscara `00.000.000/0000-00`, contiver 12 caracteres alfanuméricos seguidos de 2 dígitos verificadores numéricos corretos, calculados por módulo 11 usando como valor de cada caractere seu código ASCII menos 48.

#### Scenario: CNPJ numérico com máscara
- **WHEN** `IsCnpj` é aplicado a `"11.222.333/0001-81"`
- **THEN** o resultado é `true`

#### Scenario: CNPJ numérico sem máscara
- **WHEN** `IsCnpj` é aplicado a `"11222333000181"`
- **THEN** o resultado é `true`

#### Scenario: CNPJ alfanumérico
- **WHEN** `IsCnpj` é aplicado a `"12.ABC.345/01DE-35"`
- **THEN** o resultado é `true`

#### Scenario: CNPJ alfanumérico em minúsculas
- **WHEN** `IsCnpj` é aplicado a `"12abc34501de35"`
- **THEN** o resultado é `true`

#### Scenario: Letra na posição do dígito verificador
- **WHEN** `IsCnpj` é aplicado a `"12ABC34501DE3A"`
- **THEN** o resultado é `false`

### Requirement: Rejeição de entradas malformadas
A validação de CPF e de CNPJ MUST retornar `false` para `null`, texto vazio, quantidade incorreta de caracteres ou qualquer caractere diferente dos aceitos pelo documento e dos separadores `.`, `/`, `-` e espaço.

#### Scenario: Caracteres estranhos
- **WHEN** `IsCpf` é aplicado a `"abc529982247xyz25"`
- **THEN** o resultado é `false`

#### Scenario: Entrada nula
- **WHEN** `IsCnpj` é aplicado a uma referência `null`
- **THEN** o resultado é `false`

#### Scenario: Tamanho incorreto
- **WHEN** `IsCpf` é aplicado a `"5299822472"`
- **THEN** o resultado é `false`

### Requirement: Rejeição de sequências repetidas
A validação MUST retornar `false` para documentos compostos por um único caractere repetido, mesmo que satisfaçam o cálculo dos dígitos verificadores.

#### Scenario: CPF repetido
- **WHEN** `IsCpf` é aplicado a `"111.111.111-11"`
- **THEN** o resultado é `false`

#### Scenario: CNPJ zerado
- **WHEN** `IsCnpj` é aplicado a `"00000000000000"`
- **THEN** o resultado é `false`

### Requirement: Normalização de documentos
`NormalizeCpf` e `NormalizeCnpj` SHALL retornar o documento válido sem separadores (CNPJ com letras em maiúsculas) e MUST lançar `FormatException` quando o documento for inválido.

#### Scenario: Normalização de CNPJ alfanumérico
- **WHEN** `NormalizeCnpj` é aplicado a `"12.abc.345/01de-35"`
- **THEN** o resultado é `"12ABC34501DE35"`

#### Scenario: Normalização de documento inválido
- **WHEN** `NormalizeCpf` é aplicado a `"123.456.789-00"`
- **THEN** uma `FormatException` é lançada
