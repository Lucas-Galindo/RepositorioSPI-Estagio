# Estória 9: Registrar Pagamento


**Classificação:** Fundamental · **Complexidade de Implementação:** BAIXA · **Situação:** implementada

COMO professora, quero registrar os pagamentos realizados pelos meus alunos, para controlar os valores recebidos e as pendências financeiras de cada um.

## Especificação do Requisito

**Fluxo básico:**

1. Professora acessa "Pagamentos" (planilha de pagamentos) e clica em "Registrar pagamento", ou cadastra a conta em Financeiro > Contas a Receber; as duas telas usam a mesma entidade e o mesmo formulário. <!-- spec 009; código: pagamentos/page.tsx, financeiro/contas-a-receber/novo/page.tsx -->
2. Seleciona o Aluno.
3. Opcionalmente, seleciona uma ou mais Aulas que o pagamento está cobrindo (vínculo registrado em Pagamento_Aula). As aulas precisam ser do aluno da conta, sem repetição, e o registro é tudo ou nada; uma aula já ligada a outra conta não cancelada do aluno é recusada, informando qual aula. <!-- spec 009 FR-001; spec 088 FR-006, FR-007 -->
4. Informa a Data de Vencimento, o Valor final e a Forma de Pagamento, e, se quiser, Categoria, Descrição, Competência e Observações. Valor acima do limite é recusado (400). <!-- spec 009 FR-004; spec 088 FR-008 -->
5. Define o Status inicial (Pendente, por padrão, ou Pago, caso o recebimento já tenha ocorrido no ato do registro). "Atrasado" não é escolhível: é calculado quando uma conta Pendente passa do vencimento. <!-- spec 009 FR-002, FR-003; spec 088 FR-004 -->
6. Confirma o registro; o sistema salva o pagamento. Se o Status for "Pago", o sistema também registra a Data de Pagamento. A data "de hoje" é a do relógio do sistema. <!-- spec 009 FR-002; spec 088 FR-005 -->

**Fluxo de Listagem/Busca:**

7. Professora acessa "Pagamentos" e visualiza a lista, podendo buscar por aluno (nome) e por RA e filtrar por status (Pago, Pendente, Atrasado, Cancelado), matéria, forma de pagamento e semestre. A tela Contas a Receber lista Descrição, Aluno, Categoria, Vencimento, Recebimento, Valor e Status, com filtros de status, turma, matéria, aluno, categoria e forma, e mostra o total de registros e o total pendente (Pendente + Atrasado). <!-- spec 009 FR-007; spec 014 FR-003; código: pagamentos/page.tsx, contas-a-receber/page.tsx -->

**Fluxo de Alteração**

8. Professora seleciona um pagamento e atualiza o Status (Pendente, Pago ou Cancelado) ou demais dados (Descrição, Categoria, Forma, Vencimento, Valor, Competência e Observações; o aluno e as aulas não mudam por este fluxo). Ao alterar o Status para "Pago", o sistema preenche a Data de Pagamento com a data corrente, se ainda não houver uma (editável); ao sair de "Pago", a data de pagamento é apagada. Em conta paga ou cancelada, valor, vencimento, forma e competência não podem mais ser alterados. Contas nunca são apagadas fisicamente. <!-- spec 009 FR-004 a FR-006; spec 088 FR-003, FR-010, FR-011 -->

**Anexo (comprovante):** cada conta pode ter um único arquivo anexado (JPG, PNG ou PDF, até 10 MB), guardado no banco de dados; um novo anexo substitui o anterior, e um arquivo inválido mantém o anterior. O tipo é conferido pelo conteúdo do arquivo. <!-- spec 023; spec 088 FR-001, FR-002 -->

**Pagamento gerado pelo sistema:** a presença registrada numa aula (Estória 8), a mensalidade automática, a semestralidade/anuidade e o acerto de saída de pacote criam contas a receber sem que a professora as registre; isso é descrito nas Estórias 22, 23 e 24. <!-- specs 008, 039, 062, 078 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Pagamento, PagamentoAula, Aula, Aluno, FormaPagamento, CategoriaReceita.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: pagamento, pagamento_aula, aula, alunos, forma_pagamento, categoria_receita.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Pagamentos (planilha)]

[SUBSTITUIR POR PRINT ATUAL: Registrar pagamento (Financeiro > Contas a Receber > Nova conta)]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da conta a receber (status e anexo)]
