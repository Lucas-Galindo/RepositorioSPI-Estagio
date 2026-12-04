# Tasks: Período invertido nas listas

- [X] T001 Linha de base (testes unitários) e reprodução na API.
- [X] T002 [US1] Testes em `tests/SPI.Application.Tests/Api/PeriodoNasListasTests.cs` (falham antes da correção).
- [X] T003 [US1] Atributo nas três ações `Listar`.
- [X] T004 [US2] Totais e contagem nas três telas.
- [X] T005 Testes unitários, `tsc`, `eslint`, `build`.
- [X] T006 **FR-002 e FR-004 (MUST NOT)**: ler o diff (só atributos nos controllers; nenhuma comparação de datas nas telas; serviços, repositórios e banco sem mudança); `git status --porcelain -- src frontend database` sem arquivo novo.
- [X] T007 API real: invertido 400 nas três listas e nos relatórios com período; igual, uma data e nenhuma com a mesma contagem de antes.
- [X] T008 Chrome, claro e escuro: nas três telas, mensagem, totais "—", sem contagem, correção traz a lista de volta; Home e Agenda sem 400; limpeza e verificação.
- [X] T009 Relatório, card, memória; sem commit/push.

## Cobertura
FR-001: T002, T003, T007, T008 · FR-002: T002, **T006**, T007 · FR-003: T004, T008 · FR-004: **T006**
