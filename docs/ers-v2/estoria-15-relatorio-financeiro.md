# Estória 15: Relatório Financeiro


**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (dashboard financeiro implementado; exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório financeiro, para saber o total recebido em um determinado período.

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Dashboard Financeiro", que tem duas visões: "Visão Financeiro" e "Visão de Indicadores". Há também a "Visão Geral" em Financeiro, mais simples, que combina contas a receber e a pagar. <!-- código: relatorios/financeiro/page.tsx, financeiro/layout.tsx; specs 015 FR-003, 053 -->
2. Informa os filtros: Período (pela data de pagamento), Forma de Pagamento e/ou Aluno, e ainda Semestre, Turma e Matéria. <!-- spec 015 FR-001 -->
3. O sistema consulta os pagamentos no período; o período vale para a data de pagamento. <!-- spec 015 FR-001 -->
4. O sistema calcula o total recebido (e o total pago em despesas), o saldo realizado, a receita pendente, a despesa pendente e o saldo previsto, e o detalhamento dos valores recebidos por Forma de Pagamento, por Aluno e por Turma (turma das aulas efetivamente cobertas, ou "Atendimento particular"). A Visão de Indicadores traz inadimplência, prazo médio de atraso, dia de maior entrada e saída e fluxo de caixa dos últimos 6 meses. <!-- spec 015 FR-001, FR-002, FR-005; specs 029, 035, 096 -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Pagamento, FormaPagamento, Aluno, ContaPagar, CategoriaReceita, CategoriaDespesa.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: pagamento, forma_pagamento, alunos, conta_pagar, categoria_receita, categoria_despesa.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Dashboard Financeiro (Visão Financeiro)]

[SUBSTITUIR POR PRINT ATUAL: Dashboard Financeiro (Visão de Indicadores)]

[SUBSTITUIR POR PRINT ATUAL: Financeiro > Visão Geral]
