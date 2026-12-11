# hybrid-encryption Specification

## Purpose
Cifra conteúdo de qualquer tamanho para o detentor de uma chave privada RSA, combinando cifragem assimétrica da chave de sessão com cifragem simétrica autenticada do conteúdo.

## Requirements

### Requirement: Cifragem de conteúdo de tamanho arbitrário
A cifragem híbrida SHALL cifrar textos e sequências de bytes de qualquer tamanho com a chave pública configurada, e a decifragem SHALL restaurar o conteúdo original usando a chave privada correspondente.

#### Scenario: Texto de 1 MB
- **WHEN** um texto de 1 MB é cifrado e depois decifrado com o mesmo par de chaves
- **THEN** o texto original é restaurado integralmente

#### Scenario: Chave de sessão única
- **WHEN** o mesmo texto é cifrado duas vezes
- **THEN** os textos cifrados são diferentes

### Requirement: Integridade do conteúdo cifrado
A decifragem MUST lançar `CryptographicException` quando qualquer byte do texto cifrado tiver sido alterado ou quando o conteúdo tiver sido cifrado para outra chave.

#### Scenario: Conteúdo adulterado
- **WHEN** um byte do conteúdo cifrado é alterado antes da decifragem
- **THEN** uma `CryptographicException` é lançada e nenhum conteúdo parcial é retornado

#### Scenario: Chave diferente
- **WHEN** um conteúdo cifrado para o par A é decifrado com a chave privada do par B
- **THEN** uma `CryptographicException` é lançada

### Requirement: Formato versionado
Todo texto cifrado SHALL carregar um identificador de versão de formato, e a decifragem MUST rejeitar com `CryptographicException` versões desconhecidas.

#### Scenario: Versão desconhecida
- **WHEN** um texto cifrado com o byte de versão alterado para um valor não suportado é decifrado
- **THEN** uma `CryptographicException` é lançada informando versão não suportada
