# Tasks: Prévia da repetição

- [X] T001 Linha de base (testes unitários) e reprodução na API.
- [X] T002 [US1] Testes do validador em `tests/SPI.Application.Tests/Aulas/RecorrenciaAulaRequestValidatorTests.cs`: data, dia, início e fim ausentes; várias linhas incompletas geram uma mensagem; domingo (0) é aceito; mensagens de matéria e aluno sem nome de campo.
- [X] T003 [US1] [US2] DTO, validadores, `AulaService.cs` e `GeradorSerieAulas.cs`.
- [X] T004 [US1] [US2] `frontend/lib/api/aulas.ts` e `frontend/components/aulas/AulaForm.tsx`.
- [X] T005 Testes unitários, `tsc`, `eslint`, `build`.
- [X] T006 **FR-002 e FR-005 (MUST NOT)**: ler o diff (nenhum `Number("")` na série; cálculo de datas, limite e conflito inalterados; nenhuma regra nova na tela); `git status --porcelain -- src frontend database` sem arquivo novo e sem mudança fora dos arquivos do plano.
- [X] T007 API real e Chrome (claro e escuro): casos em branco em português; dia vazio não gera prévia; domingo escolhido gera; prévia e criação completas continuam; aula única continua; limpeza e verificação.
- [X] T008 Relatório, card, memória; sem commit/push.

## Cobertura
FR-001: T002, T003, T007 · FR-002: T004, **T006**, T007 · FR-003: T004, T007 · FR-004: T002, T003 · FR-005: **T006**
