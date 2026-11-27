# Tasks: Correções de Contas a receber

**Ambiente**: `dotnet test` sem `--no-build`; API na 5099; sem commit/push até o usuário pedir.

- [X] T001 Linha de base: `dotnet test` verde (923); `PagamentosRevisaoTests` vermelhos (8).
- [X] T002 [US1] `AnexoValidator` (tipo e nome) e uso nos dois serviços.
- [X] T003 [US2] Status: limpar a data; recusar "Atrasado"; filtro pelo status efetivo.
- [X] T004 [US2] "Hoje" pelo relógio do sistema.
- [X] T005 [US3] Aulas (distintas, do aluno, não cobradas), registro único, teto do valor, apagar texto; 409 no controller.
- [X] T006 [US4] Trava de conta paga ou cancelada.
- [X] T007 Frontend: botão "Atrasado" e envio dos textos.
- [X] T008 Testes unitários e ajustes nos substitutos do repositório.
- [X] T009 Bateria: casos da trava, aula já cobrada e anexo de conta a pagar.
- [X] T010 `dotnet test`; `tsc`, `eslint`, `build`.
- [X] T011 **FR-011 (MUST NOT)**: ler o diff: nenhum `Remove`/`Delete`, nenhuma atualização em massa, nenhuma regra nova no frontend; `git status --porcelain -- database` vazio.
- [X] T012 Bateria inteira; limpeza e verificação.
- [X] T013 Relatório, roteiro de navegador, memória; sem commit/push.
- [ ] T014 Conferência no navegador (parte manual).

## Cobertura
FR-001, FR-002: T002 · FR-003, FR-004: T003 · FR-005: T004 · FR-006 a FR-009: T005 · FR-010: T006 · FR-011: **T011** · SC: T010, T012
