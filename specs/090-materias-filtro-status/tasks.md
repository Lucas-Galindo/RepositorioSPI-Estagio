# Tasks: Filtro de status em Matérias

- [X] T001 Conferir que `GET /api/materias?ativo=` filtra no repositório.
- [X] T002 [US1] `frontend/app/(app)/materias/page.tsx`: estado, parâmetro `ativo`, seletor, "Limpar filtros" e mensagem de vazio.
- [X] T003 `tsc`, `eslint`, `build`.
- [X] T004 **FR-002 e FR-005 (MUST NOT)**: `git status --porcelain -- frontend src database` mostra só a página; ler o diff: nenhum `.filter`/`.sort` sobre as matérias e o pedido sem filtro continua igual.
- [X] T005 Chrome automatizado, claro e escuro: cenários 1 a 5; limpeza dos dados e verificação.
- [X] T006 Relatório, card e memória; sem commit/push.

## Cobertura
FR-001, FR-003, FR-004: T002, T005 · FR-002, FR-005: **T004** · SC-001: T005
