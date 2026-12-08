# Estória 30: Registrar Endereço do Aluno e Reativar Registros Excluídos


**Classificação:** Básica · **Complexidade de Implementação:** BAIXA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero registrar o endereço do aluno e do responsável com preenchimento pelo CEP e reativar um aluno, uma turma ou uma matéria excluídos por engano, para manter os cadastros completos e não perder o histórico.

## Especificação do Requisito

**Endereço do Aluno e do Responsável:**

1. No cadastro do aluno, a professora informa o endereço: CEP, rua e número são obrigatórios; bairro, cidade, estado e complemento são opcionais. <!-- spec 028 FR-001, FR-002 -->
2. Ao digitar um CEP de 8 dígitos, o sistema consulta o serviço ViaCEP e preenche o endereço, que pode ser ajustado. <!-- spec 028 FR-010 -->
3. Se o aluno é menor de idade, aparece a seção de endereço do responsável, com a opção "Mesmo endereço do aluno" (que usa o do aluno) ou os mesmos sete campos para um endereço próprio. Não aparece para aluno maior de idade, e o endereço do responsável não exige nome nem telefone dele. <!-- spec 028 FR-004 a FR-009 -->
4. A edição de aluno maior de idade não exige endereço do responsável. <!-- spec 091 -->

**Reativação de Registros Excluídos:**

5. Na tela de detalhes de uma Turma, de um Aluno ou de uma Matéria inativos, a professora seleciona "Reativar"; o registro volta a "Ativo" e a tela mostra o novo status na hora. <!-- spec 026 FR-001, FR-003, FR-004 -->
6. A reativação não pede confirmação, não altera nenhum outro dado do registro e não reaplica validações de unicidade (por exemplo, o nome da matéria). Reativar um registro já ativo (por corrida entre abas) não causa erro. <!-- spec 026 FR-002, FR-005, FR-007, FR-008 -->
7. A reativação da professora é feita pelo Administrador (Estória 20), a de vínculo de cobrança segue as regras da Estória 22, e a de lembrete segue a Estória 5. <!-- specs 037, 044 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aluno, Turma, Materia, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: alunos, turma, materias.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Cadastro do aluno, seção "Endereço" e endereço do responsável]

[SUBSTITUIR POR PRINT ATUAL: Aluno inativo com o botão "Reativar"]
