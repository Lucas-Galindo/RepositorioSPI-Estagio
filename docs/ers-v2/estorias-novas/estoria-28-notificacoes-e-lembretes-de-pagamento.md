# Estória 28: Receber Notificações e Enviar Lembretes de Pagamento


**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero ser avisada no sistema sobre pendências (aula sem frequência, aula próxima, pagamento atrasado e plano a renovar) e que o sistema lembre os alunos dos pagamentos pendentes, para não deixar nada importante passar.

## Especificação do Requisito

**Centro de Notificações:**

1. O sino do cabeçalho (só da professora; o Administrador não o vê) mostra a quantidade de notificações ativas não lidas, sem número quando é zero, e reconsulta a cada minuto com a tela aberta. A lista mostra as notificações das próprias aulas e alunos, das mais recentes para as mais antigas, distinguindo lidas e não lidas, com filtros por grupo (Todas, Aulas, Pagamentos e Planos). Abrir uma notificação a marca como lida, sem resolvê-la. <!-- specs 059 FR-006 a FR-009, 060; código: NotificacoesSino.tsx -->
2. Há quatro tipos, com no máximo uma notificação por aula ou por aluno, nunca duplicada entre verificações: <!-- código: TipoNotificacao.cs -->
   - **Aula sem frequência:** aula ativa "Agendada" cujo término já passou, sem frequência registrada. Mostra data e horário, matéria, turma (ou "Atendimento individual" com o aluno) e o botão "Ir para a aula". Aula em andamento não gera aviso. Some quando a frequência é registrada ou a aula é cancelada ou excluída. Vale para aulas antigas também, sem data de corte. <!-- spec 064 FR-010 a FR-014; spec 059 -->
   - **Aula em breve:** aula agendada que começa em breve (véspera, a partir das 08:00). <!-- código: AulaFutura; spec 060 -->
   - **Pagamento pendente:** um por aluno com pagamento "Pendente" vencido antes de hoje. O popup lista, por pendência, a descrição ou o vínculo, o valor, o vencimento, os dias em atraso e um atalho para o registro. Resolve quando o aluno não tem mais pendência e reaparece, como não lida, se voltar a ter. <!-- spec 060 FR-001 a FR-005 -->
   - **Renovação de plano:** aluno com plano Semestral ou Anual que termina em até 15 dias ou já terminou, sem renovação. <!-- spec 062 FR-014 -->
3. Uma notificação resolvida só volta se a situação voltar (a mesma notificação é reativada, como não lida). <!-- spec 059 FR-012 -->

**Lembrete de Pagamento Pendente por e-mail:**

4. Na aba Lembretes, a parte "Lembretes de pagamento" tem uma regra editável pela professora: ligada ou desligada, dia da semana e hora (padrão: segunda-feira, 08:00). <!-- spec 060 FR-010; spec 066; código: LembretePagamentoSection.tsx -->
5. Na regra ativa, a partir da hora do dia configurado, o sistema envia um e-mail por aluno com pendência vencida antes desse dia, ao e-mail do aluno e ao do responsável; nunca envia mais de um e-mail com sucesso por aluno por dia de envio e nunca envia e-mail à professora. <!-- spec 060 FR-006, FR-007 -->
6. Envio com falha é registrado e tentado de novo nas execuções seguintes do mesmo dia. Cada tentativa fica registrada com data e hora, aluno, destinatários e resultado, e o histórico aparece na aba. <!-- spec 060 FR-008, FR-009 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Notificacao, RegraLembretePagamento, EnvioLembretePagamento, Aula, Aluno, Professor, TipoNotificacao.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: notificacao, regra_lembrete_pagamento, envio_lembrete_pagamento, aula, alunos, professor.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Sino e lista de notificações]

[SUBSTITUIR POR PRINT ATUAL: Popup de notificação (aula sem frequência e pagamento pendente)]

[SUBSTITUIR POR PRINT ATUAL: Lembretes, parte "Lembretes de pagamento" (regra e histórico)]
