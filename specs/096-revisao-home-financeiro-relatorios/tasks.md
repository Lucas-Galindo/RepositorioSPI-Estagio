# Tasks: Revisão de Home, Financeiro e Relatórios

- [X] T001 Linha de base, base controlada e confirmação no Chrome (erros E1 a E14).
- [X] T002 Testes em `tests/SPI.Application.Tests/Relatorios/RevisaoRelatoriosTests.cs` (frequência, agrupamentos, período) e ajuste dos testes das regras substituídas (029, 033).
- [X] T003 [US1] Frequência: repositório, `AlunoService`, `RelatorioService`; fakes dos testes.
- [X] T004 [US1] [US2] Consultas: atendidos, matérias, inadimplência.
- [X] T005 [US2] Agrupamentos por aluno e por turma.
- [X] T006 [US3] Período só com "até".
- [X] T007 [US3] [US4] Telas: Home, Visão geral, Relatório financeiro, dashboards de Alunos e Turmas.
- [X] T008 Testes unitários, `tsc`, `eslint`, `build`.
- [X] T009 **FR-010 e FR-011 (MUST NOT)**: ler o diff (nenhuma gravação nova, `ExcluirAsync` de aula intocado, nenhuma comparação de datas para recusar na tela, cálculos que conferiram sem mudança); `git status --porcelain -- database` vazio; contador `alunos.frequencia` local igual ao de antes.
- [X] T010 Base controlada na API real: todos os números.
- [X] T011 Chrome, claro e escuro: E7 a E13 e a ficha; limpeza e verificação.
- [X] T012 Notas nas specs 015, 029, 033 e 071; relatório, card, memória; sem commit/push.

## Cobertura
FR-001: T002, T003, T010 · FR-002: T004, T010 · FR-003: T004, T010 · FR-004, FR-005: T002, T005, T010 · FR-006: T002, T006, T010 · FR-007, FR-008, FR-009: T007, T011 · FR-010, FR-011: **T009**, T010
