# Tasks: E-mail de login único e cadastro de aluno atômico

**Input**: `specs/080-email-login-unico/` (spec, plan, research, data-model, quickstart). **Ambiente**: `dotnet test` **sem** `--no-build` (com `--artifacts-path` se a API do usuário travar as DLLs); `NODE_OPTIONS=--max-old-space-size=1536` no frontend (nada muda lá); migração **só no banco local, com backup antes**; senhas só por variável de ambiente em processo; e-mails só para srlucasmtg@gmail.com; **sem commit/push até o usuário pedir**.

## Phase 1: Linha de base

- [X] T001 `git status --porcelain` (só `specs/080-*` e a pasta `ValidacaoSistematica` de testes); `dotnet test` com 838 aprovados; backup do banco local fora do repositório (`C:\Users\srluc\SPI-backups`).

## Phase 2: Banco (US1 e US2)

- [X] T002 `database/29_email_login_unico_cadastro_atomico.sql` (novo; cabeçalho no padrão das migrações, só acréscimos, idempotente): (a) pré-checagem de e-mail repetido entre alunos que **para com `SIGNAL`** listando os repetidos, sem alterar nada (FR-004); (b) `uq_alunos_email UNIQUE (email)` só se não existir; (c) `DROP PROCEDURE IF EXISTS sp_cadastrar_aluno` + `CREATE` com os parâmetros de hoje **mais** o endereço, o endereço do responsável e `p_turma_id`, gerando o RA como hoje, inserindo o aluno **com o endereço**, a matrícula se houver turma, `COMMIT`, e `DECLARE EXIT HANDLER FOR SQLEXCEPTION BEGIN ROLLBACK; RESIGNAL; END` (comentário do porquê da procedure). Aplicar no banco local **depois do backup**; conferir o índice, rodar de novo (sem erro) e plantar um e-mail repetido num banco temporário para ver a recusa (ou simular com a consulta de pré-checagem).

## Phase 3: US1 — E-mail único (P1) 🎯 MVP

- [X] T003 [US1] `src/SPI.Application/Common/EmailLoginUnico.cs` (+ `IEmailLoginUnico`): `GarantirLivreAsync(string? email, int? ignorarAlunoId = null, int? ignorarProfessorId = null, ct)`: `Trim()`, ignora vazio; consulta `ObterPorEmailAsync` de aluno, professora e admin (**sem filtrar ativo**); se achar dono diferente do ignorado → `ConflitoException("Ja existe um acesso com este e-mail.")`. Registrar no `ApplicationServiceCollectionExtensions`.
- [X] T004 [US1] `AlunoService`: injetar o verificador (parâmetro opcional como os demais, para os testes antigos); no **cadastro**, chamar antes de qualquer gravação (FR-006); na **edição**, chamar só quando o e-mail mudou (comparação sem caixa) com `ignorarAlunoId: id` (FR-002); gravar o e-mail com `Trim()` e vazio como `null`. **Não** checar `EmailResponsavel` (FR-008).
- [X] T005 [US1] `ProfessorService.AtualizarPerfilAsync` e `AtualizarComoAdminAsync` (e o cadastro inicial): trocar o `ExisteEmailAsync` isolado por `GarantirLivreAsync(email, ignorarProfessorId: ...)` (FR-007); mensagem existente "Ja existe um cadastro com este e-mail." continua para a professora que repete o próprio e-mail de outra professora (se aplicável).
- [X] T006 [P] [US1] Tradução da violação do índice único em 409: no `AlunoRepository`/serviço, a exceção de duplicidade de `uq_alunos_email` vira `ConflitoException("Ja existe um acesso com este e-mail.")` (como o CPF) — conferir como o CPF é tratado hoje e seguir o mesmo caminho.
- [X] T007 [P] [US1] `tests/SPI.Application.Tests/Common/EmailLoginUnicoTests.cs` e testes de `AlunoService`/`ProfessorService` com fakes: e-mail de outro aluno (inclusive em maiúsculas e com espaços), de Admin, da Professora e de aluno **excluído** → 409 e **nenhuma gravação**; editar mantendo o e-mail / trocando por livre → ok; trocando por o de outro → 409 e nada muda; vários sem e-mail → ok; e-mail do responsável repetido → ok; Professora trocando para o de aluno/Admin → 409; login/refresh intactos.

## Phase 4: US2 — Cadastro atômico (P1)

- [X] T008 [US2] `src/SPI.Domain/Repositories/NovoAluno.cs` (novo, só dados) e `IAlunoRepository.CadastrarAsync(NovoAluno, ct)` no lugar de `CadastrarViaProcedureAsync`; `AlunoRepository` chama `sp_cadastrar_aluno` com todos os parâmetros (endereço do responsável nulo quando `ResponsavelMesmoEndereco`).
- [X] T009 [US2] `AlunoService.CadastrarAsync`: um **único** passo atômico (sem o segundo salvamento nem a releitura do meio): monta o `NovoAluno`, chama o repositório e relê o aluno pronto para responder; a turma inexistente continua 404 **antes** de gravar.
- [X] T010 [P] [US2] Ajustar os 5 fakes de `IAlunoRepository` (AlunoServicePacoteIntactoTests, AulaServiceCadastroFakes, AulaServiceFakes, RelatorioServiceHistoricoAlunoTests, VinculoCobrancaFakes) e adicionar teste de `AlunoService`: cadastro completo monta o `NovoAluno` com endereço e turma; responsável no mesmo endereço → campos do responsável nulos; falha do repositório → nada mais é chamado e a exceção sobe; turma inexistente → 404 sem chamar o repositório.
- [X] T011 `dotnet test` (sem `--no-build`) até passar tudo (838 + novos).

## Phase 5: Verificações "MUST NOT", validação e fechamento

- [X] T012 **Verificação dos "MUST NOT" FR-008 e FR-009**: ler `git diff` do `AlunoService`/`ProfessorService`: nenhuma referência a `EmailResponsavel` no verificador nem na checagem (FR-008); `git diff -- src/SPI.Application/Auth src/SPI.Api/Controllers/AuthController.cs` **vazio** e `AutenticacaoService` intacto (FR-009); na API real, login/refresh/logout da bateria `AuthTests` passam sem mudança.
- [X] T013 API real (quickstart §2 e §3) com a bateria `ValidacaoSistematica` (`Email_duplicado_recebe_409`, `Aluno_com_o_email_do_admin_nao_pode_tomar_o_login_do_admin`, os de campo grande demais conferindo que **não sobra aluno** e que o RA não avança, cadastro com turma e responsável) e **limpeza** por IDs ao final; contagens iguais às do início.
- [X] T014 Final: `dotnet test`, build da API; relatório `docs/relatorios/<data>-email-login-unico.md`; texto e link da spec no card; hook `revisao-codigo`; memória do projeto; **sem commit/push**. Atualizar os cards [IA] Alunos e [IA] Autenticação com a nota "corrigido pela spec 080".

## Dependências e ordem

T001 → T002 → (T003 → T004 → T005 → T006 → T007) → (T008 → T009 → T010) → T011 → T012 → T013 → T014.

## Cobertura dos requisitos

| FR | Tarefas |
|---|---|
| FR-001 (recusar e-mail de outro acesso, incluindo excluídos e sem caixa) | T003, T004, T007, T013 |
| FR-002 (edição ignora o próprio) | T004, T007 |
| FR-003 (índice único entre alunos) | T002, T006 |
| FR-004 (migração recusa duplicidade) | T002 |
| FR-005 (cadastro atômico, RA não avança) | T002, T008, T009, T010, T013 |
| FR-006 (recusa antes de gravar) | T004, T007 |
| FR-007 (Professora também checa aluno e Admin) | T005, T007 |
| FR-008 (**MUST NOT** checar o e-mail do responsável) | T004, T007, **T012** |
| FR-009 (**MUST NOT** mudar login e autenticação) | **T012**, T013 |
| SC-001–SC-004 | T007, T011, T013, T002 |
