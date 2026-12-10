# Tasks

## 1. Núcleo de cálculo

- [x] 1.1 Implementar o cálculo genérico de dígito verificador módulo 11 sobre `ReadOnlySpan<char>` com valor ASCII − 48; verificar com testes unitários usando os vetores `52998224725`, `11222333000181` e `12ABC34501DE35`
- [x] 1.2 Implementar a normalização estrita (remoção apenas de `.`, `/`, `-`, espaço; rejeição de demais caracteres; maiúsculas no CNPJ); verificar com testes de "Rejeição de entradas malformadas"

## 2. API pública

- [x] 2.1 Implementar `IsCpf` e `IsCnpj` com rejeição de sequências repetidas; verificar com todos os cenários de "Validação de CPF", "Validação de CNPJ" e "Rejeição de sequências repetidas"
- [x] 2.2 Manter `IsCPF`/`IsCNPJ` como aliases `[Obsolete]` delegando à nova implementação; verificar com teste que garante resultado idêntico
- [x] 2.3 Implementar `NormalizeCpf` e `NormalizeCnpj`; verificar com cenários de "Normalização de documentos"
- [x] 2.4 Adicionar testes baseados em propriedades (gerar corpo aleatório, calcular DV, validar) para CPF, CNPJ numérico e alfanumérico; verificar 10.000 casos sem falha

## 3. Documentação

- [x] 3.1 Documentar com XML docs e seção no README sobre CNPJ alfanumérico (persistir como texto de 14 posições); verificar build sem avisos e revisão do README

## Notas de implementação

- O cálculo de dígito verificador e a normalização usam buffers em pilha (`stackalloc`), sem alocações na validação.
- Os testes baseados em propriedades usam uma implementação de referência independente do módulo 11, escrita no próprio teste, para não validar o código contra ele mesmo.
- A regra CA1708 (nomes que diferem só por maiúsculas) foi suprimida na classe, com justificativa, por causa dos aliases `IsCPF`/`IsCNPJ`; a supressão deve sair junto com os aliases na próxima versão major.
