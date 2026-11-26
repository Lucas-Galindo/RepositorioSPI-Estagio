# Pesquisa técnica: e-mail de login único e cadastro atômico (spec 080)

## R1 — Onde checar o e-mail

- **Decisão**: `EmailLoginUnico.GarantirLivreAsync(email, ignorarAlunoId?, ignorarProfessorId?)` consulta as três tabelas pelos repositórios já existentes (`ObterPorEmailAsync` de aluno, professora e admin — nenhum filtra `Ativo`, então excluídos contam) e lança `ConflitoException("Ja existe um acesso com este e-mail.")`.
- **Sem diferenciar maiúsculas**: as colunas usam o collation `utf8mb4_unicode_ci`, então a comparação do banco já ignora caixa; o verificador só faz `Trim()`.
- **Alternativa rejeitada**: regra no validador FluentValidation (precisa de banco e de ignorar o próprio aluno; ficaria acoplado).

## R2 — Unicidade entre alunos no banco (corrida)

- **Decisão**: `UNIQUE (email)` em `alunos` (MySQL aceita vários `NULL`). A aplicação traduz a violação do índice em 409, como já faz com o CPF.
- **Por quê**: dois cadastros simultâneos passam pela checagem da aplicação ao mesmo tempo; só o índice fecha a corrida. Entre perfis diferentes o banco não pode garantir (tabelas distintas); lá vale a checagem da aplicação.
- **Segurança da migração**: antes de criar o índice, um `SELECT` procura e-mails repetidos; se houver, a migração **para com `SIGNAL`** listando-os (nada é alterado). Idempotente (só cria se o índice não existe).

## R3 — Por que NÃO envolver a procedure numa transação do EF

- A procedure `sp_cadastrar_aluno` já abre a própria transação (`START TRANSACTION`) e dá `COMMIT`. No MySQL, `START TRANSACTION` dentro de uma transação aberta faz **commit implícito** da externa; logo uma transação do EF em volta **não daria atomicidade** (o aluno já estaria confirmado antes do endereço).
- **Decisão**: fazer o cadastro inteiro **dentro da procedure**: ela recebe também o endereço e a turma, insere o aluno **já com o endereço**, insere a matrícula (se houver turma) e só então dá `COMMIT`; um `EXIT HANDLER FOR SQLEXCEPTION` faz `ROLLBACK` (desfaz também o incremento do contador de RA) e relança o erro. Hoje a procedure não tem handler: uma falha deixaria a transação aberta até a conexão ser reciclada.
- **Efeito**: um único comando atômico; o serviço deixa de fazer dois salvamentos e de reler o aluno no meio.

## R4 — Edição de aluno e da Professora

- Aluno: antes de gravar, `GarantirLivreAsync(email, ignorarAlunoId: id)` **só se o e-mail mudou** (comparando sem caixa), para não recusar quem mantém o próprio e-mail.
- Professora (perfil e edição pelo Admin): troca o `ExisteEmailAsync` isolado por `GarantirLivreAsync(email, ignorarProfessorId: id)` (cobre aluno e Admin).
- Admin não tem edição de e-mail no sistema (fora de escopo).

## R5 — Normalização

- O e-mail do aluno é gravado com `Trim()`; vazio ou só espaços vira `null` (hoje `""` poderia violar o índice único com outro vazio).

## R6 — Compatibilidade

- `CadastrarViaProcedureAsync` (posicional) vira `CadastrarAsync(NovoAluno)` (um registro com todos os campos). Os 5 fakes de `IAlunoRepository` dos testes são ajustados; o `04_procedures.sql` fica como histórico (a procedure é recriada pela migração 29, como as demais migrações fazem).
