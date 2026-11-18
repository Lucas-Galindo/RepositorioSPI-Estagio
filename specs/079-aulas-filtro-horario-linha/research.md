# Pesquisa técnica: filtros da lista de Aulas na mesma linha (spec 079)

Decisões tomadas lendo o código atual (2026-11-12). Sem "NEEDS CLARIFICATION".

## R1 — Por que o Horário cai para a segunda linha

- A área de conteúdo tem `padding: 30px 36px` e `max-width: 1180px` (`.content`): no máximo cerca de 1108 px de largura útil; com a janela no mínimo do app (1260 px, barra lateral de 250 px) são cerca de 938 px.
- Larguras de hoje: três seletores (cerca de 140 a 180 px cada), grupo Data (rótulo + dois campos de até 140 px, `.filter-date`) e grupo Horário (rótulo + dois campos também de até 140 px, porque `.filter-date` vem depois de `.time-input { max-width: 90px }` no CSS e vence). Soma ≈ 1200 px (> 1108), então o último grupo quebra em qualquer janela.
- O campo de hora só precisa de `HH:mm` (cerca de 34 px de texto + 28 px de padding); o de data, de `dd/mm/aaaa` (cerca de 69 px de texto + 14 px de padding à esquerda + 34 px à direita para o botão do calendário ≈ 117 px).

## R2 — Escopo: classe nova, regras novas, nenhuma regra existente muda

- **Decisão**: `className="filter-bar filter-bar-compacta"` só na barra de Aulas, e um bloco novo de CSS (depois das regras de filtro existentes, mesmo arquivo) com seletores `.filter-bar-compacta ...` (especificidade maior que as regras globais de uma classe).
- **Por quê**: `.filter-bar`, `.filter-select`, `.filter-input` e `.filter-date` são usadas por Alunos, Matérias, Pagamentos, Financeiro, Lembretes, Relatórios e Dashboard; mudá-las alteraria essas telas (FR-005, SC-004). O diff do CSS fica só com acréscimos.
- **Alternativa rejeitada**: ajustar `.filter-date` e `.time-input` globalmente (mexe em 12 telas).

## R3 — Valores escolhidos (metas de projeto)

| Elemento | Hoje | Compacto | Observação |
|---|---|---|---|
| Campo de hora (`.time-input`) | até 140 px | **72 px** | cabe `23:59` com folga (≈ 62 px) |
| Campo de data (`.filter-date`) | até 140 px | **124 px** | cabe `31/12/2026` + botão do calendário (≈ 117 px) |
| Seletores (`.filter-select`) | até 180 px | **160 px** | cabe "Matéria — todas" (≈ 150 px); nomes mais longos crescem até o limite |
| Espaço entre itens da barra | 9 px | **8 px** | |
| Espaço dentro de cada grupo (rótulo e campos) | 9 px | **6 px** | estilo inline `grupoDeFiltro` do TSX (a única linha de TSX que muda) |

Soma típica ≈ 971 px (seletores ≈ 429 + Data ≈ 297 + Horário ≈ 213 + 32 de espaços): cabe com 1000 px de conteúdo; o botão "Limpar filtros" (≈ 115 px com o espaço) cabe a partir de ≈ 1090 px. Com nomes longos de turma ou matéria a soma pode passar de 1000 px e, se passar da largura, a barra quebra por grupo como hoje (FR-002). Os números são estimativas de métrica de fonte, **não medidas em navegador**; a conferência é do usuário (SC-001, SC-002).

## R3b — Rolagem horizontal e quebra por grupo

- Os grupos já são `inline-flex` com `flex-wrap` e `max-width: 100%`, e a barra é `flex-wrap`: o comportamento de quebra por grupo e sem rolagem horizontal já existe e não muda.

## R4 — Modo escuro, claro e outros temas

- As regras novas só mexem em `max-width` e `gap`: nenhuma cor é tocada (FR-006).

## R5 — Verificação sem navegador

- `tsc`, `eslint` e `npm run build` (ao menos compila e o CSS passa), leitura do diff do TSX (só a classe e o `gap`) e do CSS (só acréscimos); a conferência visual fica como tarefa manual do usuário (`(parte manual)` nas tarefas).
