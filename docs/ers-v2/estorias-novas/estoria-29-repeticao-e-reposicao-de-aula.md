# Estória 29: Repetir Aulas e Repor Aula de Aluno


**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero criar de uma vez uma série semanal de aulas e acrescentar a uma aula da turma um aluno de fora da turma (reposição), para não repetir o mesmo cadastro e atender quem precisa repor uma aula.

## Especificação do Requisito

**Fluxo de Repetição (série semanal):**

1. Ao cadastrar uma nova aula, na tela completa ou no agendamento rápido da Agenda, a professora marca "Repetir esta aula toda semana". A opção não existe na edição de uma aula. <!-- spec 077 FR-001 -->
2. Informa a data inicial, os dias da semana (cada um com seu horário de início e de fim) e o término, por número de aulas ou por data final (um ou outro). <!-- spec 077 FR-002 -->
3. O servidor calcula as datas, e a tela mostra uma prévia com cada data, o dia da semana, o horário, se há conflito e o total. A série começa hoje ou depois e tem no máximo 60 aulas. A tela não calcula datas, não detecta conflitos nem conta aulas. <!-- spec 077 FR-003, FR-004, FR-010 -->
4. Se qualquer data conflitar com outra aula ativa da professora, a série inteira é recusada, com as datas em conflito, e nenhuma aula é criada. A criação é atômica: ou todas as aulas (com seus alunos) são criadas, ou nenhuma. <!-- spec 077 FR-005, FR-006 -->
5. Cada aula criada é uma aula comum, "Agendada", com os alunos ativos da turma na hora (ou o aluno da aula individual), e os lembretes da turma são recalculados. Não há vínculo entre as aulas da série: editar e cancelar continuam aula por aula. <!-- spec 077 FR-007 -->
6. Se faltar data inicial, dia ou horário, o servidor recusa com mensagem em português que diz o que falta, e a prévia mostra todas as faltas; a tela não inventa valores (um dia vazio não vira domingo). <!-- spec 093 FR-001 a FR-004 -->

**Fluxo de Reposição:**

7. Nos detalhes de uma aula de turma ainda agendada, a professora acrescenta um aluno de fora da turma. O aluno de reposição aparece na chamada numa seção separada, "Outros alunos", tem direito a presença e falta e entra nas regras de cobrança (Estória 23). <!-- spec 056; spec 063 FR-011, FR-012 -->
8. Só os alunos acrescentados por reposição podem ser removidos individualmente da aula; remover um aluno matriculado na turma é recusado. <!-- spec 056 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aula, AulaAluno, Aluno, Turma, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula, aula_aluno, alunos, turma.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Nova aula com "Repetir esta aula toda semana" e a prévia da série]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula com reposição ("Outros alunos")]
