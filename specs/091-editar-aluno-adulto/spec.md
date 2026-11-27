# Feature Specification: Editar aluno adulto sem exigir responsável

**Feature Branch**: `091-editar-aluno-adulto`
**Created**: 2026-11-27
**Status**: Draft
**Specs relacionadas**: complementa 003 (alunos) e a de endereço do aluno e do responsável.
**Input**: Defeito achado na validação de tela do card "[Frontend] Alunos".

## Contexto

Não existe campo gravado "é menor de idade": ao editar, a tela deduz pelos dados do responsável. Quando o responsável usa "o mesmo endereço", o servidor devolve o endereço **do aluno** nos campos do responsável, e a tela conclui que há responsável. Resultado: todo aluno adulto com endereço abre como menor e passa a exigir telefone e e-mail de um responsável.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Editar um aluno adulto (Priority: P1)

**Why this priority**: é uma tarefa diária e hoje trava.
**Independent Test**: cadastrar um adulto com endereço, abrir a edição, mudar o nome e salvar.

**Acceptance Scenarios**:
1. **Given** um aluno adulto com endereço, **When** a professora abre a edição, **Then** "Aluno é menor de idade" vem desmarcado e salva sem pedir responsável.
2. **Given** um menor com o mesmo endereço, **Then** abre marcado, com telefone e e-mail do responsável preenchidos.
3. **Given** um menor com endereço do responsável diferente, **Then** abre marcado, "mesmo endereço" desmarcado e o endereço do responsável preenchido.
4. **Given** o menor da cena 2 ou 3, **When** salva sem mudar nada, **Then** os dados do responsável continuam iguais.

### Edge Cases

- Aluno adulto com telefone ou e-mail de responsável preenchidos (contato opcional) continua abrindo como menor: não há como distinguir sem gravar o indicador.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: Os campos de endereço do responsável MUST ser considerados indício de responsável só quando o endereço dele não é o mesmo do aluno.
- **FR-002**: Telefone ou e-mail do responsável preenchidos MUST continuar indicando responsável.
- **FR-003 (MUST NOT)**: MUST NOT mudar o servidor, o contrato, o banco, as regras de obrigatoriedade nem o cadastro de aluno novo; MUST NOT alterar dados gravados.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: Um aluno adulto é editado e salvo sem preencher nem desmarcar nada relativo a responsável.

## Assumptions
- Gravar o indicador "menor de idade" resolveria a dedução de vez, mas exige mudança no banco; fica fora desta correção.
