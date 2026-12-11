# Design

## Context

Após `fix-brazilian-document-validation`, existe um núcleo de normalização e cálculo módulo 11 reutilizável. Ver proposal.md — Why.

## Goals / Non-Goals

**Goals:**
- Uma única fonte de regras por documento, compartilhada por extensões, tipos de valor e atributos.
- Tipos de valor sem alocação extra em relação a `string` e utilizáveis como chave de dicionário e em JSON.

**Non-Goals:**
- Conversores para ORMs (EF Core `ValueConverter`) — podem virar pacote satélite para não acoplar a biblioteca ao EF.

## Decisions

1. **Tipos `readonly record struct Cpf/Cnpj`** armazenando o valor normalizado (sem máscara), implementando `ISpanParsable<T>`, `ISpanFormattable` (`"N"` sem máscara, `"F"` formatado — padrão) e com `JsonConverter` que lê com ou sem máscara e grava sem máscara. `default(Cpf)` é tratado como inválido e lança ao ser formatado. Alternativa: classes — alocação por instância sem ganho.
2. **Telefone**: tabela estática dos DDDs em uso pela Anatel; celular = 9 dígitos iniciando em 9; fixo = 8 dígitos iniciando em 2–5. Serviços especiais (0800, 4004) ficam fora.
3. **Chave Pix**: a detecção segue a ordem do DICT — telefone exige `+55` explícito (evita ambiguidade com CPF de 11 dígitos), CPF, CNPJ, e-mail, EVP (UUID).
4. **Mascaramento com padrão do governo** para CPF (`***.982.247-**`, exibe do 4º ao 9º dígito, como no Portal da Transparência), preservando a máscara de formatação; demais tipos mantêm início/fim mínimos para reconhecimento pelo titular.
5. **Gerador para testes** usa `Random` com semente opcional para reprodutibilidade, e não `RandomNumberGenerator`, pois os valores não são secretos; documentado como "não usar para dados reais".

## Risks / Trade-offs

- [Tabela de DDDs desatualizar] → fonte e data documentadas no código; teste quebra se um DDD conhecido deixar de ser aceito.
- [Gerador produzir CPF de pessoa real] → inevitável matematicamente; documentação orienta uso apenas em testes.
