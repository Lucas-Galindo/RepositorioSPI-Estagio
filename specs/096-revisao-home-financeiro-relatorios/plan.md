# Implementation Plan: Revisão de Home, Financeiro e Relatórios

**Spec**: [spec.md](spec.md) | **Date**: 2026-12-03

## Design
- **Frequência (E1)**: `IAlunoRepository.ContarPresencasValidasAsync(ids)`; `AlunoService` e o relatório de alunos usam essa contagem; o histórico passa a usar sempre as aulas listadas (some o ramo do contador).
- **E2, E3, E14**: ajustes nas consultas de `RelatorioRepository`.
- **E4, E5**: `RelatorioService.ObterFinanceiroAsync` agrupa por id; nome repetido ganha RA (aluno) ou número (turma); grupo "Sem aula vinculada".
- **E6**: reutilizar `DashboardService.ResolverPeriodo` em `FinanceiroService`, indicadores e `periodo-agenda`.
- **E7, E8**: `dashboard/page.tsx`.
- **E9**: `financeiro/page.tsx` e `relatorios/financeiro/page.tsx`.
- **E10 a E13**: `relatorios/alunos/page.tsx` e `relatorios/turmas/page.tsx` passam o período ao servidor na consulta de aulas e mostram a recusa; turmas só ativas; filtros de presença e de canceladas.

**Constitution Check**: II: regras de período e de cálculo no servidor. V: notas nas specs 015, 029, 033 e 071. Sem migração. Sem violações.

**Pesquisa**: recalcular o contador por migração foi rejeitado pelo usuário (altera dado); validar o período na tela foi rejeitado (regra do servidor).
