# Design

## Context

O código atual duplica o cálculo de módulo 11 em CPF e CNPJ, converte cada caractere com `int.Parse(c.ToString())` e normaliza com `DigitsOnly`. Ver proposal.md — Why.

## Goals / Non-Goals

**Goals:**
- Um único algoritmo de dígito verificador, sem alocações, compartilhado por CPF e CNPJ.
- Compatibilidade total com o CNPJ alfanumérico conforme a especificação da Receita Federal.

**Non-Goals:**
- Consulta de situação cadastral na Receita (exige serviço externo).

## Decisions

1. **Normalização estrita antes da validação.** A entrada é aceita se, removidos apenas os separadores de máscara (`.`, `/`, `-` e espaços), restarem exatamente 11 (CPF) ou 14 (CNPJ) caracteres válidos. Qualquer outro caractere invalida o documento. Alternativa (atual): descartar tudo que não é dígito — mascara erros de digitação e entradas maliciosas.
2. **Valor do caractere = código ASCII − 48**, conforme a regra oficial do CNPJ alfanumérico (`'0'..'9'` → 0..9, `'A'` → 17 … `'Z'` → 42). Para dígitos o resultado é idêntico ao cálculo numérico tradicional, então um único algoritmo atende os dois formatos e os CNPJs numéricos existentes continuam válidos.
3. **Módulo 11 genérico**: `ComputeCheckDigit(ReadOnlySpan<char> body, ReadOnlySpan<int> weights)` com resto < 2 → 0, senão 11 − resto. Pesos: CPF 10..2 / 11..2; CNPJ 5..2,9..2 / 6..2,9..2.
4. **Minúsculas aceitas no CNPJ** e convertidas para maiúsculas na normalização, pois usuários digitam em minúsculas; o formato canônico persistido é sempre maiúsculo.
5. **Sequências repetidas** são rejeitadas verificando se todos os caracteres normalizados são iguais (cobre `00000000000` e `AAAAAAAAAAAA..`).

## Risks / Trade-offs

- [Entradas antes aceitas por terem lixo em volta passam a ser rejeitadas] → comportamento desejado; documentado como correção no CHANGELOG.
- [Sistemas consumidores com CNPJ numérico em banco] → o validador aceita ambos; a migração de schema é responsabilidade do consumidor, com orientação no README.
