# Estória 18: Relatório de Matérias


**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** API implementada, sem tela (exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório com as matérias cadastradas, para visualizar quais conteúdos estou lecionando e quantas aulas foram ministradas em cada uma.

> **API implementada, sem tela**. O relatório existe no servidor (`GET /api/relatorios/materias`), mas não há tela de relatório. A tela de detalhes da matéria (Estória 3) mostra as aulas e os alunos atendidos de uma matéria. <!-- spec 018; código: materias/[id]/page.tsx -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório de Matérias". **Sem tela.** <!-- spec 018 -->
2. Informa os filtros: Nível e/ou Período (parâmetros `nivel`, `inicio` e `fim` da API). <!-- spec 018 FR-001 -->
3. O sistema consulta as Matérias e as Aulas vinculadas a elas dentro do período informado; contam as aulas realizadas. <!-- spec 018 FR-001; spec 096 -->
4. O sistema devolve, para cada matéria: Nome, Descrição, Nível, quantidade de aulas no período e quantidade de alunos atendidos (alunos com presença). **Sem tela.** <!-- spec 018 FR-001; spec 096 -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Materia, Aula, AulaAluno, Aluno.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: materias, aula, aula_aluno, alunos.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Detalhes da matéria (aulas cadastradas e alunos atendidos)]
