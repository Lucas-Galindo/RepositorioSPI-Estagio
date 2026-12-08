# Estória 14: Relatório de Pagamentos


**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (dashboard e listagem implementados; exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório dos pagamentos dos meus alunos, para saber quais valores ainda preciso receber.

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Dashboard de Pagamentos" — uma tela de consulta própria, distinta da tela de Registrar Pagamento (Estória 9). A listagem dos pagamentos é a planilha de Pagamentos e Contas a Receber. <!-- spec 014 FR-004; código: relatorios/pagamentos/page.tsx. Na v1.4 o nome era "Relatório de Pagamentos" -->
2. Informa os filtros: Aluno, Período (pela Data de Vencimento) e/ou Status (Pendente/Atrasado), e ainda Semestre, Matéria, Turma e Forma de Pagamento. <!-- spec 014 FR-001, FR-002 -->
3. O sistema consulta os Pagamentos (e as Aulas vinculadas via Pagamento_Aula) que atendem aos filtros; Aluno, período e status são aplicados no servidor e os demais filtros extras, sobre o resultado já obtido. <!-- spec 014 FR-001, FR-002 -->
4. O sistema exibe os cartões Recebido, Pendente, Atrasado e Total, a distribuição por status e os últimos lançamentos (Aluno, Vencimento, Valor, Status); o valor pendente (Pendente + Atrasado) usa uma única regra de cálculo compartilhada com a Home. Na planilha de Contas a Receber aparecem a data de recebimento e o total pendente consolidado. <!-- spec 014 FR-003, FR-004; spec 032 -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Pagamento, PagamentoAula, Aula, Aluno, FormaPagamento.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: pagamento, pagamento_aula, aula, alunos, forma_pagamento.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Dashboard de Pagamentos]

[SUBSTITUIR POR PRINT ATUAL: Contas a Receber (listagem com total pendente)]
