# Feature Specification: Limite de textos em contas a receber e a pagar

**Feature Branch**: `082-textos-longos-contas`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa specs das contas a receber e a pagar já existentes (só acrescenta limites).
**Input**: Card de Backlog "Bug: textos longos demais em contas a receber e contas a pagar dão 500" (bateria de validação sistemática).

## User Scenarios & Testing

### User Story 1 - Mensagem clara para texto longo demais (Priority: P1)

A professora que cola um texto grande na descrição, no favorecido ou nas observações de uma conta recebe uma mensagem citando o campo e o limite, e nada é gravado.

**Why this priority**: hoje vê "Erro inesperado" (500).

**Independent Test**: registrar e editar conta a receber e a pagar com descrição de 256, favorecido de 151 e observações de 2001 caracteres: 400; nos limites: aceito.

**Acceptance Scenarios**:
1. **Given** descrição acima de 255, **When** registra ou edita (receber ou pagar), **Then** 400 "O campo Descricao deve ter no maximo 255 caracteres."
2. **Given** favorecido acima de 150, **Then** 400 citando Favorecido.
3. **Given** observações acima de 2000, **Then** 400 citando Observacoes.

## Requirements
- **FR-001**: Registro e edição de conta a receber MUST recusar (400) descrição > 255 e observações > 2000.
- **FR-002**: Registro e edição de conta a pagar MUST recusar (400) descrição > 255, favorecido > 150 e observações > 2000.
- **FR-003**: A mensagem MUST citar o campo e o limite; a de descrição obrigatória continua só para descrição vazia.
- **FR-004 (MUST NOT)**: MUST NOT mudar banco, frontend, serviços, regras de valor, status, ids ou vencimento, nem cortar o texto silenciosamente.

## Success Criteria
- **SC-001**: `Textos_longos_demais_recebem_400` e `Favorecido_e_observacoes_longos_demais_recebem_400` passam.
- **SC-002**: As baterias de contas a receber e a pagar passam inteiras; `dotnet test` verde.

## Assumptions
- 255 e 150 são o tamanho das colunas. **2000 para observações é escolha desta spec** (a coluna é `TEXT`; o limite evita textos gigantes). Ajustável numa constante se a professora precisar de mais.
- Textos já gravados maiores que o limite só são barrados se reenviados na edição.

## Fora de escopo
Contador/`maxLength` no frontend.
