# Quickstart: validar a spec 080

## Pré-requisitos
Migração 29 aplicada **só no banco local, com backup antes**. API na 5099 (`dotnet run --artifacts-path <scratchpad>`); não encerrar a API do usuário (7002). Senhas só por variável de ambiente em processo.

## 1. Automatizado
`dotnet test tests/SPI.Application.Tests` (sem `--no-build`): os 838 testes anteriores + os novos.

## 2. API real (bateria `ValidacaoSistematica`, ver `Limpeza/LEIAME.md`)
| # | Caso | Esperado |
|---|---|---|
| 1 | aluno com o e-mail do Admin | 409 e o Admin continua entrando (`Aluno_com_o_email_do_admin_nao_pode_tomar_o_login_do_admin`) |
| 2 | aluno com e-mail de outro aluno (também em MAIÚSCULAS) | 409 (`Email_duplicado_recebe_409`) |
| 3 | aluno com o e-mail da Professora | 409 |
| 4 | e-mail de aluno **excluído** | 409; reativar o antigo funciona |
| 5 | editar mantendo o próprio e-mail / trocar por livre / trocar por o de outro acesso | 200 / 200 / 409 sem mudar |
| 6 | dois cadastros iguais em paralelo | um 201 e um 409 |
| 7 | vários alunos sem e-mail | todos 201 |
| 8 | Professora trocando o e-mail para o de um aluno ou do Admin (perfil e admin) | 409 |
| 9 | campo grande demais (estado com 3 letras) | erro, **nenhum aluno novo no banco** e RA igual (`Campo_maior_que_a_coluna_...` + conferência pelo banco) |
| 10 | cadastro normal com turma, endereço e responsável | 201 completo, matriculado |
| 11 | login, refresh e logout | iguais aos de antes |

## 3. Banco
`SELECT ultimo_sequencial FROM ra_controle` igual antes e depois de um cadastro que falha; `SHOW INDEX FROM alunos` mostra `uq_alunos_email`; migração rodada duas vezes não dá erro; com e-mail repetido plantado num banco de teste, a migração recusa listando.
