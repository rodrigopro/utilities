# password-hashing Specification

## Purpose
Armazena senhas de forma não reversível, com salt e custo computacional configurável, e verifica tentativas de login sem vazar informação por tempo de resposta.

## Requirements

### Requirement: Hash de senha com salt
O hash de senha SHALL produzir uma representação textual autodescritiva contendo algoritmo, versão, iterações, salt aleatório e hash, de modo que a mesma senha gere representações diferentes a cada chamada.

#### Scenario: Salt aleatório
- **WHEN** a senha `"S3nh@Forte"` é processada duas vezes
- **THEN** as duas representações são diferentes e ambas começam com `$pbkdf2-sha256$`

### Requirement: Verificação de senha
A verificação SHALL retornar `true` somente para a senha original, com comparação em tempo constante, e MUST retornar `false` sem lançar exceção para representações malformadas.

#### Scenario: Senha correta
- **WHEN** a senha original é verificada contra sua representação
- **THEN** o resultado é `true`

#### Scenario: Senha incorreta
- **WHEN** `"s3nh@forte"` é verificada contra a representação de `"S3nh@Forte"`
- **THEN** o resultado é `false`

#### Scenario: Representação malformada
- **WHEN** uma senha é verificada contra `"abc"`
- **THEN** o resultado é `false`

### Requirement: Detecção de necessidade de rehash
A biblioteca SHALL indicar que uma representação precisa ser refeita quando seus parâmetros (algoritmo, versão ou iterações) forem mais fracos que a configuração atual.

#### Scenario: Iterações aumentadas
- **WHEN** uma representação criada com 210.000 iterações é avaliada com a configuração atual de 600.000
- **THEN** a necessidade de rehash é indicada

### Requirement: Custo mínimo
A configuração MUST rejeitar quantidades de iterações inferiores a 210.000.

#### Scenario: Iterações insuficientes
- **WHEN** a configuração define 10.000 iterações
- **THEN** a validação das opções falha indicando o mínimo exigido
