# Feature Specification: Faixas de erro visíveis nas telas internas

**Feature Branch**: `094-faixas-de-erro-estilo`
**Created**: 2026-12-03
**Status**: Draft
**Specs relacionadas**: observado na validação da 093; usa os tokens de tema da 057.
**Input**: "Corrija as faixas de erro sem estilo".

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Perceber o erro (Priority: P1)

Nas telas internas, a professora (e o Admin) reconhece de imediato uma mensagem de erro ou alerta: faixa com fundo e cor de erro, ícone ao lado do texto, como já acontece na tela de login.

**Independent Test**: provocar um erro em um formulário, em um pop-up e na prévia da repetição de aula.

**Acceptance Scenarios**:
1. **Given** uma tela interna, **When** surge um erro, **Then** ele aparece numa faixa com fundo e texto de erro, cantos arredondados e ícone alinhado ao texto.
2. **Given** uma mensagem longa, **Then** o texto quebra em linhas dentro da faixa e o ícone mantém o tamanho.
3. **Given** a oferta de anexar comprovante após salvar uma conta, **Then** continua com a sua cor de aviso (não a de erro), com o botão "Agora não" ao lado do texto.
4. **Given** os temas claro e escuro, **Then** a faixa é legível nos dois.

### User Story 2 - Login como antes (Priority: P1)

**Acceptance Scenarios**:
1. **Given** a tela de login e a de recuperação de senha, **Then** a faixa tem a mesma aparência de antes e continua escondida enquanto não há erro.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: Toda faixa de erro das telas internas MUST ter fundo, cor de texto, espaçamento e alinhamento do ícone.
- **FR-002**: As cores MUST vir dos tokens de tema, valendo em claro, escuro e nos modos de cores.
- **FR-003**: Os avisos que definem cor própria MUST conservá-la.
- **FR-004 (MUST NOT)**: MUST NOT mudar a aparência das faixas do login e da recuperação de senha.
- **FR-005 (MUST NOT)**: MUST NOT mudar textos, quando as faixas aparecem, componentes, servidor ou banco; MUST NOT introduzir cor fixa nem arquivo novo no frontend.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: Nenhuma faixa de erro aparece sem fundo nas telas internas.
- **SC-002**: Os valores de estilo da faixa do login são idênticos antes e depois.

## Assumptions
- A aparência de referência é a da faixa do login, já aprovada no protótipo.
