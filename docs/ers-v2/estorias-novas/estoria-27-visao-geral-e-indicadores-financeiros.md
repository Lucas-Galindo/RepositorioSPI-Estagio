# Estória 27: Acompanhar a Visão Geral e os Indicadores Financeiros


**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada (a visão geral e os indicadores existem em tela; sem exportação)

COMO professora, quero ver a visão geral do financeiro e indicadores como inadimplência e fluxo de caixa, com os lançamentos do período, para decidir com base no que entra e no que sai.

## Especificação do Requisito

1. Em Financeiro, a aba "Visão Geral" combina contas a receber e a pagar do período corrente, filtrável por período e por texto de turma, matéria ou aluno (a busca textual afeta só as receitas), e mostra os vencimentos dos próximos 7 dias. <!-- spec 015 FR-003, FR-004; código: financeiro/page.tsx -->
2. No Dashboard Financeiro (Estória 15), a "Visão de Indicadores" mostra a inadimplência, o prazo médio de atraso, o dia de maior entrada e saída e o fluxo de caixa dos últimos 6 meses, com filtros de período, semestre, turma, matéria e aluno. <!-- spec 015 FR-005; código: relatorios/financeiro/page.tsx -->
3. A tabela de lançamentos lista as entradas e as saídas do período (descrição, data de vencimento) com status diferente de "Cancelado", incluindo as pendentes e atrasadas. Os botões "Entradas" e "Saídas" restringem a tabela; os filtros de turma, matéria e aluno valem só para as entradas. <!-- spec 022 FR-001 a FR-008 -->
4. Cada linha é clicável: uma entrada abre os detalhes da conta a receber e uma saída, os da conta a pagar. Ao voltar, os filtros e a aba ativa são restaurados exatamente como estavam, só durante a sessão de uso (não sobrevivem ao fechamento do navegador). <!-- spec 045 FR-001 a FR-003; spec 048 FR-001 a FR-004 -->
5. O botão "Limpar filtros" aparece só quando algum filtro difere do padrão e restaura todos, inclusive Entradas/Saídas. <!-- spec 048 FR-005, FR-006 -->
6. O alternador "Visão Financeiro" / "Visão de Indicadores" tem o visual de abas em largura total e troca o conteúdo sem mudar de rota. <!-- spec 053 -->
7. O cálculo de todos os valores é feito no servidor; a tela só exibe. A exportação em PDF, CSV ou Excel não existe (não implementado). <!-- specs 015, 048; decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Pagamento, ContaPagar, CategoriaReceita, CategoriaDespesa, FormaPagamento, Aluno.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: pagamento, conta_pagar, categoria_receita, categoria_despesa, forma_pagamento, alunos.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Financeiro > Visão Geral]

[SUBSTITUIR POR PRINT ATUAL: Dashboard Financeiro, Visão de Indicadores (tabela de lançamentos)]
