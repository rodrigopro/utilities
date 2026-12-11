# symmetric-encryption Specification

## Purpose
Cifra dados da própria aplicação (por exemplo, colunas sensíveis em banco) com chave secreta, garantindo confidencialidade e integridade e permitindo a rotação de chaves sem perder dados existentes.

## Requirements

### Requirement: Cifragem simétrica autenticada
A cifragem simétrica SHALL cifrar textos e bytes com a chave atual configurada, produzindo saída diferente a cada chamada, e a decifragem SHALL restaurar o conteúdo original.

#### Scenario: Ida e volta
- **WHEN** `"dado sensível"` é cifrado e depois decifrado
- **THEN** o resultado é `"dado sensível"`

### Requirement: Detecção de adulteração
A decifragem MUST lançar `CryptographicException` quando o texto cifrado ou os dados associados informados não corresponderem aos usados na cifragem.

#### Scenario: Dados associados divergentes
- **WHEN** um conteúdo cifrado com dados associados `"cliente:1"` é decifrado com `"cliente:2"`
- **THEN** uma `CryptographicException` é lançada

### Requirement: Rotação de chaves
A cifragem SHALL usar sempre a chave marcada como atual e registrar seu identificador no texto cifrado; a decifragem SHALL usar a chave correspondente ao identificador, desde que ela continue configurada.

#### Scenario: Dado antigo após rotação
- **WHEN** um conteúdo é cifrado com a chave `k1`, a chave atual passa a ser `k2` e `k1` permanece configurada
- **THEN** o conteúdo é decifrado com sucesso

#### Scenario: Chave removida
- **WHEN** um conteúdo cifrado com `k1` é decifrado após `k1` ser removida da configuração
- **THEN** uma `CryptographicException` é lançada identificando a chave `k1` como ausente

### Requirement: Validação das chaves configuradas
A configuração MUST ser rejeitada quando alguma chave não tiver exatamente 256 bits ou quando a chave atual não estiver entre as chaves configuradas.

#### Scenario: Chave curta
- **WHEN** uma chave de 128 bits é configurada
- **THEN** a validação das opções falha indicando o tamanho exigido
