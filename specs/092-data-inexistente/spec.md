# Feature Specification: Data inexistente é avisada no próprio campo

**Feature Branch**: `092-data-inexistente`
**Created**: 2026-11-27
**Status**: Draft
**Specs relacionadas**: complementa 069 e 070 (campo de data e calendário).
**Input**: Card "Bug: data inexistente nos filtros mostra erro em inglês ou é ignorada".

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Saber que a data está errada (Priority: P1)

A professora que digita uma data que não existe vê o aviso junto do campo, em português, em vez de um erro em inglês ou de nada acontecer.

**Independent Test**: digitar 31/02/2026 e 99/99/2026 em um filtro e em um formulário.

**Acceptance Scenarios**:
1. **Given** um campo de data, **When** a professora completa uma data que não existe, **Then** aparece "Essa data não existe." junto do campo e nenhuma consulta é feita com ela.
2. **Given** uma data pela metade, **When** ela sai do campo, **Then** aparece "Data incompleta. Use dd/mm/aaaa.".
3. **Given** um formulário com data errada ou incompleta, **When** tenta salvar, **Then** não salva.
4. **Given** o aviso, **When** corrige, apaga o texto ou escolhe no calendário, **Then** o aviso some.
5. **Given** 29/02 em ano bissexto, **Then** é aceita; em ano comum, avisada.

### Edge Cases
- Enquanto ela ainda está digitando, não há aviso de "incompleta".
- Enquanto o texto está errado, o filtro anterior continua valendo; o aviso explica por quê.
- Anos fora de 1900 a 2100 (a faixa do calendário) são avisados como data inexistente.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: O campo de data MUST conferir se o dia existe no mês e no ano.
- **FR-002**: Data inexistente ou incompleta MUST ser avisada junto do campo, em português, e MUST NOT ser enviada ao servidor.
- **FR-003**: Formulário com campo nesse estado MUST NOT ser enviado.
- **FR-004**: O aviso MUST ser legível nos temas claro e escuro e MUST NOT deslocar a barra de filtros.
- **FR-005 (MUST NOT)**: MUST NOT mudar servidor, banco, o formato trocado com a API, o campo de mês ou o de horário, nem acrescentar biblioteca.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: Nenhuma data inexistente digitada resulta em mensagem em inglês ou em silêncio.

## Assumptions
- Conferir se a data existe é validação de formato do campo, como a máscara, não regra de negócio (princípio II).
- Os campos de mês e de horário têm comportamento parecido e ficam para outra correção.
