# Tasks: Limite de tentativas de login

- [X] T001 Linha de base: `dotnet test` verde (885).
- [X] T002 [US1] `LimitadorDeLogin` e testes (`tests/.../Auth/LimitadorDeLoginTests.cs`): limite, expiração, sucesso zera, outro endereço, variações do login, teto por endereço, paralelo.
- [X] T003 [US1] `AuthController.Login` e `Program.cs`.
- [X] T004 `dotnet test` verde e build da API.
- [X] T005 **FR-006 (MUST NOT)**: `git status --porcelain -- frontend database` sem mudança desta spec; ler o diff do `AuthController` (só a ação de login mudou) e confirmar `AutenticacaoService`/recuperação de senha sem diff.
- [X] T006 API real: `AuthTests` e `AuthAprofundadoTests`; limpeza por IDs e verificação.
- [X] T007 Relatório, hook `revisao-codigo`, memória; sem commit/push.

## Cobertura
FR-001: T002, T003, T006 · FR-002: T002 · FR-003: T002 · FR-004: T002, T003 · FR-005: T003 · FR-006: **T005**
