# Feature Specification: Home explica o período inválido sem perder o filtro

**Feature Branch**: `085-mensagens-periodo-e-limites`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa 083 (recusa de período invertido) e 071 (filtro de período da Home).
**Input**: Card "Telas: explicar período invertido e mostrar os limites de texto".

## Contexto (verificado no código em 2026-11-26)

- Na Home, quando a consulta é recusada, o painel é esvaziado e **o bloco que contém os próprios campos de período some**. A professora não vê o motivo nem consegue corrigir a data sem recarregar a página. Antes da spec 083 a consulta respondia zeros e o filtro continuava na tela: é uma **regressão** dela (ainda não publicada).
- Financeiro e os relatórios que consultam o servidor por período **já** mostram a mensagem da API.
- Os quatro formulários de conta (novo e editar, a receber e a pagar) **já** mostram a mensagem da API ao salvar, inclusive a dos limites de texto (spec 082). A segunda metade do card não precisa de mudança.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Corrigir o período sem perder a tela (Priority: P1)

A professora que escolhe na Home uma data final anterior à inicial vê o motivo e continua com os campos na tela para corrigir.

**Why this priority**: hoje o filtro desaparece.

**Independent Test**: na Home, preencher início posterior ao fim; ver a mensagem e os dois campos; corrigir uma data e ver o painel voltar.

**Acceptance Scenarios**:

1. **Given** a Home carregada, **When** o período fica invertido, **Then** aparece "A data final do periodo nao pode ser anterior a data inicial." e os filtros de aluno e de período continuam visíveis com os valores digitados.
2. **Given** a mensagem na tela, **When** a professora corrige a data, **Then** a mensagem some e os números e pacotes voltam.
3. **Given** um período inválido, **Then** os cartões do topo mostram "—" (nunca números de um período anterior como se fossem do atual).

### Edge Cases

- Falha que não é de período (servidor fora do ar): a mensagem da falha aparece no mesmo lugar e os filtros continuam.
- Respostas fora de ordem: só vale a da última combinação de filtros (como hoje).

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Quando a consulta do painel da Home falhar, a tela MUST manter visíveis os filtros de aluno e período, com os valores escolhidos.
- **FR-002**: A tela MUST mostrar a mensagem devolvida pelo servidor junto aos filtros, e removê-la quando uma consulta seguinte der certo.
- **FR-003 (MUST NOT)**: A tela MUST NOT comparar datas nem repetir limites ou regras do servidor.
- **FR-004 (MUST NOT)**: MUST NOT exibir dados de um período anterior como se fossem do período recusado.
- **FR-005 (MUST NOT)**: MUST NOT mudar a agenda da semana, outras telas, o servidor ou o banco; MUST NOT criar componente ou tela nova.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% das tentativas com período invertido na Home, a professora corrige a data sem recarregar a página.
- **SC-002**: A mensagem exibida é a mesma do servidor.

## Assumptions

- Contador ou limite de caracteres nos campos fica de fora: duplicaria regra do servidor (constituição, princípio II) e a mensagem já aparece ao salvar.
- Os relatórios de Alunos e Turmas e o de Pagamentos filtram datas sem passar pelas consultas da 083: ficam no card "Listas de Aulas e de contas: verificar período invertido".
