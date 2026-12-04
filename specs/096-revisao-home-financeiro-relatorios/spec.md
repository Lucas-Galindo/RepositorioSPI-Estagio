# Feature Specification: Revisão de Home, Financeiro e Relatórios

**Feature Branch**: `096-revisao-home-financeiro-relatorios`
**Created**: 2026-12-03
**Status**: Draft
**Specs relacionadas**: altera pontos das specs 015, 029, 033 e 071; segue o método das revisões 086 a 089.
**Input**: Card "[IA] Home, Financeiro e Relatórios (consultas)": conferir se os números batem contra uma base controlada.

## Método
Base `TESTE-` criada pela API (aulas e vencimentos em março de 2003, período sem dado real; totais "de hoje" comparados antes e depois), conta feita à mão, e leitura do código e das telas no Chrome.

**Conferiram:** recebido, pago, pendente, atrasado, saldo realizado e previsto (Home, Visão geral e Relatório financeiro), lançamentos do período, prazo médio de atraso, aulas por status e taxa de ocupação.

## Erros encontrados (reproduzidos)
| # | Erro | Evidência |
|---|---|---|
| E1 | Frequência acima de 100%: conta aula excluída e herda o contador inflado antigo | ficha: 200% (2 presenças em 1 aula); aluno real local: 18 guardadas, 7 válidas |
| E2 | "Alunos atendidos" conta quem faltou | 3 em vez de 2 |
| E3 | Inadimplência dividida também por contas que ainda não venceram | contraria o texto da tela |
| E4 | Pagamento sem aula aparece como "Atendimento particular" | 150 de alunos de turma como particular |
| E5 | "Recebido por aluno" soma alunos de mesmo nome numa linha | 130 em vez de 100 e 30 |
| E6 | Só com a data "até", Visão geral, Indicadores e período da agenda voltam zerados | indicadores 0, agenda 0/0/0 |
| E7 | No domingo, a agenda da semana da Home mostra a semana seguinte | domingo 06/12 mostra 07/12 a 13/12 |
| E8 | "Próxima aula" mostra aula cancelada ou já encerrada | aula cancelada de 00:10 como próxima |
| E9 | Visão geral e Relatório financeiro mostram o aviso de erro e os totais do filtro anterior | período invertido |
| E10 | Dashboards de Alunos e de Turmas com período invertido ficam vazios sem aviso | |
| E11 | Dashboard de Turmas conta turmas inativas como ativas | 7 contadas, 5 ativas |
| E12 | "Matéria com mais aulas frequentadas" conta falta, cancelada e agendada | aluno que só faltou aparece |
| E13 | Turmas e alunos por matéria contam aulas canceladas | leitura do código |
| E14 | Relatório de matérias (só API) conta aula cancelada como ministrada e faltoso como atendido | 3 aulas com 1 cancelada |

## Decisões do usuário (2026-12-03)
- Inadimplência: só sobre o que **já venceu**.
- "Atendido": só quem esteve **presente**.
- Excluir aula realizada **mantém** a conta gerada; só a frequência passa a ignorar a aula.
- Pagamento sem aula ligada vai para o grupo **"Sem aula vinculada"**.
- Frequência é **calculada pelas aulas**, sem alterar o número guardado.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Frequência e presença verdadeiras (Priority: P1)
1. **Given** um aluno com presença em uma aula realizada depois excluída, **Then** ficha, lista, relatório de alunos e histórico não a contam, e nenhum percentual passa de 100%.
2. **Given** um período, **Then** "Alunos atendidos" conta só quem teve presença confirmada em aula realizada.
3. **Given** o relatório de matérias, **Then** conta aulas realizadas e alunos presentes nelas.
4. **Given** o dashboard de alunos, **Then** a matéria principal considera só presenças em aulas realizadas.
5. **Given** o dashboard de turmas, **Then** aulas canceladas não contam por matéria, e o total é de turmas ativas.

### User Story 2 - Valores financeiros que significam o que dizem (Priority: P1)
1. **Given** contas vencidas e a vencer no período, **Then** a inadimplência é o vencido não pago sobre o total já vencido.
2. **Given** dois alunos (ou turmas) de mesmo nome, **Then** aparecem em linhas separadas e distinguíveis.
3. **Given** um pagamento sem aula ligada, **Then** aparece em "Sem aula vinculada"; aula individual continua em "Atendimento particular".

### User Story 3 - Período e erro (Priority: P1)
1. **Given** só a data "até", **Then** o período começa no dia 1º do mês dela (mesma regra da Home).
2. **Given** um erro na Visão geral ou no Relatório financeiro, **Then** os totais anteriores saem da tela e os filtros ficam.
3. **Given** período invertido nos dashboards de Alunos e Turmas, **Then** aparece a mensagem do servidor.

### User Story 4 - Home do dia (Priority: P2)
1. **Given** um domingo, **Then** a semana mostrada contém o próprio domingo.
2. **Given** o dia sem aula agendada por terminar, **Then** o cartão diz que não há aula restante.

### Edge Cases
- Período sem nenhuma conta vencida: inadimplência 0.
- Conta que vence hoje ainda não está vencida.
- Aula de reposição conta como presença se confirmada.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: A frequência exibida MUST ser a quantidade de presenças em aulas realizadas e não excluídas.
- **FR-002**: "Alunos atendidos" e os alunos atendidos por matéria MUST contar só presença confirmada em aula realizada; "aulas no período" por matéria MUST contar só realizadas.
- **FR-003**: A inadimplência MUST considerar no total apenas contas não canceladas, com vencimento no período e anterior a hoje.
- **FR-004**: O agrupamento por aluno e por turma MUST ser por registro, não por nome; homônimos MUST ser distinguíveis.
- **FR-005**: Pagamento sem aula ligada MUST ir para "Sem aula vinculada".
- **FR-006**: Visão geral, indicadores e período da agenda MUST resolver o período como a Home.
- **FR-007**: Com erro, as telas MUST NOT exibir totais de consulta anterior; os dashboards de Alunos e Turmas MUST mostrar a recusa do servidor.
- **FR-008**: A Home MUST mostrar a semana (segunda a domingo) que contém hoje, e como próxima aula apenas uma agendada que ainda não terminou.
- **FR-009**: O dashboard de Alunos MUST considerar só presenças; o de Turmas MUST ignorar canceladas e contar só turmas ativas.
- **FR-010 (MUST NOT)**: MUST NOT alterar dados existentes nem o banco; MUST NOT cancelar nem mudar contas ao excluir aula.
- **FR-011 (MUST NOT)**: MUST NOT mudar os totais que conferiram (recebido, pago, pendente, atrasado, saldos, lançamentos, prazo médio, aulas por status, ocupação); MUST NOT comparar as datas do período na tela para recusá-lo.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: A base controlada bate em todos os números.
- **SC-002**: Nenhum percentual de frequência acima de 100%.

## Assumptions
- O contador `alunos.frequencia` continua sendo gravado, mas deixa de ser exibido.

## Fora de escopo
Criar telas de relatório de agenda, matérias e histórico do aluno; atribuir pagamento de pacote à turma do pacote; ticket médio (segue o texto atual).
