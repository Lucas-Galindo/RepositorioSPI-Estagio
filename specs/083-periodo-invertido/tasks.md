# Tasks: Período invertido

- [X] T001 Linha de base: `dotnet test` verde (878).
- [X] T002 [US1] `src/SPI.Application/Common/Periodo.cs` e `tests/SPI.Application.Tests/Common/PeriodoTests.cs` (invertido, igual, só uma, nenhuma).
- [X] T003 [US1] `src/SPI.Api/Filters/PeriodoValidoAttribute.cs`.
- [X] T004 [US1] Aplicar em Dashboard, Financeiro e Relatórios, declarando `ProducesResponseType(400)`.
- [X] T005 `dotnet test` verde e build da API.
- [X] T006 **FR-003 (MUST NOT)**: `git status --porcelain -- frontend database src/SPI.Infrastructure` sem mudança desta spec; ler o diff dos controllers (só atributos e `using`); nenhum serviço alterado; nenhuma troca de datas no filtro.
- [X] T007 API real: `ConsultasTests` (inclui início = fim e rotas sem datas); limpeza por IDs e verificação.
- [X] T008 Relatório, hook `revisao-codigo`, memória; sem commit/push.

## Convergência (análise de 2026-11-26)
- [X] T009 SC-001: bateria cobre também histórico do aluno, indicadores financeiros e matérias, e o período de um dia (200) — T007 afirmava isso sem o teste existir.

## Cobertura
FR-001: T003, T004, T007 · FR-002: T002, T003 · FR-003: **T006**
