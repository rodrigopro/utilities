# Design

## Context

Todas as extensões estão em `StringExtension.cs` e usam regex geradas por source generator com classes ASCII (`[^a-zA-Z]`). Ver proposal.md — Why.

## Goals / Non-Goals

**Goals:**
- Comportamento correto para texto em português sem dependências externas.
- Zero alocação desnecessária nos caminhos quentes (`DigitsOnly` é usado em toda validação de documento).

**Non-Goals:**
- Transliteração de alfabetos não latinos em slugs (ex.: cirílico); esses caracteres são descartados.
- Validação de e-mail por consulta DNS/MX.

## Decisions

1. **Filtragem por `char` em vez de regex.** `DigitsOnly` e afins passam a usar `string.Create`/`stackalloc` filtrando com `char.IsAsciiDigit`/`char.IsLetter`. Mais rápido e sem ambiguidade sobre o caractere de substituição. Alternativa: corrigir apenas o replacement da regex para `""` — funciona, mas mantém classes ASCII que excluem letras acentuadas.
2. **Dígitos ASCII apenas.** `DigitsOnly` mantém somente `0-9`; dígitos de outros sistemas (ex.: árabe-índicos) são descartados, pois documentos brasileiros só usam ASCII.
3. **Remoção de diacríticos via decomposição Unicode (FormD)** e descarte de `NonSpacingMark`, seguida de recomposição (FormC).
4. **Capitalização de nomes própria**, sem `TextInfo.ToTitleCase` (que preserva palavras inteiramente em maiúsculas por tratá-las como siglas). Cada palavra é convertida com cultura `pt-BR`; partículas configuradas permanecem minúsculas, exceto se forem a primeira palavra.
5. **`IsEmail` com `MailAddress` + verificações adicionais**: o `Address` resultante deve ser igual à entrada; o domínio deve conter ao menos um ponto e não começar/terminar com ponto ou hífen; tamanho ≤ 254. Alternativa: regex completa da RFC 5322 — difícil de manter e aceita formatos raros que aplicações rejeitam.
6. **Obsolescência em vez de remoção** para `FullNameFormat.CamelCase` e `FormatEmail`, com remoção prevista para a 3.0.

## Risks / Trade-offs

- [Mudança silenciosa de saída de `DigitsOnly`/`LettersOnly`] → destacada como BREAKING no CHANGELOG, com exemplos antes/depois.
- [Regras de e-mail mais estritas podem rejeitar endereços antes aceitos (ex.: `user@localhost`)] → documentar; quem precisar do comportamento antigo usa `MailAddress` diretamente.
