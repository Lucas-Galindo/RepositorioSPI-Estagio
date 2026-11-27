# Feature Specification: Correções de Contas a receber

**Feature Branch**: `088-revisao-contas-a-receber`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa as specs de contas a receber, 023 (anexo) e 082.
**Input**: Card [IA] Contas a receber em revisão; erros C1–C9 em `docs/relatorios/2026-11-26-revisao-contas-a-receber.md`.

## Clarifications

### Session 2026-11-26
- Q: Conta paga ou cancelada pode ser editada? → A: Travar valor e vencimento (e forma de pagamento e competência): só descrição, categoria e observações mudam; para corrigir o resto, voltar a conta para Pendente.
- Q: Aula que já está em outra conta pode ser cobrada de novo? → A: Recusar, dizendo qual aula (vale para contas não canceladas do aluno).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Anexo seguro (Priority: P1)

**Acceptance Scenarios**:
1. **Given** um arquivo aceito, **When** é aberto, **Then** é tratado pelo tipo do conteúdo (JPG, PNG ou PDF), nunca pelo que quem enviou declarou.
2. **Given** um nome de arquivo muito longo, **Then** o anexo é aceito com o nome encurtado.

### User Story 2 - Situação da conta correta (Priority: P1)

**Acceptance Scenarios**:
1. **Given** uma conta paga, **When** volta a pendente ou é cancelada, **Then** a data de pagamento é apagada.
2. **Given** uma conta, **Then** "Atrasado" não pode ser escolhido: é calculado pelo vencimento.
3. **Given** uma conta que vence hoje, **Then** não aparece atrasada em nenhum horário do dia.

### User Story 3 - Registro e edição sem erro (Priority: P2)

**Acceptance Scenarios**:
1. **Given** aula de outro aluno, **Then** é recusada.
2. **Given** a mesma aula repetida, **Then** é recusada ou considerada uma vez, e nunca sobra conta pela metade.
3. **Given** valor acima de 99.999.999,99, **Then** 400 com a explicação.
4. **Given** descrição ou observações apagadas na edição, **Then** ficam vazias.

### User Story 4 - Conta paga ou cancelada protegida (Priority: P2)

**Acceptance Scenarios**:
1. **Given** conta paga ou cancelada, **When** mudam valor, vencimento, forma de pagamento ou competência, **Then** é recusado com a explicação e nada muda.
2. **Given** a mesma conta, **When** mudam só descrição, categoria ou observações (o formulário reenvia o resto igual), **Then** salva.
3. **Given** a conta de volta a Pendente, **Then** tudo pode ser editado.

### Edge Cases

- Conta antiga gravada como "Atrasado" continua sendo mostrada como atrasada e entra no filtro.
- Anexo já gravado com tipo errado é servido pelo tipo do conteúdo.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: O tipo do anexo MUST vir do conteúdo do arquivo (ao gravar e ao entregar), em contas a receber e a pagar.
- **FR-002**: O nome do anexo MUST caber no limite, sem recusar o arquivo.
- **FR-003**: Sair de "Pago" MUST apagar a data de pagamento.
- **FR-004**: "Atrasado" MUST NOT ser escolhível; o filtro MUST incluir o que estiver vencido e não pago.
- **FR-005**: "Hoje" MUST ser o dia do relógio do sistema.
- **FR-006**: Aulas da conta MUST ser do aluno da conta, sem repetição, e o registro MUST ser tudo ou nada.
- **FR-007**: Aula já ligada a uma conta não cancelada do aluno MUST ser recusada, informando qual aula.
- **FR-008**: Valor acima do limite MUST ser recusado com 400.
- **FR-009**: Texto enviado vazio MUST apagar; não enviado MUST manter.
- **FR-010**: Em conta paga ou cancelada, mudança de valor, vencimento, forma de pagamento ou competência MUST ser recusada.
- **FR-011 (MUST NOT)**: MUST NOT apagar fisicamente contas nem anexos, alterar contas já gravadas nem duplicar regra no frontend.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: `PagamentosRevisaoTests` passa.
- **SC-002**: Bateria sistemática e testes unitários verdes.

## Assumptions
- Contas a pagar recebe aqui só a correção do anexo (código compartilhado); o resto fica no card dela.
