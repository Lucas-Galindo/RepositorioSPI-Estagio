# Estória 19: Gerar Lembrete aos Clientes


**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA · **Situação:** implementada (só canal E-mail)

COMO professora, quero que o sistema gere e envie automaticamente lembretes aos alunos das minhas turmas sobre as próximas aulas, respeitando o canal e a antecedência configurados, para reduzir faltas e esquecimentos.

## Especificação do Requisito

1. O sistema verifica periodicamente os Lembretes com Status = "Pendente" (a cada 60 segundos, por configuração). <!-- código: LembreteDispatcherService; appsettings Lembretes:IntervaloVerificacaoSegundos -->
2. Para cada lembrete, compara a Hora Programada (calculada na Estória 5, com base na próxima aula da turma e na Antecedência configurada) com o horário atual. Os lembretes vencidos são tratados do mais antigo para o mais novo. <!-- código -->
3. Quando a Hora Programada é atingida, o sistema dispara o envio aos Destinatários configurados — alunos ativos da turma e, quando aplicável, seus responsáveis (pelo e-mail do responsável) — pelo único canal existente, E-mail; o Telefone do Responsável não é usado no envio. O e-mail traz a data e a hora da aula e, quando existir, o link temporário da aula. Cada ciclo envia no máximo 10 e-mails (configurável); o restante fica para o ciclo seguinte. <!-- spec 001; spec 067 FR-007; código: ObterEmailsDestinatarios, Lembretes:MaxEmailsPorCiclo -->
4. Em caso de envio bem-sucedido, o sistema altera o Status do lembrete para "Enviado". O status só muda quando todos os destinatários foram tentados: "Enviado" se ao menos um envio teve sucesso e "Falha" se nenhum teve (ou se não há destinatário com e-mail). Quem já foi tentado nunca recebe o mesmo lembrete de novo. <!-- código: LembreteDispatcherService; script database/18_lembrete_destinatarios_tentados.sql -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Lembrete, Turma, AlunoTurma, Aluno, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: lembrete, turma, alunos_turma, alunos.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Lembretes (parte "Lembretes de aula", com Status Pendente, Enviado e Falha)]
