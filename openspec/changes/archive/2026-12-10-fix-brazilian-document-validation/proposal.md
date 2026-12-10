# Proposal

## Why

A validação de documentos, principal diferencial da biblioteca, está incorreta em produção:

- `IsCPF("529.982.247-25")` e `IsCNPJ("11.222.333/0001-81")` retornam `false` — qualquer documento com máscara é rejeitado (efeito do defeito em `DigitsOnly`).
- `IsCNPJ("00000000000000")` retorna `true`: sequências repetidas não são bloqueadas no CNPJ (só no CPF).
- Lixo na entrada é ignorado: como tudo que não é dígito é descartado, `"abc529982247xyz25"` seria tratado como CPF.
- O **CNPJ alfanumérico** (IN RFB nº 2.229/2024) começou a ser emitido em julho/2026. Qualquer sistema que use a biblioteca hoje rejeita CNPJs novos e legítimos — e a simples correção via `DigitsOnly` tornaria isso permanente, pois descartaria as letras.

## What Changes

- Validação de CPF aceita entrada com ou sem máscara e rejeita caracteres fora do formato.
- Validação de CNPJ aceita o formato numérico e o **alfanumérico** (12 primeiras posições `A-Z`/`0-9`, dígitos verificadores numéricos), com ou sem máscara, sem diferenciar maiúsculas de minúsculas.
- Ambas rejeitam sequências de caracteres idênticos, tamanho incorreto, `null` e vazio.
- **BREAKING** métodos renomeados para `IsCpf`/`IsCnpj` (diretriz de nomenclatura .NET); `IsCPF`/`IsCNPJ` ficam como aliases `[Obsolete]` durante a 2.x.
- Novos `NormalizeCpf`/`NormalizeCnpj`, que retornam o documento sem máscara (CNPJ em maiúsculas) para persistência.

Fora do escopo: formatação/máscara de exibição, geração de documentos para testes e outros tipos de documento (change `add-brazilian-documents-toolkit`).

## Capabilities

### New Capabilities
- `brazilian-documents`: validação e normalização de documentos brasileiros (CPF e CNPJ numérico/alfanumérico).

### Modified Capabilities

## Impact

- `BrazilianDocumentsExtension.cs` reescrito; deixa de depender de `DigitsOnly`.
- Consumidores que persistem CNPJ em colunas numéricas (`bigint`, `decimal`) precisarão migrar para texto — alerta no README/CHANGELOG.
- Depende de `fix-string-extensions` apenas para testes cruzados; não há dependência de código.
