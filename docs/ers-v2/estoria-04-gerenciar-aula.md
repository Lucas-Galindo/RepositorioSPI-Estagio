# Estória 4: Gerenciar Aula


**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** implementada (filtro por aluno só na API)

COMO professora, quero gerenciar as aulas cadastradas (listar, buscar, cadastrar, alterar e excluir), para manter o controle de todas as sessões previstas ou realizadas com meus alunos ou turmas.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Professora acessa "Aulas" e clica em "Nova aula".
2. Seleciona a Matéria (obrigatório) e informa a Turma ou, quando não vinculada a turma, o Aluno da aula individual: os dois são mutuamente exclusivos e um deles é obrigatório. Ao escolher uma turma que tem matéria, a matéria da aula é pré-selecionada se a professora ainda não escolheu uma; a troca é livre e o servidor não exige que coincidam. <!-- spec 005 FR-001; spec 075 FR-006, FR-007 -->
3. Informa Descrição (opcional), Data de Início, Hora de Início e Hora de Fim.
4. O sistema valida que a Hora de Fim é posterior à Hora de Início; horário invertido ou igual é recusado. <!-- spec 005 FR-003; spec 097 -->
5. O sistema valida se há conflito de horário com outras aulas ativas e não canceladas da professora no mesmo dia (mesma validação usada na Agenda — Estória 10). <!-- spec 005 FR-004 -->
6. O sistema salva a aula com Status = "Agendada" e associa automaticamente o Professor (professora autenticada). Toda aula nasce "Agendada", inclusive com data passada; a presença não é lançada na criação. Se a aula é de turma, os alunos ativos da turma no momento são associados à aula. <!-- spec 005 FR-002, FR-005; spec 064 -->

**Fluxo alternativo — Repetir a aula (série semanal):** <!-- spec 077, 093 -->

6a. Ao criar (e só ao criar), a professora marca "Repetir esta aula toda semana", escolhe os dias da semana (cada um com seu horário de início e fim) e o término por número de aulas ou por data final.
6b. O servidor calcula as datas e a tela mostra uma prévia (data, dia da semana, horário, conflito e total). A série começa hoje ou depois e tem no máximo 60 aulas.
6c. Se qualquer data conflitar, a série inteira é recusada, com as datas em conflito, e nenhuma aula é criada; a criação é atômica. Cada aula da série é uma aula comum, sem vínculo com as outras.

**Fluxo de Listagem/Busca:**

7. Professora acessa "Aulas" e visualiza a lista (Data, Horário, Matéria, Turma/Aluno, Status), podendo filtrar por Status, Turma, Matéria, Data (de/até) e Horário de início (de/até); "Limpar filtros" aparece quando há filtro. Os filtros são aplicados pelo servidor. <!-- specs 074 e 079; código: aulas/page.tsx -->
   - **Filtro por Aluno:** existe só na API (`GET /api/aulas?alunoId=`), não na tela. <!-- spec 005 FR-007 -->

**Fluxo de Alteração:**

8. Professora seleciona uma aula e edita Descrição, Matéria, Data, horários ou Turma, salvando as alterações (repetindo as validações de horário de fim e conflito de agenda). Em aula "Realizada", só a Descrição pode ser alterada. <!-- spec 005 FR-006; spec 055 FR-008, FR-009 (US2 continua valendo) -->

**Fluxo de Exclusão (lógica):** <!-- lacuna da v1.4: o título prometia "excluir", mas a estória não tinha o fluxo -->

9. Nos detalhes da aula, a professora seleciona "Excluir"; o sistema faz a exclusão lógica da aula, sem restringir pelo status atual. <!-- spec 005 FR-008 -->

**Link da aula (opcional):** nos detalhes de uma aula ativa, não cancelada e que ainda não terminou, a professora pode informar, trocar ou remover um link (`http://` ou `https://`, até 500 caracteres). O link fica só na memória do servidor (perde-se se o sistema reiniciar), expira no fim da aula e segue no e-mail do lembrete da turma. <!-- spec 067 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aula, Materia, Turma, Professor, AulaAluno, Aluno, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula, materias, turma, professor, aula_aluno, alunos.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Aulas (lista com filtros)]

[SUBSTITUIR POR PRINT ATUAL: Nova aula (com "Repetir esta aula toda semana")]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula]
