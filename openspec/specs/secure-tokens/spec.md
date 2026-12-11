# secure-tokens Specification

## Purpose
Gera valores aleatórios criptograficamente seguros para tokens de acesso, links de confirmação e códigos de verificação enviados ao usuário.

## Requirements

### Requirement: Token seguro para URL
A geração de token SHALL produzir, a partir da quantidade de bytes aleatórios solicitada (mínimo 16), um texto Base64Url sem preenchimento, seguro para uso em URLs.

#### Scenario: Token de 32 bytes
- **WHEN** um token de 32 bytes é gerado
- **THEN** o resultado tem 43 caracteres, todos do alfabeto `A-Z`, `a-z`, `0-9`, `-` e `_`

#### Scenario: Tamanho insuficiente
- **WHEN** um token de 8 bytes é solicitado
- **THEN** uma `ArgumentOutOfRangeException` é lançada

### Requirement: Código numérico de verificação
A geração de código numérico SHALL produzir um código com a quantidade de dígitos solicitada (de 4 a 10), preservando zeros à esquerda, com distribuição uniforme.

#### Scenario: Código de 6 dígitos
- **WHEN** um código de 6 dígitos é gerado
- **THEN** o resultado tem exatamente 6 caracteres numéricos

#### Scenario: Distribuição uniforme
- **WHEN** 100.000 códigos de 4 dígitos são gerados
- **THEN** a frequência do primeiro dígito não difere da uniforme em teste qui-quadrado com significância de 1%
