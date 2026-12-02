# Feature Specification: Prévia da repetição diz em português o que falta

**Feature Branch**: `093-previa-serie-campos-em-branco`
**Created**: 2026-12-02
**Status**: Draft
**Specs relacionadas**: corrige a 077 (recorrência de aulas).
**Input**: Card "Bug: prévia da repetição de aula mostra erro em inglês quando falta dia ou horário".

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Saber o que falta para ver a prévia (Priority: P1)

A professora que pede a prévia sem preencher tudo lê, em português, o que falta preencher.

**Independent Test**: em "Nova aula", marcar a repetição e clicar em "Ver prévia" sem preencher dia e horários.

**Acceptance Scenarios**:
1. **Given** uma linha sem dia, sem horário de início ou sem horário de fim, **When** pede a prévia, **Then** lê que precisa preencher o dia e os horários de cada linha.
2. **Given** o campo "A partir de" vazio, **Then** lê que precisa informar essa data.
3. **Given** o término vazio (número de aulas ou data final), **Then** lê que precisa informar um dos dois.
4. **Given** matéria ou aluno não escolhidos, **Then** lê, sem nome interno de campo, o que escolher.
5. **Given** várias coisas faltando, **Then** lê todas de uma vez.

### User Story 2 - A prévia nunca assume o que não foi escolhido (Priority: P1)

**Independent Test**: preencher os horários, deixar o dia sem escolher e pedir a prévia.

**Acceptance Scenarios**:
1. **Given** horários preenchidos e dia não escolhido, **When** pede a prévia, **Then** nenhuma data é mostrada e a falta do dia é avisada (hoje a tela assume domingo).

### Edge Cases
- Domingo escolhido de propósito continua valendo.
- Com várias linhas, basta uma incompleta para o aviso; ele aparece uma vez só.
- Com tudo preenchido, prévia e criação continuam como na 077.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: Pedido de série com data inicial, dia, horário de início ou horário de fim ausente MUST ser recusado pelo servidor com mensagem em português que diga o que falta.
- **FR-002 (MUST NOT)**: A tela MUST NOT inventar valor para campo da série ou de aluno não preenchido (dia vazio não vira domingo; aluno ou número de aulas vazio não vira zero). A matéria continua indo como 0, que o servidor já trata como "não escolhida".
- **FR-003**: A prévia MUST mostrar todas as faltas devolvidas, não só a primeira.
- **FR-004**: As mensagens de matéria e de aluno não escolhidos MUST NOT citar nome interno de campo.
- **FR-005 (MUST NOT)**: MUST NOT mudar o banco, o cálculo das datas, o limite de 60 nem a regra de conflito; MUST NOT criar validação de regra de negócio na tela.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: Nenhuma combinação de campos em branco na repetição resulta em mensagem em inglês.
- **SC-002**: Nenhuma prévia é calculada com um dia que a professora não escolheu.

## Assumptions
- As mensagens do servidor seguem o padrão já usado nas demais (sem acentos).
- Corpo de pedido malformado que a tela não produz (ex.: texto onde vai número) continua com a resposta padrão em inglês; tratar isso para a API inteira é outro assunto.
