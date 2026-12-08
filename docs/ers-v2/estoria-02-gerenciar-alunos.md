# Estória 2: Gerenciar Alunos


**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (cadastro, lista, edição, exclusão e reativação implementados; matéria principal e busca por matéria não implementadas; login do aluno adiado)

COMO professora, quero gerenciar o cadastro dos meus alunos (listar, buscar, cadastrar, alterar e excluir), para manter organizadas as informações de contato e de acesso de cada aluno atendido.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Professora acessa "Alunos" e clica em "Novo aluno".
2. Informa nome completo, CPF (opcional), Telefone do aluno e Email do aluno (obrigatório). <!-- spec 086: e-mail e senha obrigatórios -->
3. Informa a senha do aluno e o Email do Responsável. A senha fica guardada para o login próprio do aluno, que está **adiado**: hoje o aluno não consegue entrar.
4. Informa o Valor da aula (obrigatório) e, se quiser, seleciona a Turma (opcional). Turma de pacote ou turma inativa é recusada. <!-- spec 063, 086 -->
   - Informa também o endereço: CEP, rua e número são obrigatórios; bairro, cidade, estado e complemento são opcionais. Ao digitar o CEP, o sistema preenche o endereço automaticamente (consulta ViaCEP). <!-- código: AlunoForm.tsx -->
   - **Matéria principal: não implementado.** O cadastro do aluno não tem o campo Matéria principal. <!-- decisão 5 em decisoes.md; não há o campo no código -->
5. O sistema valida a unicidade do CPF (quando informado), comparando só os dígitos, e a do e-mail, que não pode já pertencer a outro acesso (professora, aluno ou Administrador). Telefones têm os caracteres e o tamanho validados. <!-- spec 080, 081, 086 -->
6. Confirma o cadastro; o sistema gera automaticamente o RA (único) e define o aluno como Ativo. A geração do RA e o cadastro acontecem juntos: se um falhar, nenhum é gravado. <!-- spec 080 -->

**Fluxo Alternativo — Aluno menor de idade:**

7. Se o aluno for menor de idade, o sistema exige o preenchimento do Telefone e do Email do Responsável antes de permitir salvar o cadastro. O endereço do responsável pode ser informado; a opção "Mesmo endereço do aluno" copia o endereço do aluno. <!-- spec 081, 086; código: AlunoForm.tsx -->

**Fluxo de Listagem/Busca:**

8. A professora acessa "Alunos" e visualiza a lista, podendo filtrar por status (seletor) e buscar por nome ("Buscar por nome...") ou por RA ("Buscar por RA..."). A lista mostra Aluno, RA, Turma(s), Telefone, Valor da aula, Cobrança, Tipo e Status. <!-- spec 003, 068, 072; código: alunos/page.tsx. A v1.4 tinha este passo sob o fluxo de menor de idade -->
   - **Busca por matéria: não implementado.** A lista de alunos busca apenas por nome e RA. <!-- decisão 6 em decisoes.md -->

**Fluxo de Alteração:**

9. A professora seleciona um aluno na lista, abre a ficha, escolhe "Editar", altera os campos permitidos e salva. O e-mail continua obrigatório e não pode ser apagado. <!-- spec 026, 086, 091 -->

**Fluxo de Exclusão (lógica):**

10. A professora seleciona "Excluir" na ficha do aluno e confirma. <!-- spec 026: há confirmação -->
11. O sistema altera o aluno para Inativo, sem remover o registro do banco, preservando o histórico de aulas (via AULA_ALUNOS) e pagamentos vinculados. A cobrança mensal automática ignora alunos excluídos. <!-- spec 086 -->

**Fluxo de Reativação:**

12. Na ficha de um aluno inativo, a professora seleciona "Reativar" e o aluno volta a Ativo. <!-- spec 026 -->

**Frequência:** a frequência exibida do aluno é o número de presenças em aulas realizadas e não excluídas. <!-- spec 096 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aluno, AlunoTurma, Turma, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: alunos, alunos_turma, turma.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Alunos (lista)]

[SUBSTITUIR POR PRINT ATUAL: Cadastrar novo aluno]

[SUBSTITUIR POR PRINT ATUAL: Ficha do aluno (Editar, Excluir, Reativar)]
