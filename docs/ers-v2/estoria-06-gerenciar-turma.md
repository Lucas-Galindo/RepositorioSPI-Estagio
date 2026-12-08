# Estória 6: Gerenciar Turma

<!-- ERS v1.4, p. 18 a 20. Fase 2, Lote 2: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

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

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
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
    class Professor {
        +int Id
        +string Nome
        +string Cpf
        +string Email
        +string Senha
        +string? Telefone
        +bool Ativo
    }
    class AlunoTurma {
        +int AlunoId
        +int TurmaId
    }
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
    class Materia {
        +int Id
        +string Nome
        +string? Descricao
        +string? Nivel
        +bool Ativo
    }
    class Aula {
        +int Id
        +string? Descricao
        +int MateriaId
        +int ProfessorId
        +int? TurmaId
        +DateOnly DataInicio
        +TimeOnly HoraInicio
        +TimeOnly HoraFim
        +string Status
        +bool Ativo
        +DateTime? FrequenciaRegistradaEm
    }
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AlunoTurma
    Turma "1" --> "0..*" AlunoTurma
    Materia "1" --> "0..*" Aula
    Professor "1" --> "0..*" Aula
    Turma "0..1" --> "0..*" Aula
    Professor "1" --> "0..*" Turma
    Materia "0..1" --> "0..*" Turma
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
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
    PROFESSOR {
        int id PK
        varchar(150) nome
        varchar(14) cpf UK
        varchar(150) email UK
        varchar(255) senha
        varchar(20) telefone "opcional"
        tinyint(1) ativo
    }
    ALUNOS_TURMA {
        int aluno_id PK, FK
        int turma_id PK, FK
    }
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
    MATERIAS {
        int id PK
        varchar(100) nome UK
        varchar(255) descricao "opcional"
        varchar(100) nivel "opcional"
        tinyint(1) ativo
    }
    AULA {
        int id PK
        varchar(255) descricao "opcional"
        int materia_id FK
        int professor_id FK
        int turma_id FK "opcional"
        date data_inicio
        time hora_inicio
        time hora_fim
        varchar(20) status
        tinyint(1) ativo
        datetime frequencia_registrada_em "opcional"
    }
    ALUNOS ||--o{ ALUNOS_TURMA : "aluno_id"
    TURMA ||--o{ ALUNOS_TURMA : "turma_id"
    MATERIAS ||..o{ AULA : "materia_id"
    PROFESSOR ||..o{ AULA : "professor_id"
    TURMA |o..o{ AULA : "turma_id"
    MATERIAS |o..o{ TURMA : "materia_id"
    PROFESSOR ||..o{ TURMA : "professor_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Turmas (lista)]

[SUBSTITUIR POR PRINT ATUAL: Cadastrar nova turma]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da turma (Alunos vinculados, Vincular, Registrar saída)]

Diferenças do protótipo da v1.4 (p. 20) para a tela atual: <!-- código: TurmaForm.tsx, turmas/[id]/page.tsx -->
- O formulário tem "Tipo da turma", "Matéria (opcional)" e, no Pacote, as datas de início e fim; a seção "Alunos da turma" com caixas de seleção não está no formulário: os alunos são vinculados nos detalhes da turma.
