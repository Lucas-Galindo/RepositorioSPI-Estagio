# Tasks: Validação de entrada do cadastro de aluno

**Ambiente**: `dotnet test` sem `--no-build` (com `--artifacts-path` no scratchpad); sem commit/push até o usuário pedir.

## Phase 1: Linha de base
- [X] T001 `git status --porcelain`; `dotnet test` verde (848).

## Phase 2: Regras compartilhadas
- [X] T002 `src/SPI.Application/Common/ValidationExtensions.cs`: `Cascade(Stop)` aplicado no validador do aluno (não em `SenhaForte`, que é compartilhada com outras telas); novas `TelefoneValido` (`^[0-9 +\-()]+$`, mensagem com o nome do campo) e `EstadoValido` (`^[A-Za-z]{2}$`).

## Phase 3: US1 e US2 (P1)
- [X] T003 [US1] `CadastrarAlunoRequestValidator`: e-mail com `Cascade(Stop)` (NotEmpty→EmailAddress→máx. 150) e senha só validada se informada; e-mail do responsável máx. 150; `MaximumLength` do FR-002 em telefones, número, rua, complemento, bairro, cidade, estado e os campos do responsável.
- [X] T004 [US2] mesmo arquivo: CEP e CEP do responsável com o `Matches` condicionado só a ele (`ApplyConditionTo.CurrentValidator`), `TelefoneValido` nos dois telefones, `EstadoValido` nos dois estados.
- [X] T005 [US1][US2] `AtualizarAlunoRequestValidator`: as mesmas regras de tamanho/formato nos campos enviados; CEP "" recusado (a regra assimétrica "só se algum veio" não muda); e-mail do responsável com formato e máx. 150.
- [X] T006 [P] `tests/SPI.Application.Tests/Alunos/AlunoValidatorsTests.cs`: cada limite (no limite passa, +1 falha), e-mail inválido/sem senha → erro de validação (não exceção), CEP vazio, telefone com letras e válido com máscara "(11) 99999-0000", estado "SP"/"sp" ok e "Sao Paulo" falha, vazio/nulo ok, aluno antigo sem endereço editável, responsável mesmo endereço.
- [X] T007 `dotnet test` verde.

## Phase 4: Verificações "MUST NOT", validação e fechamento
- [X] T008 **FR-007 (MUST NOT)**: `git status --porcelain -- frontend database src/SPI.Infrastructure` sem alterações; ler o diff dos validadores: nenhuma mudança nas regras de CPF, senha (`SenhaForte` só ganha Cascade), nome, valor da aula e menor de idade; `AlunoService` intacto (`git diff -- src/SPI.Application/Alunos/Services` não inclui esta spec).
- [X] T009 API real (bateria `AlunosTests`, `roda80.ps1`): os 15 casos passam; limpeza por IDs e contagens iguais à linha de base; API parada.
- [X] T010 Relatório `docs/relatorios/<data>-validacao-entrada-aluno.md`, hook `revisao-codigo`, memória; **sem commit/push**; atualizar card [IA] Alunos.

## Phase 5: Convergência (análise de 2026-11-26)
- [X] T011 [US1] FR-001: e-mail do responsável inválido recusado no cadastro e na edição, de menor ou não (T005 estava marcada sem isso).
- [X] T012 [US1] FR-009: e-mail do responsável volta a ser obrigatório para menor no cadastro; testes nos dois validadores.

## Cobertura
| FR | Tarefas |
|---|---|
| FR-001 | T002, T003, T005, T006, T009 |
| FR-002 | T003, T005, T006, T009 |
| FR-003 | T004, T005, T006 |
| FR-004 | T002, T004, T006 |
| FR-005 | T002, T004, T006 |
| FR-006 | T003 (recusa no validador, antes do serviço), T009 |
| FR-007 (MUST NOT) | **T008** |
| FR-008 | T002–T005, T006 |
| FR-009 | T012 |
