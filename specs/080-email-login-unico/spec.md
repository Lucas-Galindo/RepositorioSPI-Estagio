# Feature Specification: E-mail de Login Único e Cadastro de Aluno Atômico

**Feature Branch**: `080-email-login-unico`

**Created**: 2026-11-18

**Status**: Draft
**Specs relacionadas**: complementa specs 003 (alunos) e 007 (autenticação).

**Input**: Card do Trello "Bug: e-mail de login repetido entre perfis (aluno pode tomar o login do Admin) e cadastro de aluno não atômico", encontrado na validação sistemática de 2026-11-18 (bateria `ValidacaoSistematica`).

## Contexto (estado atual, lido do código)

- O login é único para os três perfis: a pessoa informa o e-mail (ou o RA, só aluno) e o sistema descobre o dono procurando **na ordem Professora → Aluno → Admin** (`AutenticacaoService`). Por isso, **dois cadastros com o mesmo e-mail disputam o login**: vence o primeiro da ordem.
- O banco garante e-mail único só para a Professora (`uq_professor_email`). A tabela de alunos não tem índice único de e-mail e o cadastro e a edição de aluno **não checam** o e-mail (só o CPF). A validação mostrou que um aluno cadastrado com o e-mail do Admin (`admin@spi.local`) e uma senha faz o Admin **deixar de entrar** (401) até o aluno ser removido.
- O cadastro de aluno tem dois passos: uma stored procedure grava os dados básicos e gera o RA (ano + semestre + sequencial), e depois o EF grava o endereço num segundo salvamento. Se o segundo passo falha (por exemplo, erro do banco por campo grande demais), **o aluno fica gravado sem endereço** e a resposta é 500 sem o ID: a professora não vê nem consegue apagar o "meio cadastro" (a limpeza da validação achou 8).
- O e-mail do **responsável** (`email_responsavel`) não é login: serve só para lembretes e não entra nesta regra.

## Clarifications

### Session 2026-11-18

- Q: Aluno excluído (inativo) ainda ocupa o e-mail? → A: **Sim.** Reativar um aluno ou uma professora não pode criar uma colisão depois; quem quer reaproveitar o e-mail edita o cadastro antigo.
- Q: A comparação diferencia maiúsculas? → A: **Não** (o login já aceita e-mail com maiúsculas): `Ana@x.com` e `ana@x.com` são o mesmo e-mail.
- Q: E se já existir duplicidade no banco hoje? → A: a migração que cria o índice único **recusa rodar** e lista os e-mails repetidos para a professora corrigir antes (nenhum dado é alterado ou apagado).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Nenhum e-mail de login repetido entre aluno, Professora e Admin (Priority: P1)

Como professora, quero que o sistema recuse um e-mail de aluno que já é usado por outro aluno, pela Professora ou pelo Admin, para que ninguém consiga tomar o login de outra pessoa nem de mim mesma.

**Why this priority**: É a falha grave: um cadastro de aluno derruba o acesso do Admin.

**Independent Test**: Cadastrar um aluno com o e-mail do Admin e uma senha: o sistema recusa com uma mensagem clara e o Admin continua entrando.

**Acceptance Scenarios**:

1. **Given** o Admin com o e-mail `admin@spi.local`, **When** a professora cadastra um aluno com esse e-mail, **Then** o cadastro é recusado (409) com mensagem "e-mail já usado por outro acesso" e **nenhum aluno é criado**.
2. **Given** um aluno com o e-mail `ana@x.com`, **When** outro aluno é cadastrado com `ANA@x.com`, **Then** é recusado (409).
3. **Given** o e-mail da Professora, **When** um aluno é cadastrado ou editado com ele, **Then** é recusado (409).
4. **Given** um aluno **excluído** com o e-mail `ana@x.com`, **When** outro aluno é cadastrado com ele, **Then** é recusado (409); reativar o aluno antigo continua sem colisão.
5. **Given** um aluno cadastrado, **When** a professora o edita **mantendo o próprio e-mail** (ou trocando por um livre), **Then** a edição é aceita; trocando para o e-mail de outro acesso, é recusada (409) e **nada muda**.
6. **Given** dois cadastros de aluno simultâneos com o mesmo e-mail, **When** os dois chegam ao mesmo tempo, **Then** só um é gravado e o outro é recusado (o banco também garante a unicidade entre alunos).
7. **Given** um aluno **sem e-mail** (campo vazio), **When** outro aluno também é cadastrado sem e-mail, **Then** ambos são aceitos (e-mail continua opcional).

---

### User Story 2 - O cadastro de aluno grava tudo ou nada (Priority: P1)

Como professora, quero que um cadastro que deu erro não deixe um aluno pela metade no sistema, para não ter registros fantasmas que eu não vejo nem consigo apagar.

**Why this priority**: Evita lixo no banco e confusão (RA consumido sem aluno útil).

**Independent Test**: Forçar uma falha ao gravar o endereço e conferir que nenhum aluno novo existe e que o número do RA não avançou.

**Acceptance Scenarios**:

1. **Given** um cadastro de aluno cujo endereço falha ao gravar, **When** o erro acontece, **Then** **nenhum** registro do aluno permanece (nem dados básicos, nem matrícula na turma) e o contador de RA volta ao que era.
2. **Given** um cadastro com sucesso, **When** termina, **Then** o aluno aparece completo (dados básicos, endereço e turma) com o RA gerado, como hoje.
3. **Given** um cadastro com turma informada cuja matrícula falha, **When** o erro acontece, **Then** o aluno também não fica gravado.

---

### Edge Cases

- **E-mail com espaços nas pontas**: o mesmo e-mail após remover os espaços.
- **Aluno que muda o e-mail de login para o do Admin na edição**: recusado (409).
- **Professora ou Admin que troquem de e-mail**: fora do escopo desta spec (a Professora e o Admin já têm e-mail único próprio no banco; a troca de e-mail deles por outro de aluno é tratada na validação do lado deles, ver FR-007).
- **E-mail do responsável igual ao de outro login**: permitido (não é login).
- **Falha de rede/banco entre os dois passos do cadastro**: coberta pela atomicidade (História 2).

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: No cadastro de aluno com e-mail, o sistema MUST recusar (409, "Ja existe um acesso com este e-mail.") se o e-mail, comparado sem diferenciar maiúsculas e sem espaços nas pontas, já pertencer a outro **aluno** (ativo ou excluído), à **Professora** (ativa ou excluída) ou a um **Admin**.
- **FR-002**: Na edição de aluno, a mesma regra MUST valer para o e-mail novo, **ignorando o próprio aluno**; manter o e-mail atual MUST continuar aceito.
- **FR-003**: O banco MUST garantir a unicidade de e-mail **entre alunos** (índice único, que aceita vários alunos sem e-mail), para que dois cadastros simultâneos não passem pela checagem da aplicação.
- **FR-004**: A migração que cria o índice único MUST recusar rodar quando já houver e-mail repetido entre alunos, listando-os, **sem alterar nem apagar nada**.
- **FR-005**: O cadastro de aluno MUST ser **atômico**: os dados básicos (com o RA), a matrícula na turma e o endereço MUST ser gravados juntos ou nenhum, e o contador do RA MUST NOT avançar quando o cadastro falha.
- **FR-006**: A recusa por e-mail repetido MUST ocorrer **antes** de qualquer gravação (nenhum aluno criado, nenhum RA consumido).
- **FR-007**: A troca do e-mail da **Professora** (perfil e edição pelo Admin) MUST também recusar (409) um e-mail que já seja de **aluno** ou de **Admin**, para a regra valer nos dois sentidos.
- **FR-008**: O e-mail do responsável MUST NOT entrar nesta regra (nenhuma checagem nem índice nele).
- **FR-009**: O login, o refresh e as demais regras de autenticação MUST NOT mudar (a ordem Professora → Aluno → Admin continua; ela só deixa de ser disputada).

### Key Entities

- **Acesso (login)**: o e-mail de um aluno, da Professora ou do Admin; único entre os três tipos, sem diferenciar maiúsculas.
- **Aluno**: ganha a garantia de e-mail único e o cadastro atômico.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% das tentativas de cadastrar ou editar um aluno com o e-mail de outro aluno, da Professora ou do Admin (qualquer caixa de letras), o sistema recusa com 409 e o login de quem já tinha o e-mail continua funcionando.
- **SC-002**: Em 100% dos cadastros que falham no meio, nenhum aluno novo permanece no banco e o contador do RA permanece igual.
- **SC-003**: Depois da correção, a validação sistemática (testes `Email_duplicado_recebe_409`, `Aluno_com_o_email_do_admin_nao_pode_tomar_o_login_do_admin` e os de campo grande demais, conferindo que não sobra aluno) passa, e os 838 testes existentes continuam passando.
- **SC-004**: A migração roda no banco local sem perder nenhum dado e recusa rodar (com a lista) se houver e-mails repetidos.

## Assumptions

- **Escopo**: só e-mail de login (aluno, Professora, Admin). O CPF já é único e não muda.
- **Aluno excluído** continua ocupando o e-mail (decisão acima); a professora pode editar o cadastro antigo para liberar o e-mail.
- **Sem mudança de tela**: a mensagem do 409 aparece onde o formulário já mostra erros da API.
- **Fora de escopo**: validação de tamanho de campos (card "validação de entrada do cadastro de aluno"), limite de tentativas de login e o que o aluno vê ao entrar.
- **Dependência**: stored procedure `sp_cadastrar_aluno` (RA) existente.
