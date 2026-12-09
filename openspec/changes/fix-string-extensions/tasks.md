# Tasks

## 1. Sanitização

- [ ] 1.1 Reimplementar `DigitsOnly`, `LettersOnly` e `LettersAndDigitsOnly` removendo caracteres (letras Unicode, dígitos ASCII); verificar com testes cobrindo os cenários de "Extração de dígitos" e "Extração de letras"
- [ ] 1.2 Implementar `RemoveDiacritics`; verificar com teste do cenário "Texto em português"
- [ ] 1.3 Ajustar `RemoveDoubleSpacing` para qualquer espaço em branco + trim; verificar com teste "Espaços mistos"
- [ ] 1.4 Reescrever `ToSlug` sobre `RemoveDiacritics`; verificar com testes "Título acentuado" e "Separadores repetidos"

## 2. Nomes e e-mails

- [ ] 2.1 Implementar capitalização de nomes com partículas e renomear `CamelCase` → `TitleCase` (alias `[Obsolete]`); verificar com testes dos cenários de "Formatação de nomes próprios"
- [ ] 2.2 Endurecer `IsEmail`; verificar com testes de endereços válidos, nome de exibição, domínio não qualificado e 255 caracteres
- [ ] 2.3 Criar `NormalizeEmail` e tornar `FormatEmail` alias `[Obsolete]`; verificar com testes incluindo cultura `tr-TR`

## 3. Contratos e documentação

- [ ] 3.1 Aplicar a política de nulos (anotações `string?` nos predicados, `ArgumentNullException.ThrowIfNull` nas transformações); verificar com testes de "Tratamento de nulos" e build sem avisos de nullability
- [ ] 3.2 Documentar todos os membros com XML docs e registrar no CHANGELOG as mudanças BREAKING com exemplos antes/depois; verificar com build sem avisos CS1591
