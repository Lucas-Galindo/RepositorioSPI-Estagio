# Tasks: Filtros da lista de Aulas na mesma linha

**Input**: `specs/079-aulas-filtro-horario-linha/` (spec, plan, research, quickstart). **Ambiente**: `NODE_OPTIONS=--max-old-space-size=1536` no `tsc`/`eslint`/`build`; **não encerrar nem buildar por cima da API (7002)/Next (3000) do usuário**; **sem validação no navegador por mim** (o usuário valida); sem commit/push até o usuário pedir.

**Tests**: sem testes automatizados novos (mudança só de CSS e de uma classe); a verificação é compilação, lint, leitura do diff e conferência visual do usuário.

## Phase 1: Linha de base

- [X] T001 Linha de base: `git status --porcelain` sem alterações fora de `specs/079-*`; `cd frontend`: `npx tsc --noEmit` e `npx eslint` limpos.

## Phase 2: User Story 1 — Filtros na mesma linha (P1) 🎯 MVP

**Goal**: Status, Turma, Matéria, Data e Horário na mesma linha a partir de 1000 px de conteúdo (e "Limpar filtros" junto a partir de 1100 px).

**Independent Test**: a conferência visual do quickstart §3 (do usuário).

- [X] T002 [US1] `frontend/styles/dashboard.css`: **acrescentar** (logo depois da regra `.filter-date`, sem alterar nenhuma regra existente) o bloco `/* specs/079 ... */` com: `.filter-bar.filter-bar-compacta { gap: 8px; }`; `.filter-bar-compacta .filter-select { max-width: 160px; }`; `.filter-bar-compacta .filter-date { max-width: 124px; }`; e, **depois** dela (mesma especificidade, a última vence), `.filter-bar-compacta .time-input { max-width: 72px; }`. Só `max-width` e `gap`: nenhuma cor.
- [X] T003 [US1] `frontend/app/(app)/aulas/page.tsx`: trocar `className="filter-bar"` por `className="filter-bar filter-bar-compacta"` (só a barra de Aulas) e `gap: 9` por `gap: 6` na constante `grupoDeFiltro`. Nenhuma outra linha muda (estados, consultas, rótulos e opções ficam como estão).
- [X] T004 [US1] `cd frontend`: `npx tsc --noEmit`, `npx eslint` (0 problemas) e, com o ambiente do usuário parado, `npm run build`.

## Phase 3: Verificações "MUST NOT" e fechamento

- [X] T005 **Verificação do "MUST NOT" FR-004 (filtros não mudam)**: ler `git diff -- "frontend/app/(app)/aulas/page.tsx"` linha a linha: só a classe da barra e o `gap` do `grupoDeFiltro`; nenhuma linha de estado, de `listarAulas`, de rótulo, de opção ou de `onChange` alterada.
- [X] T006 **Verificação do "MUST NOT" FR-005 (nenhuma outra tela muda)**: `git diff -- frontend/styles/dashboard.css | grep '^-' | grep -v '^---'` **sem nenhuma linha** (só acréscimos); `git diff --name-only` lista apenas `frontend/app/(app)/aulas/page.tsx` e `frontend/styles/dashboard.css` (e docs); os seletores novos começam todos por `.filter-bar-compacta` / `.filter-bar.filter-bar-compacta`.
- [X] T007 **Verificação do FR-006 (só tokens)**: `grep` no bloco acrescentado por `#`, `rgb`, `hsl` e `var(`: nenhuma cor nova (o bloco só tem `max-width` e `gap`).
- [ ] T008 (parte manual) Conferência visual do usuário no navegador, claro e escuro (quickstart §3, passos 1 a 7): cinco filtros na mesma linha a partir de 1000 px, "Limpar filtros" junto a partir de 1100 px, valores `31/12/2026` e `23:59` inteiros, quebra por grupo em janela estreita, outras telas iguais. Se algum valor de largura precisar de ajuste fino, ajustar só o bloco da T002.
- [X] T009 Fechamento: `docs/relatorios/<data>-aulas-filtro-horario-linha.md`; texto e link da spec no card do Trello; hook `revisao-codigo` (as tarefas manuais não bloqueiam); memória do projeto; **sem commit/push**.

## Dependências e ordem

T001 → T002 → T003 → T004 → T005–T007 → T009; T008 é manual e do usuário (não bloqueia).

## Cobertura dos requisitos

| FR | Tarefas |
|---|---|
| FR-001 (cinco filtros na mesma linha; "Limpar" a partir de 1100 px) | T002, T003, **T008** |
| FR-002 (quebra por grupo, sem rolagem horizontal) | T002 (não altera o comportamento existente), T008 |
| FR-003 (valores completos: `31/12/2026`, `23:59`) | T002, T008 |
| FR-004 (**MUST NOT** mudar o comportamento dos filtros) | T003, **T005** |
| FR-005 (**MUST NOT** alterar outras telas) | T002, **T006** |
| FR-006 (só tokens, claro e escuro iguais) | T002, **T007**, T008 |
| SC-001, SC-002 | T008 |
| SC-003 (nada muda de resultado) | T001, T004, T005 |
| SC-004 (só acréscimos no CSS) | **T006** |
