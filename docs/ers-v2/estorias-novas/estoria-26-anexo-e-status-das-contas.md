# Estória 26: Anexar Comprovante e Mudar o Status das Contas


**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero anexar o comprovante (nota fiscal ou cupom) a uma conta a pagar ou a receber e mudar o status da conta com segurança, para manter o registro financeiro comprovado e sem alterações por engano.

## Especificação do Requisito

**Fluxo de Anexo:**

1. No registro de uma conta a pagar ou a receber, a professora usa "Anexar arquivo". É aceito um único arquivo por registro. <!-- spec 023 FR-001 -->
2. São aceitos apenas JPG, PNG e PDF, de até 10 MB. O tipo é conferido pelo conteúdo real do arquivo (não pelo nome ou extensão), e o nome longo é ajustado ao limite sem recusar o arquivo. <!-- spec 023 FR-002, FR-003; spec 088 FR-001, FR-002 -->
3. O arquivo é guardado no banco de dados, junto do nome original, tipo, tamanho e data do envio. <!-- spec 023 FR-005 -->
4. Se o arquivo for inválido, o sistema explica o motivo e mantém o anexo anterior. Um arquivo válido substitui por completo o anterior. <!-- spec 023 FR-004, FR-006, FR-007 -->
5. O registro mostra o nome do anexo e permite visualizá-lo ou baixá-lo. <!-- spec 023 FR-008 -->

**Fluxo de Mudança de Status:**

6. Os botões de status (Pendente, Pago, Cancelado) pedem uma confirmação explícita que diz qual mudança será aplicada e o efeito dela (marcar como Pago preenche a data de pagamento; Cancelado encerra o registro). Cancelar a confirmação não altera nada. Clicar no status atual não faz nada. "Atrasado" não é escolhível: é calculado. <!-- spec 043 FR-005 a FR-009; spec 088 FR-004 -->
7. Sair de "Pago" apaga a data de pagamento; em conta paga ou cancelada, valor, vencimento, forma e competência ficam travados. Nada é apagado fisicamente. <!-- spec 088 FR-003, FR-010, FR-011; spec 089 -->

**Categorias e formas de pagamento:** as categorias de receita, as categorias de despesa e as formas de pagamento são consultadas pelo sistema (listagens); não há tela de cadastro delas. <!-- código: CategoriasReceitaController, CategoriasDespesaController, FormasPagamentoController (só GET) -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Pagamento, ContaPagar, CategoriaReceita, CategoriaDespesa, FormaPagamento.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: pagamento, conta_pagar, categoria_receita, categoria_despesa, forma_pagamento.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Detalhes da conta com o anexo]

[SUBSTITUIR POR PRINT ATUAL: Confirmação de mudança de status]
