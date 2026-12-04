# Ticket médio e horário invertido (spec 097) — 2026-12-03

## Corrigido
| Onde | Antes | Agora |
|---|---|---|
| Relatórios > Dashboard de Alunos, ticket médio | somava o pago por todos, inclusive inativos, e dividia pelos ativos (base de teste: R$ 53,33) | total recebido dividido pelos alunos que pagaram (R$ 80,00), com "N alunos pagaram no período" |
| Aulas, horário "de 18:00 até 08:00" | lista vazia | "O horario final nao pode ser anterior ao horario inicial." |

Horários iguais, só um ou nenhum: sem mudança. Banco inalterado.

## Não criado, por decisão
Telas de relatório de agenda, matérias e histórico do aluno: card criado em "Projetos Futuros".

## Verificação
Testes unitários 965/965; os dois problemas reproduzidos antes e conferidos depois na API e no Chrome (claro e escuro), 14/14; `tsc`, `eslint` e `build` sem erro; dados `TESTE-` removidos e conferidos.

## Como testar no navegador
1. Aulas: preencher horário 18:00 a 08:00: aviso; corrigir ou limpar: a lista volta.
2. Relatórios > Alunos: o cartão "Ticket médio" informa quantos alunos pagaram.
