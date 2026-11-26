# Feature Specification: Validação de entrada do cadastro de aluno

**Feature Branch**: `081-validacao-entrada-aluno`
**Created**: 2026-11-19
**Status**: Draft
**Specs relacionadas**: complementa specs 003 (alunos) e 080.
**Input**: Card de Backlog "Bug: validação de entrada do cadastro de aluno (500 em vez de 400, CEP vazio e telefone aceitos)", achado pela bateria de validação sistemática.

## Contexto

A bateria automatizada encontrou entradas inválidas no cadastro e na edição de aluno que viram erro 500 do servidor ou são aceitas e gravadas: e-mail inválido (ou e-mail sem senha) derruba o servidor com 500; CEP vazio é aceito (no cadastro e na edição); telefone com letras e estado com mais de 2 letras são aceitos; campos de endereço e telefone maiores que a coluna do banco dão 500. Depende da spec 080 (cadastro atômico): hoje nenhuma falha deixa aluno pela metade; esta spec só faz o erro chegar à professora como mensagem clara (400).

## User Scenarios & Testing

### User Story 1 - Mensagem clara em vez de erro do servidor (Priority: P1)

A professora que digita um e-mail inválido, e-mail sem senha, ou um texto maior que o campo suporta recebe uma mensagem dizendo qual campo está errado, e nada é gravado.

**Why this priority**: hoje ela vê "Erro inesperado" sem saber o motivo.

**Independent Test**: cadastrar aluno com e-mail "nao-e-email"; com e-mail válido sem senha; com estado de 3 letras, número de 11 caracteres, telefone de 21, rua de 151, bairro/cidade de 101, complemento de 101 (mesmos limites para o endereço do responsável): sempre 400 com o nome do campo, nenhum aluno novo.

**Acceptance Scenarios**:
1. **Given** e-mail inválido, **When** cadastra, **Then** 400 "O campo Email deve conter um e-mail valido." (sem 500).
2. **Given** e-mail válido e senha vazia, **When** cadastra, **Then** 400 pedindo a senha.
3. **Given** um campo acima do limite da coluna, **When** cadastra ou edita, **Then** 400 citando o campo e o limite.

### User Story 2 - Formatos inválidos recusados (Priority: P1)

CEP vazio, telefone com letras e estado que não seja uma sigla de 2 letras são recusados no cadastro e na edição.

**Acceptance Scenarios**:
1. **Given** CEP vazio ("" ), **When** cadastra ou edita, **Then** 400 "O campo CEP e obrigatorio."
2. **Given** telefone "telefone-abc" (aluno ou responsável), **Then** 400 (aceita dígitos, espaço, +, -, parênteses).
3. **Given** estado "Sao Paulo", **Then** 400 (só 2 letras; vazio continua permitido).

## Requirements

### Functional Requirements
- **FR-001**: Cadastro e edição de aluno MUST responder 400 (nunca 500) para e-mail inválido, e-mail do responsável inválido e e-mail informado sem senha no cadastro.
- **FR-002**: MUST recusar com 400 texto acima do limite da coluna: telefones 20; número 10; rua 150; complemento 100; bairro 100; cidade 100; estado 2; e-mails 150; os mesmos limites no endereço do responsável.
- **FR-003**: CEP informado vazio (cadastro e edição) MUST ser recusado; CEP e CEP do responsável continuam exatamente 8 dígitos.
- **FR-004**: Telefones informados MUST conter só dígitos, espaço, `+`, `-`, `(` e `)`; vazio/nulo continua permitido onde já era.
- **FR-005**: Estado informado MUST ter exatamente 2 letras; vazio/nulo continua permitido.
- **FR-006**: Recusa MUST ocorrer antes de qualquer gravação (nenhum aluno, RA ou matrícula criados).
- **FR-009**: Menor de idade sem e-mail do responsável MUST ser recusado no cadastro (spec 003, US2); a regra existia e não disparava.
- **FR-007 (MUST NOT)**: MUST NOT mudar o formato das respostas de erro existentes, as regras de CPF, senha, nome, valor da aula, de quem é menor de idade (salvo o conserto do FR-009), o cadastro atômico (spec 080) nem o frontend; MUST NOT exigir endereço de aluno antigo que não o enviou na edição.
- **FR-008**: O texto de cada mensagem MUST citar o campo ("Telefone do aluno", "Estado", ...).

## Success Criteria
- **SC-001**: Os casos da bateria `AlunosTests` sobre estes temas passam (400 no lugar de 500/201/200).
- **SC-002**: Nenhum erro 500 por entrada de texto no cadastro/edição de aluno na bateria.
- **SC-003**: `dotnet test` continua verde e a tela de cadastro (campos já limitados a 8/2 caracteres) segue funcionando sem mudança.

## Assumptions
- Sem mudança de banco nem de frontend. Telefones antigos fora do formato só travam a edição se a professora reenviar o valor inválido (ela corrige o campo).
- Limites vêm das colunas atuais do banco (`01_tables.sql`/migração 13).

## Fora de escopo
Máscara/formatação de telefone no frontend; validação de CEP existente na base dos Correios.
