# Estória 13: Relatório de Histórico do Aluno


**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** API implementada, sem tela (exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório com o histórico de aulas de um aluno específico, para acompanhar seu progresso e frequência ao longo do tempo.

> **API implementada, sem tela**. O relatório existe no servidor (`GET /api/relatorios/historico-aluno/{alunoId}`), mas não há tela de relatório. A ficha do aluno mostra a próxima aula, a frequência, as turmas e as contas a receber recentes. <!-- spec 013; código: alunos/[id]/page.tsx -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório de Histórico do Aluno". **Sem tela:** só pela API. <!-- spec 013 -->
2. O sistema deve exibir um seletor que permita escolher qualquer aluno cadastrado (por nome ou RA). **Sem tela.** Na API, o aluno é informado pelo identificador. <!-- spec 013 -->
3. Após selecionar o aluno, informa os filtros de Período, Status e/ou Turma (parâmetros da API). <!-- spec 013 FR-001 -->
4. O sistema consulta as aulas em que o aluno esteve vinculado (via AULA_ALUNOS) dentro do período informado. <!-- código: RelatorioService.ObterHistoricoAlunoAsync -->
5. O sistema devolve o histórico com Data, horários, Matéria, Turma e Status de cada aula, além do percentual de frequência: presenças reais do aluno divididas pelas aulas "Realizadas" no mesmo filtro, nunca acima de 100%, e 0% quando não há aula realizada. <!-- spec 013 FR-001, FR-002; specs 033 e 096 -->
6. **Exportação em CSV ou PDF: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aluno, AulaAluno, Aula, Turma, Materia, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: alunos, aula_aluno, aula, turma, materias.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Ficha do aluno (próxima aula, frequência, turmas, contas a receber)]
