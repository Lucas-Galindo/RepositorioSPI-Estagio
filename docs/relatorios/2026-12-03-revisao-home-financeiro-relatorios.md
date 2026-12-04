# Revisão de Home, Financeiro e Relatórios (spec 096) — 2026-12-03

## Como foi conferido
Base de teste criada pela API (aulas e vencimentos em março de 2003, período sem dado real), conta feita à mão, comparação dos totais antes e depois, leitura do código e telas no Chrome.

## O que já estava certo
Recebido, pago, pendente, atrasado, saldo realizado e previsto (Home, Visão geral, Relatório financeiro), lançamentos do período, prazo médio de atraso, aulas por status e taxa de ocupação.

## Erros encontrados e corrigidos
| # | Antes | Agora |
|---|---|---|
| 1 | Frequência passava de 100% (contava aula excluída e herdava um contador inflado antigo) | Contada pelas presenças em aulas realizadas e não excluídas |
| 2 | "Alunos atendidos" contava quem faltou | Só presentes |
| 3 | Inadimplência dividida também por contas a vencer | Só sobre o que já venceu |
| 4 | Pagamento sem aula aparecia como "Atendimento particular" | Grupo "Sem aula vinculada" |
| 5 | Alunos (ou turmas) de mesmo nome somados numa linha | Linhas separadas, com RA ou número da turma |
| 6 | Só com a data "até", Visão geral, Indicadores e período da agenda voltavam zerados | Período começa no dia 1º do mês dela |
| 7 | No domingo, a Home mostrava a semana seguinte | Mostra a semana que termina no domingo |
| 8 | "Próxima aula" mostrava aula cancelada ou já encerrada | Só aula agendada que ainda não terminou |
| 9 | Aviso de erro junto com os totais do filtro anterior | Totais saem da tela |
| 10 | Dashboards de Alunos e Turmas ficavam vazios com período invertido | Mostram a mensagem |
| 11 | Dashboard de Turmas contava turmas inativas | Só ativas |
| 12 | "Matéria mais frequentada" contava falta, cancelada e agendada | Só presenças |
| 13 | Painéis por matéria contavam aula cancelada | Não contam |
| 14 | Relatório de matérias (só API) contava cancelada como ministrada e faltoso como atendido | Só realizadas e presentes |

## Efeito nos dados
Nenhum dado foi alterado e não há migração. No banco local, a ficha do único aluno real passa a mostrar **7** presenças (o número guardado continua 18). Ao excluir uma aula realizada, a conta gerada **continua**, como decidido.

## Verificação
- Testes unitários: 963/963.
- Base controlada na API real: 34/34 números.
- Chrome automatizado, claro e escuro: todas as conferências passaram (40 na rodada principal; as 2 do domingo falharam por erro do roteiro, que não considerou as maiúsculas da tela, e passaram ao serem refeitas).
- `tsc`, `eslint`, calendário e `build` sem erro. Dados `TESTE-` removidos e conferidos.

## Como testar no navegador
1. Ficha de um aluno: a frequência nunca passa de 100%.
2. Visão geral e Relatório financeiro: informar "de" 01/01/2026 e "até" 01/01/2025: aviso, sem totais.
3. Relatórios > Alunos e Turmas: mesmo período invertido: aviso.
4. Visão geral só com "até" 31/03/2026: mostra março.
5. Home: o cartão "Próxima aula" ignora canceladas e encerradas.

## Observado e não corrigido
- Não existem telas para os relatórios de agenda, matérias e histórico do aluno.
- Pacote de uma turma recebido sem aula ligada fica em "Sem aula vinculada".
- No dashboard de Alunos, o ticket médio soma o faturado também de inativos e divide pelos ativos (segue o texto atual da tela).
- Intervalo de horário invertido em Aulas ainda responde lista vazia.
