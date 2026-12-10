# asymmetric-encryption Specification

## Purpose
Protege textos curtos (tokens, identificadores, segredos) com cifragem assimétrica RSA usando padrões atuais, com chaves geradas e carregadas de forma consistente entre ambientes.

## Requirements

### Requirement: Cifragem com padding OAEP
`Encrypt` SHALL cifrar o texto em UTF-8 com RSA e padding OAEP-SHA256 e retornar o resultado em Base64; textos cifrados MUST NOT usar padding PKCS#1 v1.5.

#### Scenario: Ida e volta
- **WHEN** `Decrypt(Encrypt("olá, mundo"))` é executado com o mesmo par de chaves
- **THEN** o resultado é `"olá, mundo"`

#### Scenario: Cifragem não determinística
- **WHEN** o mesmo texto é cifrado duas vezes
- **THEN** os dois textos cifrados são diferentes

### Requirement: Preservação de conteúdo
O codec SHALL cifrar qualquer texto não nulo, inclusive composto apenas de espaços; somente a string vazia MAY ser retornada como string vazia sem cifragem, e entrada `null` MUST lançar `ArgumentNullException`.

#### Scenario: Texto só com espaços
- **WHEN** `Decrypt(Encrypt("   "))` é executado
- **THEN** o resultado é `"   "`

#### Scenario: String vazia
- **WHEN** `Encrypt("")` é executado
- **THEN** o resultado é `""`

### Requirement: Limite de tamanho explícito
`Encrypt` MUST lançar `ArgumentException` informando o tamanho máximo suportado quando o texto exceder a capacidade de um bloco RSA-OAEP para a chave em uso.

#### Scenario: Texto grande demais
- **WHEN** um texto de 600 bytes é cifrado com chave de 4096 bits
- **THEN** uma `ArgumentException` é lançada mencionando o limite de 446 bytes

### Requirement: Geração de par de chaves
O gerador de chaves SHALL produzir uma chave privada em PEM `ENCRYPTED PRIVATE KEY` protegida pela senha informada e a chave pública correspondente em PEM `PUBLIC KEY`, recusando tamanhos inferiores a 2048 bits.

#### Scenario: Chave gerada é utilizável
- **WHEN** um par é gerado com a senha `"s3nha"` e o codec é configurado com a chave privada e essa senha
- **THEN** o codec cifra e decifra textos com sucesso

#### Scenario: Tamanho insuficiente
- **WHEN** a geração é solicitada com 1024 bits
- **THEN** uma `ArgumentOutOfRangeException` é lançada

### Requirement: Formatos de chave aceitos
O codec SHALL aceitar a chave privada em PEM cifrado, PEM não cifrado ou Base64 de PKCS#8 cifrado (formato da versão 1.x).

#### Scenario: Chave no formato da versão 1.x
- **WHEN** o codec é configurado com o Base64 de uma chave PKCS#8 cifrada e sua senha
- **THEN** o codec cifra e decifra textos com sucesso

### Requirement: Configuração independente do ambiente de execução
O codec SHALL obter chaves e senha exclusivamente das opções/configuração recebidas, com o mesmo comportamento com ou sem depurador anexado; as variáveis `RSA_PRIVATE_KEY` e `RSA_PASSWORD` MUST ser usadas apenas quando a configuração não fornecer os valores.

#### Scenario: Mesma origem com e sem depurador
- **WHEN** a chave está definida em `Cryptography:RSAPrivateKey` e o processo roda sem depurador
- **THEN** o codec usa a chave da configuração

#### Scenario: Fallback para variável legada
- **WHEN** a configuração não define a chave e `RSA_PRIVATE_KEY` está definida
- **THEN** o codec usa o valor da variável de ambiente

### Requirement: Falha imediata para configuração inválida
A construção do codec MUST falhar com `CryptographicException` de mensagem descritiva quando não houver chave, a chave for ilegível ou a senha estiver incorreta, sem expor a chave ou a senha na mensagem.

#### Scenario: Chave ausente
- **WHEN** o codec é construído sem chave privada nem pública configuradas
- **THEN** uma exceção é lançada na construção informando que nenhuma chave foi configurada

#### Scenario: Senha incorreta
- **WHEN** o codec é construído com uma chave PEM cifrada e senha errada
- **THEN** uma `CryptographicException` é lançada na construção e a mensagem não contém a senha

### Requirement: Modo somente cifragem
Quando configurado apenas com a chave pública, o codec SHALL cifrar normalmente e MUST lançar `InvalidOperationException` ao tentar decifrar.

#### Scenario: Decifrar sem chave privada
- **WHEN** um codec com apenas chave pública chama `Decrypt`
- **THEN** uma `InvalidOperationException` é lançada

### Requirement: Verificação de texto cifrado
`TryDecrypt` SHALL retornar `true` e o texto original quando a entrada for um texto cifrado válido para a chave configurada, e `false` sem lançar exceção caso contrário.

#### Scenario: Texto não cifrado
- **WHEN** `TryDecrypt("não sou cifrado", out _)` é executado
- **THEN** o resultado é `false` e nenhuma exceção é lançada

### Requirement: Decifragem legada opcional
Com a opção de compatibilidade legada habilitada, `Decrypt` SHALL decifrar também textos cifrados com padding PKCS#1 v1.5; com a opção desabilitada (padrão), esses textos MUST ser rejeitados.

#### Scenario: Dado da versão 1.x com modo legado
- **WHEN** um texto cifrado pela versão 1.x é decifrado com a opção legada habilitada
- **THEN** o texto original é retornado

#### Scenario: Dado da versão 1.x sem modo legado
- **WHEN** um texto cifrado pela versão 1.x é decifrado com a configuração padrão
- **THEN** uma `CryptographicException` é lançada

### Requirement: Uso concorrente
Uma mesma instância do codec SHALL suportar chamadas concorrentes de cifragem e decifragem sem erros nem corrupção de resultados.

#### Scenario: Chamadas paralelas
- **WHEN** 1.000 operações de ida e volta são executadas em paralelo na mesma instância
- **THEN** todas retornam o texto original
