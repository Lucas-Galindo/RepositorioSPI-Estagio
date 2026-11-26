# Spec 080 — E-mail de login único e cadastro de aluno atômico

Data: 2026-11-19. Origem: card de Backlog "Bug: e-mail de login repetido entre perfis ... e cadastro de aluno não atômico", achado pela bateria de validação sistemática.

## O que mudou
- **E-mail único entre aluno, Professora e Admin** (`EmailLoginUnico`): o cadastro e a edição de aluno, e o perfil/edição da Professora, recusam (409 "Ja existe um acesso com este e-mail.") e-mail já usado por outro acesso, mesmo excluído e sem diferenciar maiúsculas. O e-mail do responsável não é checado. Login/refresh/logout não foram tocados.
- **Banco** (`database/29_email_login_unico_cadastro_atomico.sql`, só no banco local, com backup): índice `uq_alunos_email` (a migração recusa listando se já houver repetidos) e `sp_cadastrar_aluno` recriada para gravar aluno + endereço + matrícula numa transação única com ROLLBACK (o RA não avança em falha). Violação do índice vira 409 (`AlunoRepository`).
- **Código**: `NovoAluno` (Domain), `IAlunoRepository.CadastrarAsync` no lugar de `CadastrarViaProcedureAsync`, `AlunoService.CadastrarAsync` em um passo.

## Verificação
- `dotnet test`: 848 aprovados (838 + 10 novos em `Common/EmailLoginUnicoTests`).
- API real + bateria: `Email_duplicado_recebe_409` e `Aluno_com_o_email_do_admin_nao_pode_tomar_o_login_do_admin` passaram; o Admin continua entrando. Falhas restantes da bateria pertencem a outros cards (validação de entrada do aluno → 500 por coluna curta, limite de tentativas de login); `Esqueci_senha...` deu 429 por limite já consumido na execução anterior.
- Limpeza por IDs registrados (19 alunos); contagens de todas as tabelas idênticas à linha de base.
- "MUST NOT": diff de `Auth/` e `AuthController` vazio; nenhuma checagem de e-mail do responsável.

## Pendências
- Migração 29 ainda não aplicada em produção. Sem commit/push (aguardando o usuário).
