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

### Requirement: Formatação de documentos
A biblioteca SHALL formatar documentos válidos nas máscaras oficiais — CPF `000.000.000-00`, CNPJ `00.000.000/0000-00` (letras em maiúsculas), CEP `00000-000` e PIS/NIS `000.00000.00-0` — e MUST lançar `FormatException` para documentos inválidos.

#### Scenario: Formatar CPF
- **WHEN** a formatação de CPF é aplicada a `"52998224725"`
- **THEN** o resultado é `"529.982.247-25"`

#### Scenario: Formatar CNPJ alfanumérico
- **WHEN** a formatação de CNPJ é aplicada a `"12abc34501de35"`
- **THEN** o resultado é `"12.ABC.345/01DE-35"`

#### Scenario: Formatar documento inválido
- **WHEN** a formatação de CPF é aplicada a `"12345678900"`
- **THEN** uma `FormatException` é lançada

### Requirement: Validação de CEP
A validação de CEP SHALL aceitar exatamente 8 dígitos, com ou sem hífen após o quinto dígito, e MUST rejeitar sequências de dígitos repetidos.

#### Scenario: CEP com hífen
- **WHEN** a validação de CEP é aplicada a `"01310-100"`
- **THEN** o resultado é `true`

#### Scenario: CEP zerado
- **WHEN** a validação de CEP é aplicada a `"00000-000"`
- **THEN** o resultado é `false`

### Requirement: Validação de PIS/PASEP/NIS
A validação de PIS/NIS SHALL aceitar 11 dígitos, com ou sem máscara, cujo dígito verificador esteja correto pelo módulo 11 com pesos 3,2,9,8,7,6,5,4,3,2 (resultados 10 e 11 equivalem a 0).

#### Scenario: NIS válido
- **WHEN** a validação de PIS/NIS é aplicada a `"120.56347.63-8"`
- **THEN** o resultado é `true`

#### Scenario: NIS com dígito errado
- **WHEN** a validação de PIS/NIS é aplicada a `"120.56347.63-9"`
- **THEN** o resultado é `false`

### Requirement: Validação de telefone brasileiro
A validação de telefone SHALL aceitar números com DDD em uso, opcionalmente precedidos de `+55` ou `55`, sendo celular com 9 dígitos iniciados por 9 ou fixo com 8 dígitos iniciados de 2 a 5, com ou sem máscara.

#### Scenario: Celular formatado
- **WHEN** a validação de telefone é aplicada a `"+55 (11) 98765-4321"`
- **THEN** o resultado é `true`

#### Scenario: DDD inexistente
- **WHEN** a validação de telefone é aplicada a `"(20) 98765-4321"`
- **THEN** o resultado é `false`

#### Scenario: Formatação de celular
- **WHEN** a formatação de telefone é aplicada a `"11987654321"`
- **THEN** o resultado é `"(11) 98765-4321"`

### Requirement: Identificação de chave Pix
A biblioteca SHALL identificar o tipo de uma chave Pix como CPF, CNPJ, e-mail, telefone (formato `+55` seguido de DDD e número) ou chave aleatória (UUID), e MUST indicar chave inválida quando nenhum tipo corresponder.

#### Scenario: Chave aleatória
- **WHEN** a chave `"123e4567-e89b-12d3-a456-426614174000"` é analisada
- **THEN** o tipo identificado é chave aleatória

#### Scenario: Telefone exige código do país
- **WHEN** a chave `"+5511987654321"` é analisada
- **THEN** o tipo identificado é telefone

#### Scenario: Chave inválida
- **WHEN** a chave `"não é uma chave"` é analisada
- **THEN** a chave é indicada como inválida

### Requirement: Tipos de valor para CPF e CNPJ
Os tipos `Cpf` e `Cnpj` SHALL ser criados somente a partir de documentos válidos, considerar iguais documentos com e sem máscara e serializar em JSON sem máscara, aceitando ambas as formas na leitura.

#### Scenario: Igualdade independente de máscara
- **WHEN** `Cpf.Parse("529.982.247-25")` é comparado com `Cpf.Parse("52998224725")`
- **THEN** os valores são iguais

#### Scenario: TryParse inválido
- **WHEN** `Cnpj.TryParse("11.222.333/0001-82", out _)` é executado
- **THEN** o resultado é `false`

#### Scenario: Serialização JSON
- **WHEN** um objeto com propriedade `Cpf` de valor `529.982.247-25` é serializado
- **THEN** o JSON contém `"52998224725"`

### Requirement: Atributos de validação de modelo
A biblioteca SHALL fornecer atributos de validação para CPF, CNPJ, CEP e telefone que reprovem valores inválidos e aprovem valores nulos ou vazios, deixando a obrigatoriedade a cargo de `[Required]`.

#### Scenario: Modelo com CPF inválido
- **WHEN** um modelo com propriedade anotada com o atributo de CPF e valor `"111.111.111-11"` é validado
- **THEN** a validação falha com mensagem para essa propriedade

#### Scenario: Valor nulo
- **WHEN** a propriedade anotada é `null`
- **THEN** a validação do atributo é aprovada

### Requirement: Geração de documentos para testes
O gerador SHALL produzir CPFs, CNPJs (numéricos ou alfanuméricos) e PIS/NIS válidos, com ou sem máscara, e MUST produzir a mesma sequência quando inicializado com a mesma semente.

#### Scenario: Documento gerado é válido
- **WHEN** 1.000 CNPJs alfanuméricos são gerados
- **THEN** todos são aprovados pela validação de CNPJ

#### Scenario: Reprodutibilidade
- **WHEN** dois geradores com a semente `42` geram um CPF cada
- **THEN** os CPFs são iguais
