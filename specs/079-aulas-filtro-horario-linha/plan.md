# Implementation Plan: Filtros da lista de Aulas na mesma linha

**Branch**: `079-aulas-filtro-horario-linha` | **Date**: 2026-11-12 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/079-aulas-filtro-horario-linha/spec.md`

## Summary

Compactar a barra de filtros da lista de Aulas para Status, Turma, Matéria, Data e Horário caberem numa só linha (a hora precisa só de `HH:mm`, a data de `dd/mm/aaaa` e o botão do calendário). Abordagem: uma classe nova `filter-bar-compacta` aplicada **só** à barra de Aulas, com regras novas e escopadas (larguras menores dos campos, espaçamento menor), sem tocar nas regras existentes dos filtros usadas por outras telas. Detalhes em [research.md](research.md).

## Technical Context

**Language/Version**: TypeScript, Next.js 16 / React 19 (frontend)

**Primary Dependencies**: nenhuma nova (só CSS e uma classe no JSX)

**Storage**: N/A

**Testing**: `tsc`, `eslint` e `npm run build`; conferência visual feita pelo usuário no navegador ([quickstart.md](quickstart.md))

**Target Platform**: aplicação web (desktop; layout de celular fora de escopo)

**Project Type**: web application (só `frontend/`)

**Performance Goals**: N/A

**Constraints**: nenhuma regra de CSS existente pode mudar (FR-005); só tokens de tema (FR-006); nenhuma lógica de filtro muda (FR-004)

**Scale/Scope**: 1 tela, 1 arquivo TSX e 1 bloco novo de CSS

## Constitution Check

| Princípio | Avaliação |
|---|---|
| I. Exclusão lógica | N/A (sem dados) |
| II. Validação de negócio no backend | ✅ nenhuma regra nova nem duplicada; só aparência |
| III. Sem capacidade configurável sem implementação | ✅ nada configurável novo |
| IV. Autenticação e segredos | N/A |
| V. Documentação como registro | ✅ spec e relatório; nota no card |

**Resultado**: sem violações; nada a justificar. É a correção visual pontual que o fluxo de trabalho da constituição admite, feita ainda assim pelo ciclo completo por pedido do usuário.

## Project Structure

### Documentation (this feature)

```text
specs/079-aulas-filtro-horario-linha/
├── plan.md
├── research.md
├── quickstart.md
├── checklists/requirements.md
└── tasks.md            # /speckit-tasks
```

`data-model.md` e `contracts/` não se aplicam (sem dados nem API).

### Source Code (repository root)

```text
frontend/
├── app/(app)/aulas/page.tsx     # + className "filter-bar filter-bar-compacta" na barra; espaçamento do grupo (gap) menor
└── styles/dashboard.css          # + bloco novo "specs/079" com as regras de .filter-bar-compacta (nenhuma regra existente muda)
```

**Structure Decision**: só frontend; o CSS novo fica logo depois das regras de filtro existentes, no mesmo arquivo.

## Complexity Tracking

Sem violações; nada a justificar.
