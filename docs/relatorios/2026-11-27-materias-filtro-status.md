# Spec 090 — Filtro de status na lista de Matérias

Data: 2026-11-27. Origem: validação de tela do card "[Frontend] Matérias": o checklist pedia filtro de inativas e a lista só buscava por nome.

- Mudança só em `frontend/app/(app)/materias/page.tsx`: seletor "Status — todos / Ativo / Inativo" (filtrado pelo servidor), "Limpar filtros" e mensagem de vazio própria quando há filtro.
- `tsc`, `eslint` e `build` sem erro. Chrome automatizado, claro e escuro: 16/16; dados de teste limpos e conferidos.
- MUST NOT: sem mudança em servidor, banco ou `package.json`; sem filtro ou ordenação na tela.
- Como conferir à mão: Matérias → escolher "Inativo" mostra só as excluídas.
- Fora desta spec: o aviso flutuante de sucesso usa fonte diferente (`.toast` sem `font-family`).
