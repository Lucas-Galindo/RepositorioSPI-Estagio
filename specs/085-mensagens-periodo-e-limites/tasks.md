# Tasks: Home explica o período inválido

**Input**: spec.md, plan.md, research.md, quickstart.md. **Ambiente**: `NODE_OPTIONS=--max-old-space-size=1536`; sem commit/push até o usuário pedir. Testes automatizados de frontend não existem no projeto.

## Phase 1: Linha de base
- [X] T001 Em `frontend/`: `npx tsc --noEmit` e `npm run lint` antes da mudança.

## Phase 2: US1 (P1) 🎯 MVP
- [X] T002 [US1] `frontend/app/(app)/dashboard/page.tsx`: estado `erroPainel`; preencher no `.catch` (mensagem da `ApiError`) e limpar no `.then`, mantendo a guarda `atual` e o `setDashboard(null)` no erro.
- [X] T003 [US1] Mesmo arquivo: bloco "Pacotes de aulas" visível com `dashboard || erroPainel`; mensagem abaixo dos filtros; `PacotesPanel` só com `dashboard`.

## Phase 3: Verificações e fechamento
- [X] T004 `npx tsc --noEmit`, `npm run lint` e `npm run build` sem erro novo.
- [X] T005 **FR-003 e FR-004 (MUST NOT)**: ler `git diff` da página: nenhuma comparação de datas, nenhum limite repetido e nenhum painel antigo mantido no erro.
- [X] T006 **FR-005 (MUST NOT)**: `git status --porcelain -- frontend` mostra só `app/(app)/dashboard/page.tsx` (sem arquivo novo); ler o diff: agenda da semana intacta; `src/` e `database/` sem mudança desta spec.
- [ ] T007 Conferência no navegador pelos passos do quickstart (parte manual).
- [X] T008 Relatório, texto do card, memória; **sem commit/push**.

## Cobertura
| FR / SC | Tarefas |
|---|---|
| FR-001 | T003, T007 |
| FR-002 | T002, T003, T007 |
| FR-003 (MUST NOT) | **T005** |
| FR-004 (MUST NOT) | T002, **T005** |
| FR-005 (MUST NOT) | **T006** |
| SC-001, SC-002 | T007 |

## Dependências
T001 → T002 → T003 → T004 → T005 → T006 → T007 → T008.
