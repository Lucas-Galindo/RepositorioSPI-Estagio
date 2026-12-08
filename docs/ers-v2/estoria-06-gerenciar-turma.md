# Estória 6: Gerenciar Turma


**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** implementada

COMO professora, quero gerenciar minhas turmas (listar, buscar, cadastrar, alterar e excluir), para organizar meus alunos em grupos de atendimento coletivo.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Campos: Nome da turma, Professor (automático), Tipo da turma (Mensalidade ou Pacote), Matéria (opcional, no máximo uma) e, para turma de Pacote, Data de início e Data de fim. O tipo não muda depois de criada; a data de início não muda depois de preenchida. <!-- spec 006 FR-001; spec 063; spec 075 FR-001, FR-002; código: TurmaForm.tsx -->
   - O servidor recusa matéria inexistente ou inativa ao criar ou trocar o vínculo. <!-- spec 075 FR-003 -->
   - A turma de Pacote é fechada: depois da data de início, não aceita novos alunos. <!-- spec 063 -->
2. Relação N:N com Alunos via ALUNOS_TURMA. O vínculo é feito por uma ação dedicada ("Vincular" e "Remover") na tela de detalhes da turma, não pelo formulário de cadastro; vincular aluno já vinculado ou desvincular quem não está vinculado é recusado. <!-- spec 006 FR-002, FR-003; spec 086 (regras de matrícula); código: turmas/[id]/page.tsx. A v1.4 mostrava no protótipo caixas de seleção de alunos no cadastro -->
3. Status referente a situação da turma (Ativa ou inativa)
4. Entidades do contexto: Turma, ALUNOS_TURMA, Alunos, Aula.

**Fluxo de Listagem/Busca**

5. Professora acessa "Turmas" e visualiza a lista, podendo buscar por nome e filtrar por status (todos, Ativo, Inativo) e por matéria (todas, sem matéria ou uma matéria). Por padrão a lista traz turmas ativas e inativas juntas. <!-- spec 006 FR-004; specs 073 e 076 -->

**Fluxo de Alteração:**

6. Professora seleciona uma turma e edita o Nome, a Matéria (remover a matéria desvincula) ou os Alunos vinculados, salvando as alterações. <!-- spec 006 FR-005, FR-002; spec 075 FR-002 -->
   - **Saída de aluno de turma de Pacote:** o botão "Registrar saída" mostra um resumo (aulas consumidas, valor devido pelo consumo, valor já pago informado pela professora e a diferença). Ao confirmar, o aluno sai da turma e do pacote; se pagou menos do que consumiu, o sistema gera uma conta a receber Pendente com a diferença; se pagou mais, nada é devolvido. A saída não pode ser desfeita. "Remover" continua disponível como simples desvinculação. <!-- spec 078 -->

**Fluxo de Exclusão:**

7. Professora seleciona "Excluir" em uma turma e confirma; o sistema altera o Status para "Inativa" (exclusão lógica), preservando o histórico de aulas associadas e os vínculos de alunos. <!-- spec 006 FR-006 -->
8. Na turma inativa, "Reativar" devolve a turma a Ativa. <!-- spec 026 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Turma, Professor, AlunoTurma, Aluno, Materia, Aula, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: turma, professor, alunos_turma, alunos, materias, aula.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Turmas (lista)]

[SUBSTITUIR POR PRINT ATUAL: Cadastrar nova turma]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da turma (Alunos vinculados, Vincular, Registrar saída)]
