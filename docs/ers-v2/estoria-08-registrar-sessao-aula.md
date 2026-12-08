# Estória 8: Registrar Sessão de Aula


**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA · **Situação:** implementada

COMO professora, quero registrar a realização de uma sessão de aula (presença dos alunos), para manter atualizada a frequência de cada aluno.

## Especificação do Requisito

**Fluxo Básico**

1. A professora abre os detalhes de uma aula com Status = "Agendada" que já começou. A chamada é feita só nos detalhes da aula (não na Agenda nem no formulário de criação) e só é liberada quando o horário atual for maior ou igual a data + horário de início da aula, comparados juntos. Antes disso, a tela mostra "A chamada ficará disponível a partir das HH:MM de DD/MM/AAAA." e o servidor recusa o registro (409). O relógio é o do servidor. <!-- spec 064 FR-003 a FR-007; spec 008 FR-001 -->
2. O sistema exibe os alunos vinculados à aula (via Turma ou diretamente via AULA_ALUNOS) e, abaixo, os "Outros alunos" (reposição). A professora pode acrescentar à aula de turma ainda agendada um aluno de fora da turma (reposição) e removê-lo; o aluno de reposição aparece marcado. <!-- spec 008; spec 056 -->
3. A professora marca presença ou falta de cada aluno; a marcação explícita de cada um é exigida. <!-- spec 008 FR-002 -->
4. A professora confirma o registro da sessão.
5. O sistema atualiza a frequência dos alunos marcados como presentes (a falta não altera a frequência) e altera o Status da Aula para "Realizada". Para cada presença, gera a cobrança conforme o vínculo de cobrança do aluno: conta a receber Pendente para cobrança por aula, consumo de uma aula do saldo para pacote, e nada avulso para mensalidade; pacote esgotado bloqueia a presença daquele aluno. A frequência exibida do aluno é calculada pelas presenças em aulas realizadas e não excluídas. <!-- spec 008 FR-003 a FR-005; specs 038, 041, 056, 062, 096 -->
   - Uma aula que já tem frequência registrada não aceita nova chamada. <!-- spec 064 FR-009 -->
   - Em aula antiga (início já passado) sem frequência, a professora pode aplicar a chamada da turma nos detalhes, com a frequência e a cobrança de sempre. <!-- spec 064 FR-008 -->

**Fluxo Alternativo - Cancelamento:**

6. Em vez de registrar a sessão como realizada, a professora pode cancelar a aula (botão "Cancelar aula", com confirmação), alterando o Status para "Cancelada"; nesse caso a frequência dos alunos não é alterada. Aula já "Realizada" não pode ser cancelada. Ao cancelar, os lembretes da turma são recalculados. <!-- spec 008 FR-006, FR-007 -->

**Aviso de aula sem frequência:** toda aula "Agendada" cujo término já passou e que não tem frequência registrada gera uma única notificação para a professora (data e horário, matéria, turma ou "Atendimento individual" com o aluno), com o botão "Ir para a aula"; o aviso some quando a frequência é registrada ou a aula é cancelada ou excluída. Aula em andamento não gera aviso. <!-- spec 064 FR-010 a FR-013; specs 059 e 060 (centro de notificações, descrito na Estória 28) -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aula, AulaAluno, Aluno, Turma, VinculoCobranca, ModalidadeCobranca, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula, aula_aluno, alunos, turma, vinculo_cobranca.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula (chamada liberada)]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula (chamada bloqueada antes do início)]
