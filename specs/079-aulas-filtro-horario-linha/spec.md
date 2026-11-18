# Feature Specification: Filtros da Lista de Aulas na Mesma Linha (Horário junto dos demais)

**Feature Branch**: `079-aulas-filtro-horario-linha`

**Created**: 2026-11-12

**Status**: Draft

**Input**: Card do Trello "Filtro aba Aulas" (Backlog): "Reposicionar o filtro horário para ficar na mesma linha que os demais". Ajuste visual pontual pedido pelo usuário em 2026-11-12; o usuário valida no navegador.

## Contexto (estado atual, lido do código)

- A lista de Aulas (spec 074) tem uma barra de filtros que quebra de linha quando falta espaço: três seletores (Status, Turma, Matéria), o grupo **Data** (rótulo, "de", "a", "até") e o grupo **Horário** (mesma forma), além do botão "Limpar filtros" (só aparece com algum filtro ativo).
- Cada campo de data e de hora ocupa até 140 px, e cada seletor até 180 px. Somados, os filtros pedem cerca de 1200 px, mais do que cabe na área de conteúdo da tela (no máximo cerca de 1108 px com a barra lateral). Por isso o grupo **Horário cai para uma segunda linha em qualquer tamanho de janela**.
- Os campos de data e de hora são os componentes próprios do sistema (máscara `dd/mm/aaaa` e `HH:mm`, spec 069/070); a hora só precisa mostrar cinco caracteres.
- As mesmas classes de CSS dos filtros são usadas em outras listas (Alunos, Turmas, Pagamentos, etc.), então qualquer mudança global nelas mexeria nessas telas.

## Clarifications

### Session 2026-11-12

- Q: O ajuste é só visual, no frontend? → A: Sim. Nenhum filtro, consulta ou regra muda; só o tamanho dos campos da lista de Aulas.
- Q: Quem valida no navegador? → A: O usuário (pedido explícito). A verificação por mim fica em compilação, tipos, lint e leitura do diff; a conferência visual é uma tarefa manual.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver todos os filtros da lista de Aulas na mesma linha (Priority: P1)

Como professora, quero que os filtros Status, Turma, Matéria, Data e Horário apareçam lado a lado numa linha só, para filtrar as aulas sem a barra ocupar duas linhas e sem o Horário "perdido" embaixo.

**Why this priority**: É o pedido do card e a única mudança desta spec.

**Independent Test**: Abrir a lista de Aulas numa janela com a área de conteúdo de pelo menos 1000 px (janela de cerca de 1320 px com a barra lateral) e conferir que Status, Turma, Matéria, Data (de/até) e Horário (de/até) estão na mesma linha, com os valores digitados inteiros visíveis (por exemplo `31/12/2026` e `23:59`).

**Acceptance Scenarios**:

1. **Given** a lista de Aulas aberta com a área de conteúdo de 1000 px ou mais, **When** a tela carrega, **Then** os cinco filtros ficam na mesma linha.
2. **Given** a área de conteúdo de 1100 px ou mais e algum filtro ativo, **When** aparece o botão "Limpar filtros", **Then** ele fica na mesma linha, depois do Horário.
3. **Given** a área de conteúdo mais estreita que 1000 px, **When** a tela carrega, **Then** os filtros quebram de linha **por grupo** (o rótulo e os dois campos de Data, ou de Horário, continuam juntos), sem barra de rolagem horizontal.
4. **Given** qualquer largura, **When** a professora digita `31/12/2026` na data ou `23:59` na hora, **Then** o valor inteiro aparece, sem ser cortado nem coberto pelo botão do calendário.
5. **Given** os filtros preenchidos como antes, **When** ela filtra, **Then** a lista traz exatamente o mesmo resultado de antes (nenhuma regra mudou).

---

### Edge Cases

- **Janela estreita (a barra lateral e a largura mínima do app ocupam parte da tela)**: abaixo de 1000 px de conteúdo os grupos quebram como hoje; é o comportamento previsto, não um defeito.
- **Nomes longos de turma ou de matéria**: o seletor correspondente cresce até um limite; se estourar a linha, quebra como hoje.
- **Modo escuro e modo claro**: a aparência é a mesma de hoje (só tokens do tema), só mais compacta.
- **Outras telas com filtros** (Alunos, Turmas, Pagamentos, Lembretes, Financeiro, Relatórios): ficam exatamente como estão.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Na lista de Aulas, os filtros Status, Turma, Matéria, Data (de/até) e Horário (de/até) MUST caber numa só linha sempre que a área de conteúdo tiver **1000 px ou mais**; com **1100 px ou mais**, o botão "Limpar filtros" também MUST ficar na mesma linha.
- **FR-002**: Com menos espaço, os filtros MAY quebrar de linha, mas **por grupo** (o rótulo e os dois campos de Data, ou de Horário, não se separam) e MUST NOT gerar rolagem horizontal da página.
- **FR-003**: Os campos MUST mostrar o valor completo no maior caso: data `31/12/2026` e hora `23:59`, sem corte e sem o botão do calendário cobrindo o texto.
- **FR-004**: O ajuste MUST NOT mudar o comportamento dos filtros: nenhum estado, nenhuma consulta à API, nenhuma ordem de campos nem nenhum texto de filtro muda.
- **FR-005**: O ajuste MUST NOT alterar o visual de **nenhuma outra tela**: as regras de CSS existentes dos filtros e dos campos de data e hora MUST NOT ser modificadas; as novas regras valem só para a barra da lista de Aulas.
- **FR-006**: O ajuste MUST usar só os tokens de tema existentes (nenhuma cor nova) e manter claro e escuro iguais ao de hoje.

### Key Entities

Nenhuma (ajuste visual, sem dados).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Com 1000 px de largura de conteúdo, a professora vê os cinco filtros na mesma linha (conferência visual do usuário no navegador).
- **SC-002**: Com 1100 px ou mais e um filtro ativo, "Limpar filtros" também está na mesma linha.
- **SC-003**: Nenhum filtro muda de resultado: os testes automatizados, o `tsc` e o `eslint` continuam passando e o diff do TypeScript não altera nenhuma lógica.
- **SC-004**: Nenhuma outra tela muda: o diff do CSS só acrescenta regras novas (nenhuma regra existente é alterada ou removida).

## Assumptions

- **Largura de referência**: a área de conteúdo tem no máximo cerca de 1108 px (limite da tela com a barra lateral); em janelas menores ela encolhe junto. Os números 1000 e 1100 px acima são as metas de projeto e são conferidos pelo usuário no navegador.
- **Escopo**: só a lista de Aulas; os demais filtros do sistema ficam como estão.
- **Sem mudança de textos**: rótulos e opções dos filtros continuam os mesmos.
- **Fora de escopo**: layout para celular e qualquer mudança de comportamento dos filtros.
