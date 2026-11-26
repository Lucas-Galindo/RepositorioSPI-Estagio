# Feature Specification: Recusar período invertido nas consultas

**Feature Branch**: `083-periodo-invertido`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa specs do dashboard (071) e dos relatórios (só acrescenta a recusa).
**Input**: Card de Backlog "Bug: período invertido aceito nas consultas da Home/Financeiro/Relatórios".

## User Scenarios & Testing

### User Story 1 - Aviso em vez de resultado vazio enganoso (Priority: P1)

Se a data final é anterior à inicial, a consulta é recusada com a explicação, em vez de responder zeros que parecem "não houve nada".

**Independent Test**: Home, Financeiro e cada relatório com período, com fim anterior ao início → 400; início igual ao fim → funciona; só uma das datas → como hoje.

**Acceptance Scenarios**:
1. **Given** fim < início, **Then** 400 "A data final do periodo nao pode ser anterior a data inicial."
2. **Given** início = fim, **Then** 200.
3. **Given** só uma das datas (ou nenhuma), **Then** o comportamento atual não muda.

## Requirements
- **FR-001**: Home, visão geral do Financeiro e todos os relatórios com período MUST recusar com 400 quando as duas datas vêm e a final é anterior à inicial.
- **FR-002**: A mensagem MUST ser a mesma em todas as consultas.
- **FR-003 (MUST NOT)**: MUST NOT mudar os padrões quando só uma data (ou nenhuma) é informada, os cálculos, os serviços, o banco ou o frontend; MUST NOT trocar as datas automaticamente.

## Success Criteria
- **SC-001**: `Periodo_invertido_deveria_receber_400` passa nas 6 rotas.
- **SC-002**: `ConsultasTests` inteira e `dotnet test` verdes.

## Assumptions
- Só os três grupos citados no card. As listas (Aulas, contas a receber e a pagar) também filtram por datas e ficam como estão.
- Com uma data só, os padrões atuais podem formar um período vazio; isso não muda.

## Fora de escopo
Mudança nas telas (a Home mostra "—" e as demais mostram o erro de carregamento que já existe).
