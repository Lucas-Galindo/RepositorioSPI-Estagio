# Tasks: Limite de textos em contas

- [X] T001 Linha de base: `dotnet test` verde (872).
- [X] T002 [US1] `Common/ValidationExtensions.cs`: constante `LimiteObservacoes = 2000`.
- [X] T003 [US1] `Pagamentos/Validators` (Registrar e Atualizar): `Descricao` 255, `Observacoes` 2000.
- [X] T004 [US1] `ContasPagar/Validators` (Registrar e Atualizar): `Descricao` 255 com mensagem própria, `Favorecido` 150, `Observacoes` 2000.
- [X] T005 [P] [US1] `tests/SPI.Application.Tests/Financeiro/LimitesDeTextoValidatorsTests.cs`: nos quatro validadores, limite passa e limite+1 falha citando o campo; nulo passa; descrição vazia continua com a mensagem de obrigatória.
- [X] T006 `dotnet test` verde.
- [X] T007 **FR-004 (MUST NOT)**: `git diff` desta spec só nos 4 validadores e em `ValidationExtensions.cs` (ler o diff: nenhuma regra antiga removida além do `WithMessage` trocado; nenhum `Substring`/corte); `git status --porcelain -- frontend database` sem mudança desta spec.
- [X] T008 API real: bateria `PagamentosTests` e `ContasPagarTests`; limpeza por IDs; contagens iguais ao retrato `-Antes`.
- [X] T009 Relatório, hook `revisao-codigo`, memória; sem commit/push.

## Cobertura
FR-001: T003, T005, T008 · FR-002: T004, T005, T008 · FR-003: T003–T005 · FR-004: **T007**
