# Relatório: Filtros da lista de Aulas na mesma linha (spec 079)

**Data**: 2026-11-12 · **Card**: "Filtro aba Aulas" · **Spec**: [specs/079-aulas-filtro-horario-linha/](../../specs/079-aulas-filtro-horario-linha/spec.md)

## O que foi feito

Pedido do card: "Reposicionar o filtro horário para ficar na mesma linha que os demais". A barra de filtros da lista de Aulas (Status, Turma, Matéria, Data e Horário) pedia cerca de 1200 px e a área de conteúdo tem no máximo cerca de 1108 px, então o grupo Horário caía para a segunda linha em qualquer janela. Os campos foram compactados **só nessa barra**:

| Elemento | Antes | Agora |
|---|---|---|
| Campo de hora | até 140 px | 72 px (`23:59` ocupa cerca de 62 px) |
| Campo de data | até 140 px | 124 px (`31/12/2026` mais o botão do calendário ocupa cerca de 117 px) |
| Seletores | até 180 px | 160 px |
| Espaço entre itens da barra | 9 px | 8 px |
| Espaço dentro de Data e Horário | 9 px | 6 px |

Estimativa: soma típica de cerca de 971 px (cabe com 1000 px de conteúdo) e "Limpar filtros" junto a partir de cerca de 1090 px. Os números vêm de métrica de fonte, **não foram medidos no navegador**: a conferência visual é sua (pedido seu), e se algum valor precisar de ajuste fino basta mexer no bloco novo do CSS.

## O que mudou no código

- `frontend/styles/dashboard.css`: bloco **novo** `specs/079` (só `max-width` e `gap`, nenhuma cor) com seletores `.filter-bar-compacta ...`; nenhuma regra existente foi alterada.
- `frontend/app/(app)/aulas/page.tsx`: a barra ganhou a classe `filter-bar-compacta` e o espaço do grupo passou de 9 para 6. Mais nenhuma linha.
- Sem backend, banco ou testes novos.

## Validação

| Verificação | Resultado |
|---|---|
| `tsc`, `eslint`, `npm run build` | 0 problemas / build concluído |
| "MUST NOT" FR-004 (filtros não mudam) | lido o diff do TSX: só a classe e o `gap`; nenhum estado, consulta, rótulo ou opção alterado |
| "MUST NOT" FR-005 (outras telas) | o diff do CSS tem **0 linhas removidas**; só dois arquivos mudam; os 4 seletores novos começam por `.filter-bar-compacta` |
| FR-006 (só tokens) | nenhuma cor (`#`, `rgb`, `hsl`) no bloco acrescentado |
| Conferência visual (SC-001, SC-002) | **pendente, é sua** (tarefa T008, marcada como parte manual): claro e escuro, quickstart §3 |

## Ressalvas honestas

- Em janela no tamanho mínimo do app (1260 px, conteúdo de cerca de 938 px) a barra continua quebrando, agora **por grupo** (rótulo e campos juntos), sem rolagem horizontal; é o comportamento previsto na spec.
- Nomes muito longos de turma ou matéria alargam o seletor (até 160 px) e podem empurrar o Horário para a segunda linha em janelas médias.
- Sem commit nem push, a pedido.
