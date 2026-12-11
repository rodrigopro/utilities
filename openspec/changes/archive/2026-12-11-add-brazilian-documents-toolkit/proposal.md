# Proposal

## Why

Validar CPF/CNPJ é só o primeiro passo do que aplicações brasileiras precisam: elas também formatam documentos para exibição, validam CEP, telefone, PIS/NIS e chaves Pix, precisam de dados válidos em testes e, pela LGPD, devem mascarar dados pessoais em telas, logs e relatórios. Hoje cada projeto consumidor reimplementa isso. Tipos fortes (`Cpf`, `Cnpj`) também evitam que um `string` qualquer circule pelo domínio sem validação.

## What Changes

- Formatação de CPF, CNPJ (numérico e alfanumérico), CEP, PIS/NIS e telefone.
- Validação de CEP, PIS/PASEP/NIS/NIT e telefone brasileiro (DDD existente, celular/fixo, com ou sem `+55`).
- Identificação do tipo de chave Pix (CPF, CNPJ, e-mail, telefone, chave aleatória).
- Tipos de valor `Cpf` e `Cnpj` com `Parse`/`TryParse`, igualdade pelo valor normalizado e serialização JSON.
- Atributos de validação (`[Cpf]`, `[Cnpj]`, `[Cep]`, `[BrazilianPhone]`) para DataAnnotations/ASP.NET Core.
- Gerador de documentos válidos para testes.
- Nova capability de mascaramento de dados sensíveis (documentos, e-mail, telefone e máscara genérica).

Fora do escopo: consulta de CEP/endereço ou situação cadastral em serviços externos; validação de RG/CNH/título de eleitor (regras estaduais heterogêneas — candidatos a change futura).

## Capabilities

### New Capabilities
- `sensitive-data-masking`: mascaramento de dados pessoais para exibição e registro em log, em conformidade com o princípio de minimização da LGPD.

### Modified Capabilities
- `brazilian-documents`: inclusão de formatação, novos documentos (CEP, PIS/NIS, telefone, chave Pix), tipos de valor, atributos de validação e geração para testes. (Capability criada por `fix-brazilian-document-validation`; esta change deve ser arquivada depois dela.)

## Impact

- Novos arquivos em `Extensions/` e novo namespace `RodrigoPRO.Utilities.Brazil` para tipos de valor, atributos e gerador.
- Dependência nova: `System.ComponentModel.Annotations` já faz parte do framework; nenhum pacote externo.
- Depende de `fix-brazilian-document-validation` (algoritmos de CPF/CNPJ) e `fix-string-extensions`.
