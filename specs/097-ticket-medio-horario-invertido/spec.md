# Feature Specification: Ticket médio e horário invertido

**Feature Branch**: `097-ticket-medio-horario-invertido`
**Created**: 2026-12-03
**Status**: Draft
**Specs relacionadas**: fecha dois itens "não corrigidos" das specs 095 e 096; complementa a 074 (filtros de Aulas).
**Input**: "Você consegue corrigir o que não foi?"

## Decisões do usuário (2026-12-03)
- Ticket médio: total recebido no período dividido pela quantidade de **alunos que pagaram** algo nele, ativos ou não.
- Telas de relatório de agenda, matérias e histórico do aluno: **não criar agora**; ficam em Projetos Futuros.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ticket médio que não distorce (Priority: P1)
1. **Given** um aluno ativo que pagou 100, um inativo que pagou 60 e dois ativos que não pagaram, **Then** o ticket médio é 80.
2. **Given** ninguém pagou nos filtros, **Then** o ticket é zero.

### User Story 2 - Saber que o horário está invertido (Priority: P1)
1. **Given** em Aulas o horário "até" anterior ao "de", **Then** aparece a explicação, com os filtros na tela.
2. **Given** horários iguais, um só ou nenhum, **Then** nada muda.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: O ticket médio MUST ser o total recebido dos alunos filtrados dividido pelos alunos distintos que pagaram, e a explicação da tela MUST dizer isso.
- **FR-002**: A lista de aulas MUST recusar com 400 e mensagem quando o horário final é anterior ao inicial.
- **FR-003 (MUST NOT)**: MUST NOT mudar o resultado com horários válidos ou incompletos, nem comparar os horários na tela.
- **FR-004 (MUST NOT)**: MUST NOT mudar banco, outros indicadores nem criar tela.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: Os dois casos conferem na base controlada.

## Assumptions
- Como no período (095), enquanto se trocam os dois horários o aviso pode aparecer por um momento.
