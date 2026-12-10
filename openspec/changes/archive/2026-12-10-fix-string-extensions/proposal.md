# Proposal

## Why

As extensões de string têm defeitos que contaminam o resto da biblioteca. `DigitsOnly` troca cada caractere não numérico por um **espaço** em vez de removê-lo (`"(11) 9876-5432"` vira `" 11  9876 5432"`), o que faz `IsCPF`/`IsCNPJ` rejeitarem qualquer documento formatado. Além disso, `ToSlug` destrói palavras acentuadas (`"Ação Rápida São Paulo"` → `"a-o-r-pida-s-o-paulo"`), `ToFullName(CamelCase)` não altera nomes em caixa alta, e `IsEmail` aceita `"Fulano <a@b.com>"` e `"a@b"`. Para uma biblioteca voltada ao contexto brasileiro, tratar acentuação corretamente é requisito básico.

## What Changes

- **BREAKING** `DigitsOnly`, `LettersOnly` e `LettersAndDigitsOnly` passam a **remover** os caracteres excedentes (hoje os substituem por espaço).
- **BREAKING** `LettersOnly` e `LettersAndDigitsOnly` passam a considerar letras Unicode (incluindo acentuadas: `ã`, `ç`, `é`).
- `ToSlug` remove diacríticos antes de gerar o slug (`"Ação Rápida"` → `"acao-rapida"`).
- Nova extensão `RemoveDiacritics`.
- `ToFullName` aplica capitalização de nomes corretamente, inclusive para entradas em caixa alta, mantendo partículas (`da`, `de`, `do`, `das`, `dos`, `e`) em minúsculas.
- **BREAKING** `FullNameFormat.CamelCase` renomeado para `TitleCase` (o nome antigo fica como alias `[Obsolete]` durante a 2.x).
- `IsEmail` passa a aceitar somente o endereço puro (sem nome de exibição), com domínio qualificado e tamanho máximo de 254 caracteres.
- `FormatEmail` substituído por `NormalizeEmail` (trim, remoção de espaços, minúsculas invariantes); `FormatEmail` vira alias `[Obsolete]`.
- `RemoveDoubleSpacing` passa a colapsar qualquer sequência de espaços em branco (tab, quebra de linha) e a remover espaços nas pontas.
- Política explícita para `null`: predicados (`Is*`) retornam `false`; transformações lançam `ArgumentNullException`.

Fora do escopo: validação de documentos (change `fix-brazilian-document-validation`) e mascaramento de dados sensíveis (change `add-brazilian-documents-toolkit`).

## Capabilities

### New Capabilities
- `string-extensions`: normalização, sanitização e validação de textos (dígitos, letras, slugs, nomes próprios, e-mails).

### Modified Capabilities

## Impact

- `StringExtension.cs`; consumidores que dependiam dos espaços inseridos por `DigitsOnly`/`LettersOnly` terão saída diferente (documentado no CHANGELOG da 2.0).
- Sem novas dependências (uso de `string.Normalize(NormalizationForm.FormD)` e `UnicodeCategory` da BCL).
