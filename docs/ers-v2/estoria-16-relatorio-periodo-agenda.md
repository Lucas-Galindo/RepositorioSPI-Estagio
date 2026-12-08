# Estória 16: Relatório do Período da Agenda


**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA · **Situação:** API implementada, sem tela (exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório analítico do período da minha agenda, para entender a taxa de ocupação e a distribuição das minhas aulas ao longo do tempo.

> **API implementada, sem tela**. O relatório existe no servidor (`GET /api/relatorios/periodo-agenda`), mas não há tela. <!-- spec 016 -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório do Período da Agenda" — uma tela própria dentro de Relatórios, diferente da Agenda operacional (Estória 10) e do Relatório de Agenda (Estória 12): aqui não há listagem aula a aula, apenas indicadores agregados. **Sem tela.** <!-- spec 016 -->
2. Informa os filtros: Período, Turma e/ou Matéria. Sem período, vale o mês corrente. <!-- spec 016 FR-001 -->
3. O sistema consulta as Aulas cadastradas dentro do período e filtros informados.
4. O sistema calcula a quantidade de aulas **por dia** (o agrupamento por semana não está implementado), o total de aulas Agendadas, Realizadas e Canceladas e a Taxa de Ocupação, que é o percentual de aulas Realizadas sobre o total de aulas do período filtrado. <!-- spec 016 FR-001 a FR-003 -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aula, Turma, Materia, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula, turma, materias.

## Detalhamento com protótipo (se Interface de Usuário)

Sem tela atual a mostrar (API implementada, sem tela).
