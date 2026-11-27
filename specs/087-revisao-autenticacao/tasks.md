# Tasks: Correções de sessão e recuperação de senha

**Ambiente**: `dotnet test` sem `--no-build`; API na 5099; sem commit/push até o usuário pedir.

## Phase 1: Linha de base
- [X] T001 `dotnet test` verde (916); `AuthRevisaoTests` vermelhos registrados.

## Phase 2: US2 e US4 (backend)
- [X] T002 [US2] `TentarRevogarAsync` (repositório) e `RefreshAsync`.
- [X] T003 [US4] `AcessoIndisponivelException`, `LoginAsync`, `RefreshAsync`, 403 no `AuthController`.

## Phase 3: US3
- [X] T004 [US3] `InvalidarPendentesAsync` e chamadas (pedir, redefinir, trocar a senha).
- [X] T005 [US3] Limite do "esqueci a senha" por endereço, com mensagem.

## Phase 4: US1 (frontend)
- [X] T006 [US1] `lib/api/sessaoAtiva.ts` e renovação em `lib/api/client.ts`.
- [X] T007 [US1] `AuthContext` usa a sessão ativa; `LoginForm` avisa sessão expirada.

## Phase 5: Testes
- [X] T008 Unitários: uso único, aluno recusado (senha certa e errada, renovação), códigos invalidados.
- [X] T009 Bateria: sessões de teste com a professora/admin; token de aluno assinado; casos do aluno.
- [X] T010 `dotnet test`; `tsc`, `eslint`, `build`; conferir a renovação no navegador de verdade com prazo curto (roteiro automatizado).

## Phase 6: Verificações e fechamento
- [X] T011 **FR-008 (MUST NOT)**: ler o diff: access token nunca em `localStorage`/`sessionStorage`; nenhum log de token ou senha; nenhum `Delete`/`Remove`; prazos e `LimitadorDeLogin` intactos; `git status --porcelain -- database` vazio.
- [X] T012 Bateria inteira; limpeza por IDs e verificação.
- [X] T013 Relatório (resoluções), roteiro de navegador, card de decisão do aluno, memória; **sem commit/push**.
- [ ] T014 Conferência no navegador (parte manual).

## Cobertura
| FR | Tarefas |
|---|---|
| FR-001, FR-002, FR-003 | T006, T007, T010, T014 |
| FR-004 | T002, T008, T012 |
| FR-005 | T005, T012 |
| FR-006 | T004, T008 |
| FR-007 | T003, T008, T009 |
| FR-008 (MUST NOT) | **T011** |
| SC-001, SC-002 | T010, T012 |
