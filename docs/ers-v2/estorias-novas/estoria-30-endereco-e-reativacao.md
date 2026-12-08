# Estória 30: Registrar Endereço do Aluno e Reativar Registros Excluídos

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 026, 028, 091; AlunoForm.tsx; botões Reativar nas telas de detalhe -->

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

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
    class Aluno {
        +int Id
        +string Ra
        +string Nome
        +string? Cpf
        +string? TelefoneAluno
        +string? TelefoneResponsavel
        +string? Email
        +string? Senha
        +string? EmailResponsavel
        +decimal ValorAula
        +int Frequencia
        +bool Ativo
        +string? Cep
        +string? Rua
        +string? Numero
        +string? Complemento
        +string? Bairro
        +string? Cidade
        +string? Estado
        +bool ResponsavelMesmoEndereco
        +string? ResponsavelCep
        +string? ResponsavelRua
        +string? ResponsavelNumero
        +string? ResponsavelComplemento
        +string? ResponsavelBairro
        +string? ResponsavelCidade
        +string? ResponsavelEstado
    }
    class Turma {
        +int Id
        +int ProfessorId
        +string Nome
        +bool Ativo
        +TipoTurma Tipo
        +DateOnly? DataInicio
        +DateOnly? DataFim
        +int? MateriaId
    }
    class Materia {
        +int Id
        +string Nome
        +string? Descricao
        +string? Nivel
        +bool Ativo
    }
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Materia "0..1" --> "0..*" Turma
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
    ALUNOS {
        int id PK
        varchar(20) ra UK
        varchar(150) nome
        varchar(14) cpf UK "opcional"
        varchar(20) telefone_aluno "opcional"
        varchar(20) telefone_responsavel "opcional"
        varchar(150) email UK "opcional"
        varchar(255) senha "opcional"
        varchar(150) email_responsavel "opcional"
        decimal(10_2) valor_aula
        int frequencia
        tinyint(1) ativo
        varchar(8) cep "opcional"
        varchar(150) rua "opcional"
        varchar(10) numero "opcional"
        varchar(100) complemento "opcional"
        varchar(100) bairro "opcional"
        varchar(100) cidade "opcional"
        varchar(2) estado "opcional"
        tinyint(1) responsavel_mesmo_endereco
        varchar(8) responsavel_cep "opcional"
        varchar(150) responsavel_rua "opcional"
        varchar(10) responsavel_numero "opcional"
        varchar(100) responsavel_complemento "opcional"
        varchar(100) responsavel_bairro "opcional"
        varchar(100) responsavel_cidade "opcional"
        varchar(2) responsavel_estado "opcional"
    }
    TURMA {
        int id PK
        int professor_id FK
        varchar(100) nome
        int materia_id FK "opcional"
        varchar(20) tipo
        date data_inicio "opcional"
        date data_fim "opcional"
        tinyint(1) ativo
    }
    MATERIAS {
        int id PK
        varchar(100) nome UK
        varchar(255) descricao "opcional"
        varchar(100) nivel "opcional"
        tinyint(1) ativo
    }
    MATERIAS |o..o{ TURMA : "materia_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Cadastro do aluno, seção "Endereço" e endereço do responsável]

[SUBSTITUIR POR PRINT ATUAL: Aluno inativo com o botão "Reativar"]
