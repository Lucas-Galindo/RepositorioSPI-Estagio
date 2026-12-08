# Estória 12: Relatório de Agenda


**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** API implementada, sem tela (exportação Excel/PDF não implementada)

COMO professora, quero emitir um relatório da minha agenda de aulas, para visualizar de forma organizada os compromissos previstos em um período.

> **API implementada, sem tela**. O relatório existe no servidor (`GET /api/relatorios/agenda`), mas nenhuma tela o consome. A necessidade de ver a agenda filtrada é atendida pela tela Agenda (calendário, Estória 10) e pela tela Aulas (lista com filtros, Estória 4). <!-- spec 012 FR-002 -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório de Agenda". **Sem tela:** a lista de relatórios mostra só dashboards. <!-- spec 012 FR-002; código: relatorios/page.tsx -->
2. Informa os filtros: Período, Status, Turma e/ou Aluno (parâmetros `inicio`, `fim`, `status`, `turmaId`, `alunoId` da API). <!-- spec 012 FR-001 -->
3. O sistema consulta as Aulas que atendem aos filtros informados.
4. O sistema devolve a lista com Data, Hora Início, Hora Fim, Matéria, Turma/Aluno e Status de cada aula. **Sem tela.** <!-- spec 012 FR-001 -->
5. **Exportação em Excel ou PDF: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md; spec 012 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aula, Turma, Materia, AulaAluno, Aluno, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula, turma, materias, aula_aluno, alunos.

## Detalhamento com protótipo (se Interface de Usuário)

Sem tela atual a mostrar (API implementada, sem tela).
