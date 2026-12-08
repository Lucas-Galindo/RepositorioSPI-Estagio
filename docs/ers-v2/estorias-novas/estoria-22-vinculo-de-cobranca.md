# Estória 22: Gerenciar Vínculo de Cobrança do Aluno


**Classificação:** Básica · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero definir como cada aluno é cobrado (por aula, mensalidade, pacote, semestralidade ou anuidade), para que o sistema gere as cobranças e controle o saldo de aulas de acordo com o combinado com cada aluno.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Na ficha do aluno, na seção "Vínculos de Cobrança", a professora adiciona um vínculo por um formulário em janela. <!-- spec 037 FR-011; código: VinculosCobrancaSection.tsx -->
2. Escolhe a Modalidade: **Avulsa** (por aula), **Mensalidade**, **Pacote**, **Semestral** ou **Anual**, e informa o Valor (maior que zero). <!-- specs 037, 062 -->
3. Regras por modalidade: <!-- specs 037, 052, 056, 062, 063 -->
   - **Avulsa:** vale por contexto, uma turma ou o atendimento individual (a turma precisa ser ativa e o aluno precisa participar dela), com no máximo uma Avulsa ativa por contexto.
   - **Mensalidade:** é do aluno, sem turma; o número de "aulas incluídas" é um teto mensal opcional, contado pelas presenças do aluno no mês. É exclusiva: não coexiste com outro vínculo ativo do aluno.
   - **Pacote:** informa o total de aulas e o saldo; pertence a uma turma de pacote ou às aulas individuais (Estória 24). Não coexiste com mensalidade, semestralidade nem anuidade ativas. O aluno pode ter um pacote ativo por turma de pacote e, ao mesmo tempo, no máximo um pacote de aulas individuais (sem turma); um segundo pacote na mesma turma, ou um segundo de aulas individuais, é recusado. <!-- spec 063 FR-022; código: VinculoCobrancaService.GarantirRegrasDeCombinacaoAsync -->
   - **Semestral (6 meses) e Anual (12 meses):** são do aluno, sem turma, com data de início, valor total do período e de 1 a 24 parcelas, no máximo uma por mês. O formulário sugere parcelas mensais iguais, que podem ser ajustadas; se a soma difere do valor total, aparece um aviso, sem bloquear. Ao salvar, o sistema cria de uma vez o vínculo e todas as parcelas como contas a receber "Pendente", nas categorias "Semestralidade" ou "Anuidade". São exclusivos, exceto outro plano cujo período não se sobreponha (renovação antecipada).
4. Cada validação é aplicada também na edição e na reativação. <!-- spec 037 FR-008 -->

**Fluxo de Listagem:**

5. A seção lista os vínculos do aluno (turma ou "Atendimento individual", modalidade, valor e o campo da modalidade). Um selo de cobrança aparece na lista de alunos (categoria principal e "+N"; aluno sem vínculo: "Sem vínculo (valor da aula)"), na página da turma e na chamada da aula, sempre calculado no servidor. <!-- spec 037 FR-009; spec 068 -->

**Fluxo de Alteração:**

6. A professora edita turma, modalidade, valor, aulas incluídas e saldo. Não é possível reduzir o total do pacote abaixo das aulas já dadas, nem o teto da mensalidade abaixo das aulas já dadas no mês. Um plano Semestral ou Anual salvo não pode ser editado; os ajustes são feitos em cada conta, em Contas a Receber. <!-- spec 052 FR-007, FR-010; spec 062 FR-011 -->

**Fluxo de Exclusão (lógica) e Reativação:**

7. A exclusão é lógica (`Ativo = false`). Excluir um plano pede confirmação e cancela só as parcelas pendentes com vencimento depois de hoje, mantendo as pagas e as vencidas; nenhum pagamento é apagado. <!-- spec 037 FR-010; spec 062 FR-012 -->
8. Reativar um vínculo é recusado se já houver outro ativo para a mesma combinação; reativar um plano excluído é recusado, com orientação para criar um novo. <!-- spec 037 FR-014; spec 062 FR-013 -->
9. Quando um plano termina em até 15 dias ou já terminou, sem renovação, a professora recebe uma notificação de renovação (Estória 28). <!-- spec 062 FR-014 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: VinculoCobranca, Aluno, Turma, Pagamento, ModalidadeCobranca, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: vinculo_cobranca, alunos, turma, pagamento.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Ficha do aluno, seção "Vínculos de Cobrança"]

[SUBSTITUIR POR PRINT ATUAL: Novo vínculo de cobrança (Avulsa, Mensalidade e Pacote)]

[SUBSTITUIR POR PRINT ATUAL: Novo plano Semestral/Anual com parcelas]
