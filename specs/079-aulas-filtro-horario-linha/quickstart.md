# Quickstart: validar a spec 079

## 1. Automatizado (feito por mim)

`cd frontend`: `npx tsc --noEmit`, `npx eslint` e `npm run build` (se o ambiente do usuário estiver parado). `dotnet test` não é afetado (nenhum backend muda), mas pode ser rodado para conferir.

## 2. Leitura do diff (feita por mim)

- `git diff -- "frontend/app/(app)/aulas/page.tsx"`: só a classe `filter-bar-compacta` na barra e o `gap` do grupo (9 → 6); nenhuma lógica de filtro muda.
- `git diff -- frontend/styles/dashboard.css`: só linhas **adicionadas** (nenhuma `-`).
- `git status --porcelain`: nenhum arquivo novo fora de `specs/079-*` e do relatório.

## 3. Conferência visual (do usuário, no navegador) — claro e escuro

| # | Passo | Esperado |
|---|---|---|
| 1 | Lista de Aulas com conteúdo ≥ 1000 px (janela ≈ 1320 px ou mais) | Status, Turma, Matéria, Data (de/até) e Horário (de/até) **na mesma linha** |
| 2 | Ativar um filtro com conteúdo ≥ 1100 px (janela ≈ 1420 px ou mais) | "Limpar filtros" na mesma linha, depois do Horário |
| 3 | Digitar `31/12/2026` e `23:59` | valores inteiros visíveis; o ícone do calendário não cobre o texto |
| 4 | Janela mais estreita (ex.: 1260 px) | os grupos quebram **por grupo** (rótulo e campos juntos), sem rolagem horizontal |
| 5 | Turma ou matéria de nome longo | o seletor cresce até o limite; sem sobreposição |
| 6 | Filtrar por data, horário, matéria e status | mesmo resultado de antes |
| 7 | Alunos, Pagamentos, Financeiro, Lembretes e Relatórios | filtros exatamente como antes |
