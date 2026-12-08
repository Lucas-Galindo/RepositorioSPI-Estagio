# Estória 25: Gerenciar Contas a Pagar


**Classificação:** Básica · **Complexidade de Implementação:** BAIXA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero registrar e acompanhar as minhas despesas (contas a pagar), para saber o que já paguei e o que ainda preciso pagar.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Em Financeiro > Contas a Pagar, a professora clica em "Nova conta". <!-- código: financeiro/contas-a-pagar/novo -->
2. Informa a Descrição (obrigatória, até 255 caracteres), a Categoria de despesa (obrigatória), o Fornecedor/favorecido (opcional, até 150), o Valor, a Data de Vencimento, a Competência (opcional), a Forma de pagamento (opcional), o Status inicial (Pendente ou "Pago agora") e as Observações (opcional, até 2000). Valor acima do limite é recusado (400), e o texto acima dos limites é recusado com mensagem que cita o campo. <!-- specs 082, 089; código: novo/page.tsx -->
3. Se o status for Pago, o sistema registra a data de pagamento. <!-- spec 089 -->

**Fluxo de Listagem/Busca:**

4. A lista mostra Descrição, Categoria, Favorecido, Vencimento, Pagamento, Valor e Status, com filtros de status (Pendente, Pago, Atrasado, Cancelado), categoria, forma de pagamento e favorecido. O filtro "Atrasado" usa a situação calculada: conta pendente vencida. <!-- código: contas-a-pagar/page.tsx; spec 089 FR-002 -->

**Fluxo de Alteração:**

5. A professora abre a conta, edita os dados e altera o status por botões, com confirmação que explica o efeito (por exemplo, marcar como Pago preenche a data de pagamento). "Atrasado" não é escolhível. Sair de "Pago" apaga a data de pagamento. <!-- spec 043 FR-005 a FR-007; spec 089 FR-001, FR-002 -->
6. Texto enviado vazio apaga o campo; texto não enviado mantém o valor (a descrição continua obrigatória). Em conta paga ou cancelada, valor, vencimento, forma e competência não podem ser alterados. <!-- spec 089 FR-003, FR-005 -->
7. A conta aceita um anexo de comprovante (Estória 26). Contas nunca são apagadas fisicamente. <!-- spec 089 FR-006 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: ContaPagar, CategoriaDespesa, FormaPagamento.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: conta_pagar, categoria_despesa, forma_pagamento.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Contas a Pagar (lista)]

[SUBSTITUIR POR PRINT ATUAL: Nova conta a pagar]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da conta a pagar]
