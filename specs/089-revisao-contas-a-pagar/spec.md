# Feature Specification: Correções de Contas a pagar

**Feature Branch**: `089-revisao-contas-a-pagar`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa as specs de contas a pagar, 082 e 088 (mesmas regras do lado a receber).
**Input**: Card [IA] Contas a pagar em revisão; erros P1–P5 em `docs/relatorios/2026-11-26-revisao-contas-a-pagar.md`.

## Clarifications

### Session 2026-11-26
- Q: Vale a mesma trava de contas a receber? → A: Sim: conta paga ou cancelada não muda valor, vencimento, forma de pagamento nem competência.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Situação da conta correta (Priority: P1)

**Acceptance Scenarios**:
1. **Given** uma conta paga, **When** volta a pendente ou é cancelada, **Then** a data de pagamento é apagada.
2. **Given** uma conta, **Then** "Atrasado" não pode ser escolhido; o filtro mostra as vencidas não pagas.

### User Story 2 - Edição fiel (Priority: P2)

**Acceptance Scenarios**:
1. **Given** favorecido ou observações apagados, **Then** ficam vazios.
2. **Given** valor acima de 99.999.999,99, **Then** 400 com a explicação.

### User Story 3 - Conta paga ou cancelada (Priority: P2)

**Acceptance Scenarios**:
1. **Given** conta paga ou cancelada, **When** mudam valor, vencimento, forma de pagamento ou competência, **Then** é recusado e nada muda.
2. **Given** a mesma conta, **When** mudam só descrição, categoria, favorecido ou observações, **Then** salva.

### Edge Cases

- Conta antiga gravada como "Atrasado" continua aparecendo como atrasada e no filtro.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: Sair de "Pago" MUST apagar a data de pagamento.
- **FR-002**: "Atrasado" MUST NOT ser escolhível; o filtro MUST usar a situação calculada.
- **FR-003**: Texto enviado vazio MUST apagar; não enviado MUST manter. A descrição continua obrigatória.
- **FR-004**: Valor acima do limite MUST ser recusado com 400.
- **FR-005**: Conta paga ou cancelada MUST recusar mudança de valor, vencimento, forma de pagamento ou competência, com a mesma regra de contas a receber.
- **FR-006 (MUST NOT)**: MUST NOT apagar fisicamente nada, alterar contas já gravadas nem duplicar regra no frontend.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: `ContasPagarRevisaoTests` passa.
- **SC-002**: Bateria sistemática e testes unitários verdes.

## Assumptions
- Anexo e data de "hoje" já foram corrigidos pela spec 088.
