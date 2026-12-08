# Estória 5: Gerenciar Lembretes dos Alunos


**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** implementada (só canal E-mail)

COMO professora, quero gerenciar os lembretes enviados aos alunos das minhas turmas (listar, buscar, cadastrar, alterar e excluir), para garantir que eles sejam avisados com antecedência sobre as próximas aulas.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Professora acessa "Lembretes" e clica em "Novo lembrete" (na parte "Lembretes de aula" da aba). <!-- spec 066 -->
2. Seleciona a Turma (obrigatório) para a qual o lembrete se aplica.
3. Define o Canal, a Antecedência (em horas, maior que zero) e os Destinatários (Alunos, Responsáveis ou Alunos e responsáveis da turma). **O único canal é E-mail;** qualquer outro canal é recusado. <!-- spec 001 FR-001 a FR-004; LembreteRequestValidator -->
4. O sistema calcula a Hora Programada com base na data/hora da próxima aula da turma, subtraindo a Antecedência informada, e salva o lembrete com Status = "Pendente". O e-mail de uma aula traz, quando existir, o link temporário da aula (Estória 4). <!-- spec 067 FR-007 -->

**Fluxo de Recorrência**

5. Sempre que uma nova aula é agendada para a turma, e quando uma aula é cancelada, o sistema recalcula a Hora Programada do lembrete configurado, mantendo-o recorrente para as próximas aulas. <!-- spec 008 FR-007 -->

**Fluxo de Listagem/Busca:**

6. Professora acessa "Lembretes" e visualiza a lista da parte "Lembretes de aula" (Turma, Destinatários, Canal, Antecedência, Próxima notificação, Status), com os indicadores Pendentes, Enviados, Falharam e Cancelados. Pode filtrar por Status (Enviado, Pendente, Falha, Cancelado), Turma, Canal, Destinatários, Antecedência, Aluno, Semestre e intervalo da próxima notificação, e buscar por matéria. <!-- spec 066; código: lembretes/page.tsx -->

**Fluxo de Alteração**

7. A Professora seleciona um lembrete e edita Canal (só E-mail), Antecedência ou Destinatários, salvando as alterações.

**Fluxo de Exclusão (lógica):**

8. A professora seleciona "Excluir" em um lembrete e confirma; o lembrete deixa de ser ativo e passa a Status "Cancelado", removendo a configuração de envio para aquela turma sem apagar o registro. <!-- código: LembreteService; lembretes/page.tsx -->

**Parte "Lembretes de pagamento":** a aba também tem uma parte separada com o e-mail semanal de pagamento pendente (regra de dia da semana e histórico). Ela pertence ao contexto financeiro e é descrita na Estória 28. <!-- specs 060, 066 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Lembrete, Turma, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: lembrete, turma.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Lembretes (parte "Lembretes de aula")]

[SUBSTITUIR POR PRINT ATUAL: Novo lembrete]
