# Estória 17: Relatório de Alunos


**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (dashboard implementado; lista de contato só na API; exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório com a lista de meus alunos, para ter uma visão geral de quem são meus alunos ativos e suas informações de contato.

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Dashboard de Alunos", uma visão de indicadores sobre a base de alunos. <!-- spec 017 FR-001; código: relatorios/alunos/page.tsx -->
2. Informa os filtros da tela: Período, Semestre, Matéria e Aluno. A consulta da API (sem tela) filtra por Nome, Turma e Status de Atividade (Ativo/Inativo). <!-- spec 017 FR-003; código -->
3. O sistema consulta os Alunos que atendem aos filtros informados.
4. A tela exibe os indicadores Total de alunos, Ticket médio (valor recebido dividido pelos alunos que pagaram) e Em turma, a "Distribuição por matéria", a "Situação e modalidade" (ativos, inativos, em turma, individual) e a "Distribuição por turma". Os dados de cada aluno (Nome, RA, telefone do aluno, telefone e e-mail do responsável, turmas, valor da aula, frequência e status) só existem na API; a lista de alunos com contato está na tela Alunos (Estória 2). <!-- spec 017 FR-003; spec 097 (ticket médio); código -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aluno, AlunoTurma, Turma, Pagamento, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: alunos, alunos_turma, turma, pagamento.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Dashboard de Alunos]
