# Estória 23: Gerar Cobranças Automáticas


**Classificação:** Fundamental · **Complexidade de Implementação:** ALTA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero que o sistema decida e gere automaticamente a cobrança de cada presença e de cada mensalidade, de acordo com o vínculo de cobrança do aluno, para não precisar lançar cada valor manualmente.

## Especificação do Requisito

**Fluxo de Cobrança por Presença:**

1. Ao registrar a presença de um aluno numa aula (Estória 8), o sistema decide a cobrança dele, de forma independente para cada aluno, na seguinte ordem: <!-- spec 063 FR-007; spec 038 FR-007; código: RegraCobrancaPresenca -->
   1. **Mensalidade ou plano (Semestral/Anual) válido:** nenhuma cobrança nem consumo de pacote. Um plano só vale se a data da aula estiver entre o início e o fim dele. <!-- spec 062 FR-009 -->
   2. **Pacote aplicável com saldo:** consome 1 aula do saldo, sem gerar conta a receber. O pacote só vale para as aulas do seu grupo (uma turma de pacote, ou as aulas individuais); o grupo é decidido pela turma da aula. <!-- spec 063 FR-008 -->
   3. **Avulsa do contexto da aula:** gera uma conta a receber "Pendente" com o valor do vínculo.
   4. **Pacote aplicável esgotado, sem outra opção:** a presença é barrada ("Pacote esgotado"), sem impedir os demais alunos da aula. <!-- spec 041 FR-005, FR-006, FR-012 -->
   5. **Sem vínculo aplicável:** gera a conta a receber pelo valor da aula do aluno. <!-- spec 038 FR-002 -->
2. Falta não gera cobrança nem consome pacote. <!-- spec 038 FR-008 -->
3. Quando uma presença é cobrada como Avulsa porque o pacote do aluno acabou, a professora vê um aviso informativo. <!-- spec 056 FR-013 -->
4. Cada presença registra qual vínculo foi aplicado, para auditar as aulas dadas por vínculo. <!-- spec 052 FR-004; spec 056 FR-014 -->
5. A regra de decisão existe num único lugar do sistema; a tela nunca decide cobrança. <!-- spec 063 FR-010 -->

**Fluxo de Cobrança Mensal Automática:**

6. O sistema verifica periodicamente (intervalo configurável) se chegou o último dia do mês, às 23h, ou depois. <!-- spec 039 FR-001, FR-008 -->
7. Para cada vínculo de Mensalidade ativo, gera uma conta a receber "Pendente" com o valor do vínculo, na categoria "Mensalidade", com competência do mês que termina, descrição que identifica a mensalidade e o contexto, e vencimento no dia 10 do mês seguinte. <!-- spec 039 FR-002, FR-006, FR-007, FR-012 -->
8. Nunca gera duas cobranças da mesma competência para o mesmo vínculo e não gera para vínculo excluído; a falha de um vínculo não impede os outros. A mensalidade cobra sempre o valor cheio, ainda que o aluno tenha tido menos aulas. <!-- spec 039 FR-004, FR-005, FR-011; spec 052 FR-011 -->
9. Pacote e Avulsa não geram cobrança mensal. <!-- spec 039 FR-009 -->

**Lembrete de vencimento da mensalidade:**

10. Quando um pagamento gerado pelo sistema a partir de um vínculo (mensalidade ou parcela de semestralidade/anuidade) está "Pendente" e o vencimento chega a 5 dias (configurável) ou já passou, o sistema envia um e-mail ao aluno e ao responsável, uma única vez por pagamento, mesmo que o envio falhe. <!-- specs 060 (o lembrete de 5 dias "continua como está") e 062 FR-017 (vale também para as parcelas, com texto geral "pagamento"); código: MensalidadeLembreteDispatcherService; appsettings MensalidadeLembrete:AntecedenciaDias; database/19 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: AulaAluno, VinculoCobranca, Pagamento, Aula, Aluno, ModalidadeCobranca.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula_aluno, vinculo_cobranca, pagamento, aula, alunos.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Contas a Receber com cobranças geradas pelo sistema]

[SUBSTITUIR POR PRINT ATUAL: Chamada da aula com o selo de cobrança de cada aluno]
