# Modelo de dados: spec 080

**Migração `database/29_email_login_unico_cadastro_atomico.sql`** (só no banco local, com backup; idempotente; não apaga nem altera dado).

1. **Pré-checagem**: procura e-mail repetido entre alunos (`GROUP BY email HAVING COUNT(*) > 1`); se achar, `SIGNAL SQLSTATE '45000'` listando e **não cria nada** (FR-004).
2. **Índice**: `ALTER TABLE alunos ADD CONSTRAINT uq_alunos_email UNIQUE (email)` (só se ainda não existir). `NULL` pode repetir.
3. **Procedure `sp_cadastrar_aluno`** (DROP + CREATE): mesmos parâmetros de hoje **mais** `p_cep, p_rua, p_numero, p_complemento, p_bairro, p_cidade, p_estado, p_responsavel_mesmo_endereco, p_responsavel_cep, p_responsavel_rua, p_responsavel_numero, p_responsavel_complemento, p_responsavel_bairro, p_responsavel_cidade, p_responsavel_estado, p_turma_id` (nulo = sem turma). Gera o RA como hoje, insere o aluno com o endereço, insere `alunos_turma` se houver turma, `COMMIT`. `DECLARE EXIT HANDLER FOR SQLEXCEPTION BEGIN ROLLBACK; RESIGNAL; END` (comentário explicando por que a lógica fica na procedure: RA atômico).

**Entidades C#**: `Aluno` não muda. Novo `NovoAluno` (Domain, só dados) usado por `IAlunoRepository.CadastrarAsync`.

**Não muda**: `uq_professor_email`, tabela `admin`, `uq_alunos_cpf`, `uq_alunos_ra`.
