# sensitive-data-masking Specification

## Purpose
Mascara dados pessoais (documentos, e-mails, telefones) para exibição e registro em log, reduzindo a exposição desnecessária de dados conforme o princípio de minimização da LGPD.

## Requirements

### Requirement: Mascaramento de CPF
O mascaramento de CPF SHALL exibir apenas do 4º ao 9º dígito no formato `***.000.000-**`, aceitando entrada com ou sem máscara.

#### Scenario: CPF mascarado
- **WHEN** o mascaramento de CPF é aplicado a `"52998224725"`
- **THEN** o resultado é `"***.982.247-**"`

### Requirement: Mascaramento de CNPJ
O mascaramento de CNPJ SHALL preservar a raiz (8 primeiros caracteres) e ocultar ordem e dígitos verificadores, no formato `00.000.000/****-**`.

#### Scenario: CNPJ mascarado
- **WHEN** o mascaramento de CNPJ é aplicado a `"11.222.333/0001-81"`
- **THEN** o resultado é `"11.222.333/****-**"`

### Requirement: Mascaramento de e-mail
O mascaramento de e-mail SHALL manter o primeiro caractere da parte local e o domínio completo, substituindo os demais caracteres da parte local por `*`.

#### Scenario: E-mail mascarado
- **WHEN** o mascaramento de e-mail é aplicado a `"fulano@exemplo.com"`
- **THEN** o resultado é `"f*****@exemplo.com"`

### Requirement: Mascaramento de telefone
O mascaramento de telefone SHALL manter o DDD e os 4 últimos dígitos, substituindo os demais dígitos por `*` no formato de exibição.

#### Scenario: Celular mascarado
- **WHEN** o mascaramento de telefone é aplicado a `"11987654321"`
- **THEN** o resultado é `"(11) *****-4321"`

### Requirement: Mascaramento genérico
O mascaramento genérico SHALL manter a quantidade informada de caracteres no início e no fim, substituindo os demais pelo caractere de máscara, e MUST mascarar o texto inteiro quando ele não for maior que a soma dos caracteres visíveis.

#### Scenario: Texto longo
- **WHEN** o mascaramento genérico é aplicado a `"ABCDEFGHIJ"` mantendo 2 no início e 2 no fim
- **THEN** o resultado é `"AB******IJ"`

#### Scenario: Texto curto
- **WHEN** o mascaramento genérico é aplicado a `"ABC"` mantendo 2 no início e 2 no fim
- **THEN** o resultado é `"***"`

### Requirement: Dados inválidos nunca expostos
Quando a entrada não for um documento, e-mail ou telefone válido, o mascaramento específico MUST retornar o texto inteiramente mascarado em vez de lançar exceção ou exibir a entrada.

#### Scenario: CPF inválido
- **WHEN** o mascaramento de CPF é aplicado a `"123"`
- **THEN** o resultado é `"***"`
