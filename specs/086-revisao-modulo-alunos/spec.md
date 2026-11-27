# Feature Specification: Correções do módulo de Alunos

**Feature Branch**: `086-revisao-modulo-alunos`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa 003 (alunos), 056/057 (cobrança por aluno e mensalidade), 063 (turma de pacote), 080 e 081.
**Input**: Card [IA] Alunos em revisão; erros E1–E9 em `docs/relatorios/2026-11-26-revisao-alunos.md`.

## Clarifications

### Session 2026-11-26
- Q: Mensalidade de aluno excluído continua sendo gerada; o que deve acontecer? → A: Pausar enquanto excluído; o vínculo fica guardado e a cobrança volta na reativação. Cobranças já geradas não mudam.
- Q: Se a professora apagar o e-mail do aluno? → A: Recusar e avisar; ela pode trocar, não apagar. É obrigatório ter e-mail.
- Q: O que significa "obrigatório"? → A: Obrigatório e com senha: todo cadastro novo exige e-mail e senha; na edição o e-mail não pode ficar vazio, e alunos antigos sem e-mail precisam informar um ao serem editados.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Apagar um dado apaga de verdade (Priority: P1)

Ao esvaziar um campo opcional e salvar, o dado some.

**Why this priority**: o sistema diz que salvou e não salvou.
**Independent Test**: editar um aluno, esvaziar telefone e complemento, salvar e reabrir.

**Acceptance Scenarios**:
1. **Given** um aluno com telefone, complemento, bairro, cidade, estado e CPF, **When** a professora esvazia e salva, **Then** os campos ficam vazios.
2. **Given** um campo obrigatório (nome, CEP, rua, número), **Then** esvaziar continua sendo recusado ou ignorado como hoje.

### User Story 2 - Turma e matrícula respeitam as regras (Priority: P1)

O cadastro de aluno segue as mesmas regras de matrícula da tela de turmas.

**Acceptance Scenarios**:
1. **Given** uma turma de pacote, **When** a professora cadastra o aluno escolhendo-a, **Then** é recusado com a explicação e nada é gravado.
2. **Given** uma turma excluída, **Then** o cadastro e a matrícula são recusados.
3. **Given** um aluno excluído, **When** tenta matriculá-lo, **Then** é recusado.

### User Story 3 - CPF e valor da aula sem erro (Priority: P2)

**Acceptance Scenarios**:
1. **Given** um aluno com CPF, **When** cadastram o mesmo número com ou sem pontuação, **Then** 409.
2. **Given** CPF com letras ou símbolos fora do formato, **Then** 400. CPF vazio vale como "sem CPF".
3. **Given** valor da aula acima de 99.999.999,99, **Then** 400 com a explicação.

### User Story 4 - Aluno excluído não gera mensalidade (Priority: P1)

**Acceptance Scenarios**:
1. **Given** um aluno excluído com mensalidade ativa, **When** chega o dia da geração, **Then** nenhuma cobrança nova é criada para ele.
2. **Given** o aluno reativado, **Then** a próxima geração volta a cobrar; os meses em que esteve excluído não são cobrados depois.

### User Story 5 - Todo aluno tem e-mail de login (Priority: P1)

**Acceptance Scenarios**:
1. **Given** um cadastro novo sem e-mail ou sem senha, **Then** é recusado dizendo qual falta.
2. **Given** a edição, **When** o e-mail vai vazio, **Then** é recusada com "O campo Email e obrigatorio." e nada muda.
3. **Given** um aluno antigo sem e-mail, **When** é editado, **Then** só salva depois de informar um e-mail livre.
4. **Given** a edição com outro e-mail livre, **Then** troca.

### Edge Cases

- Dado antigo com CPF pontuado continua sendo reconhecido como repetido.
- Aluno já matriculado numa turma antes destas regras permanece como está.
- Reativar o aluno devolve a possibilidade de matricular.
- Criar pacote que matricula um aluno excluído em turma de pacote também é recusado.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: Esvaziar CPF, telefones, e-mail do responsável, complemento, bairro, cidade ou estado na edição MUST remover o valor. Um pedido que não traz o campo MUST continuar sem alterá-lo.
- **FR-002**: A edição MUST recusar e-mail vazio ou ausente, sem alterar nada; trocar por outro e-mail livre continua permitido.
- **FR-009**: O cadastro MUST exigir e-mail e senha (substitui o "opcional" da spec 003 e o cenário "vários sem e-mail" da 080). Alunos já gravados sem e-mail MUST NOT ser alterados automaticamente.
- **FR-010**: O formulário MUST marcar e-mail (cadastro e edição) e senha (cadastro) como obrigatórios.
- **FR-003**: Cadastro com turma MUST aplicar as regras da matrícula: turma de pacote e turma excluída são recusadas antes de gravar qualquer coisa.
- **FR-004**: Matrícula de aluno excluído e matrícula em turma excluída MUST ser recusadas.
- **FR-005**: CPF MUST ser aceito só como 11 dígitos ou no formato 000.000.000-00; a repetição MUST ser conferida pelos dígitos; vazio MUST valer como ausente.
- **FR-006**: Valor da aula acima do limite MUST ser recusado com 400.
- **FR-007**: A geração mensal MUST NOT criar cobrança para aluno excluído, sem desativar nem alterar o vínculo.
- **FR-008 (MUST NOT)**: MUST NOT apagar fisicamente nada, alterar cobranças já geradas nem os dados já gravados; MUST NOT duplicar regra de negócio no frontend; MUST NOT mudar login ou autenticação.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: Os testes de `AlunosRevisaoTests` passam.
- **SC-002**: A bateria sistemática inteira e os testes unitários continuam verdes.

## Assumptions
- A edição de aluno não tem campo de senha (como hoje): aluno antigo que ganha e-mail na edição continua sem senha.
- CPF novo ou editado é gravado só com os dígitos.
- Não há CPF gravado no banco local; em produção podem existir CPFs pontuados, por isso a comparação é pelos dígitos, sem migração de dados.
