# Estória 29: Repetir Aulas e Repor Aula de Aluno

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 056, 063, 077, 093; AulasController.cs (serie, participantes); RecorrenciaAulas.tsx -->

**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero criar de uma vez uma série semanal de aulas e acrescentar a uma aula da turma um aluno de fora da turma (reposição), para não repetir o mesmo cadastro e atender quem precisa repor uma aula.

## Especificação do Requisito

**Fluxo de Repetição (série semanal):**

1. Ao cadastrar uma nova aula, na tela completa ou no agendamento rápido da Agenda, a professora marca "Repetir esta aula toda semana". A opção não existe na edição de uma aula. <!-- spec 077 FR-001 -->
2. Informa a data inicial, os dias da semana (cada um com seu horário de início e de fim) e o término, por número de aulas ou por data final (um ou outro). <!-- spec 077 FR-002 -->
3. O servidor calcula as datas, e a tela mostra uma prévia com cada data, o dia da semana, o horário, se há conflito e o total. A série começa hoje ou depois e tem no máximo 60 aulas. A tela não calcula datas, não detecta conflitos nem conta aulas. <!-- spec 077 FR-003, FR-004, FR-010 -->
4. Se qualquer data conflitar com outra aula ativa da professora, a série inteira é recusada, com as datas em conflito, e nenhuma aula é criada. A criação é atômica: ou todas as aulas (com seus alunos) são criadas, ou nenhuma. <!-- spec 077 FR-005, FR-006 -->
5. Cada aula criada é uma aula comum, "Agendada", com os alunos ativos da turma na hora (ou o aluno da aula individual), e os lembretes da turma são recalculados. Não há vínculo entre as aulas da série: editar e cancelar continuam aula por aula. <!-- spec 077 FR-007 -->
6. Se faltar data inicial, dia ou horário, o servidor recusa com mensagem em português que diz o que falta, e a prévia mostra todas as faltas; a tela não inventa valores (um dia vazio não vira domingo). <!-- spec 093 FR-001 a FR-004 -->

**Fluxo de Reposição:**

7. Nos detalhes de uma aula de turma ainda agendada, a professora acrescenta um aluno de fora da turma. O aluno de reposição aparece na chamada numa seção separada, "Outros alunos", tem direito a presença e falta e entra nas regras de cobrança (Estória 23). <!-- spec 056; spec 063 FR-011, FR-012 -->
8. Só os alunos acrescentados por reposição podem ser removidos individualmente da aula; remover um aluno matriculado na turma é recusado. <!-- spec 056 -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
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
    class AulaAluno {
        +int AulaId
        +int AlunoId
        +bool? Presente
        +string? MotivoNaoRegistro
        +int? VinculoCobrancaId
        +bool Reposicao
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
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AulaAluno
    Turma "0..1" --> "0..*" Aula
    Aula "1" --> "0..*" AulaAluno
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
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
    AULA_ALUNO {
        int aula_id PK, FK
        int aluno_id PK, FK
        tinyint(1) presente "opcional"
        varchar(30) motivo_nao_registro "opcional"
        int vinculo_cobranca_id FK "opcional"
        tinyint(1) reposicao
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
    TURMA |o..o{ AULA : "turma_id"
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Nova aula com "Repetir esta aula toda semana" e a prévia da série]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula com reposição ("Outros alunos")]
