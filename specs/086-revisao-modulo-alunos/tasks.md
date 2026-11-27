# Tasks: Correções do módulo de Alunos

**Ambiente**: `dotnet test` sem `--no-build`; API na 5099 para a bateria; sem commit/push até o usuário pedir.

## Phase 1: Linha de base
- [X] T001 `dotnet test` verde (899); testes de `AlunosRevisaoTests` vermelhos (8) já registrados.

## Phase 2: US5 e US1 (P1) — e-mail obrigatório e apagar campos
- [X] T002 [US5] `Alunos/Validators`: e-mail e senha obrigatórios no cadastro; e-mail obrigatório na edição ("O campo Email e obrigatorio.").
- [X] T003 [US1] `AlunoService`: cadastro normaliza vazio→nulo; edição: nulo mantém, vazio apaga (CPF, telefones, e-mail do responsável, complemento, bairro, cidade, estado e os do responsável).
- [X] T004 [US5][US1] `frontend/components/alunos/AlunoForm.tsx`: obrigatórios marcados; na edição enviar "" nos opcionais esvaziados.

## Phase 3: US3 (P2) — CPF e valor
- [X] T005 [US3] Validadores: formato do CPF e teto do valor da aula.
- [X] T006 [US3] `AlunoService` grava CPF só com dígitos; `AlunoRepository.ExisteCpfAsync` compara pelos dígitos.

## Phase 4: US2 (P1) — matrícula
- [X] T007 [US2] `Turmas/RegrasDeMatricula.cs` e uso em cadastro de aluno, matrícula em turma e matrícula pelo pacote.

## Phase 5: US4 (P1) — mensalidade
- [X] T008 [US4] `MensalidadeDispatcherService`: pular aluno inativo.

## Phase 6: Testes
- [X] T009 Testes unitários: validadores, apagar/manter, CPF, matrícula (3 caminhos), job (excluído não gera; reativado gera); ajustar os testes existentes ao e-mail obrigatório.
- [X] T010 Bateria: corpos de aluno com e-mail e senha; casos de edição sem e-mail e cadastro sem e-mail/senha.
- [X] T011 `dotnet test` verde; `tsc`, `eslint`, `build` do frontend.

## Phase 7: Verificações e fechamento
- [X] T012 **FR-008 e FR-009 (MUST NOT)**: `git status --porcelain -- database src/SPI.Application/Auth` vazio; ler o diff: nenhum `Remove`/`Delete` físico, nenhuma alteração de pagamentos ou de alunos gravados; diff do formulário sem validação nova em JavaScript.
- [X] T013 API real: bateria inteira; limpeza por IDs e verificação.
- [X] T014 Relatório (resoluções), roteiro de navegador, memória; **sem commit/push**.
- [ ] T015 Conferência no navegador (parte manual).

## Cobertura
| FR | Tarefas |
|---|---|
| FR-001 | T003, T004, T009 |
| FR-002, FR-009 | T002, T009, T010, **T012** |
| FR-003, FR-004 | T007, T009, T013 |
| FR-005 | T005, T006, T009 |
| FR-006 | T005, T009 |
| FR-007 | T008, T009, **T012** |
| FR-008 (MUST NOT) | **T012** |
| FR-010 | T004, T015 |
| SC-001, SC-002 | T011, T013 |
