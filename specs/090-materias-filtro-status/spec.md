# Feature Specification: Filtro de status na lista de Matérias

**Feature Branch**: `090-materias-filtro-status`
**Created**: 2026-11-27
**Status**: Draft
**Specs relacionadas**: complementa 004 (matérias); mesmo padrão da 073 (filtro de status em Turmas).
**Input**: Card "[Frontend] Matérias": o checklist pede "filtro de inativas" e a lista só busca por nome.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver só as ativas ou só as inativas (Priority: P1)

A professora escolhe o status na lista de Matérias para achar o que precisa, em especial uma matéria excluída que quer reativar.

**Why this priority**: é o único item do card que a tela não atende.
**Independent Test**: com uma matéria ativa e uma excluída, alternar o filtro.

**Acceptance Scenarios**:
1. **Given** a lista aberta, **Then** o filtro está em "Status — todos" e mostra o mesmo de hoje.
2. **Given** "Inativo", **Then** só as excluídas aparecem; com "Ativo", só as ativas.
3. **Given** status e busca por nome juntos, **Then** os dois valem.
4. **Given** algum filtro aplicado, **Then** "Limpar filtros" volta ao padrão.
5. **Given** nenhum resultado com filtro, **Then** a mensagem não manda "cadastrar a primeira matéria".

### Edge Cases

- Trocas rápidas de filtro: vale só a resposta da última escolha.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: A lista MUST ter o seletor "Status — todos / Ativo / Inativo" antes da busca por nome, no visual de Turmas.
- **FR-002**: O filtro MUST ser aplicado pelo servidor; a tela MUST NOT filtrar, reordenar nem contar por conta própria.
- **FR-003**: O filtro MUST combinar com a busca por nome; "Limpar filtros" MUST aparecer só com filtro aplicado.
- **FR-004**: Sem resultado e com filtro aplicado, a mensagem MUST falar dos filtros.
- **FR-005 (MUST NOT)**: MUST NOT mudar servidor, contratos, banco ou `package.json`, criar arquivo no frontend nem alterar o resultado sem filtro.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: A professora encontra uma matéria excluída com uma única escolha.

## Assumptions
- Padrão "todos", como hoje e como em Turmas.
