# Feature Specification: Recusar período invertido nas listas

**Feature Branch**: `095-periodo-invertido-listas`
**Created**: 2026-12-03
**Status**: Draft
**Specs relacionadas**: estende a 083 (mesma recusa e mesma mensagem) às listas; complementa a 074 (filtros de Aulas).
**Input**: Card de Backlog "Listas de Aulas e de contas: verificar período invertido".

## Situação encontrada (reproduzida)
Aulas, Contas a receber e Contas a pagar respondem lista vazia quando a data final é anterior à inicial. Os relatórios com período já recusam (083). Nas três telas, quando uma consulta falha, os totais e a contagem continuam mostrando o resultado do filtro anterior.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Saber que o período está invertido (Priority: P1)

Ao filtrar uma das três listas com a data final antes da inicial, a professora lê a explicação, em vez de "nenhum registro".

**Independent Test**: em cada lista, informar um período invertido.

**Acceptance Scenarios**:
1. **Given** fim anterior ao início, **Then** a tela mostra "A data final do periodo nao pode ser anterior a data inicial." e os filtros continuam disponíveis.
2. **Given** a mensagem, **When** corrige uma data ou limpa os filtros, **Then** a lista volta.
3. **Given** início igual ao fim, só uma das datas ou nenhuma, **Then** o resultado é o mesmo de hoje.

### User Story 2 - Não ver total de outro filtro (Priority: P1)

**Acceptance Scenarios**:
1. **Given** uma consulta que falhou, **Then** os totais mostram "—" e a contagem de registros não aparece.

### Edge Cases
- Enquanto troca as duas datas, o período pode ficar invertido por um momento: o aviso aparece e some quando a segunda data é ajustada.
- A Agenda, a Home e as demais telas que consultam aulas com período válido não mudam.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: As listas de aulas, contas a receber e contas a pagar MUST recusar com 400 quando as duas datas vêm e a final é anterior à inicial, com a mesma mensagem da 083.
- **FR-002 (MUST NOT)**: MUST NOT mudar o resultado quando só uma data (ou nenhuma) é informada ou quando o período é válido; MUST NOT trocar as datas automaticamente.
- **FR-003**: Nas três telas, enquanto houver erro, os totais MUST NOT exibir valores de uma consulta anterior e a contagem MUST NOT ser exibida.
- **FR-004 (MUST NOT)**: MUST NOT mudar banco, serviços, cálculos nem o filtro de horário; MUST NOT comparar as datas na tela (a recusa é do servidor).

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: As três listas respondem 400 a um período invertido.
- **SC-002**: Nenhuma consulta com período válido muda de resultado.

## Assumptions
- A decisão tomada na 083 (recusar, sem corrigir sozinho) vale também para as listas.
- O intervalo de horário invertido em Aulas tem o mesmo efeito, mas é outro filtro e fica fora.
