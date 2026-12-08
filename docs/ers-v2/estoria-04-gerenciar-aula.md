# Estória 4: Gerenciar Aula

<!-- ERS v1.4, p. 15 a 16. Fase 2, Lote 2: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** implementada (filtro por aluno só na API)

COMO professora, quero gerenciar as aulas cadastradas (listar, buscar, cadastrar, alterar e excluir), para manter o controle de todas as sessões previstas ou realizadas com meus alunos ou turmas.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Professora acessa "Aulas" e clica em "Nova aula".
2. Seleciona a Matéria (obrigatório) e informa a Turma ou, quando não vinculada a turma, o Aluno da aula individual: os dois são mutuamente exclusivos e um deles é obrigatório. Ao escolher uma turma que tem matéria, a matéria da aula é pré-selecionada se a professora ainda não escolheu uma; a troca é livre e o servidor não exige que coincidam. <!-- spec 005 FR-001; spec 075 FR-006, FR-007 -->
3. Informa Descrição (opcional), Data de Início, Hora de Início e Hora de Fim.
4. O sistema valida que a Hora de Fim é posterior à Hora de Início; horário invertido ou igual é recusado. <!-- spec 005 FR-003; spec 097 -->
5. O sistema valida se há conflito de horário com outras aulas ativas e não canceladas da professora no mesmo dia (mesma validação usada na Agenda — Estória 10). <!-- spec 005 FR-004 -->
6. O sistema salva a aula com Status = "Agendada" e associa automaticamente o Professor (professora autenticada). Toda aula nasce "Agendada", inclusive com data passada; a presença não é lançada na criação. Se a aula é de turma, os alunos ativos da turma no momento são associados à aula. <!-- spec 005 FR-002, FR-005; spec 064 (substitui o lançamento retroativo da spec 055 na criação) -->

**Fluxo alternativo — Repetir a aula (série semanal):** <!-- spec 077, 093 -->

6a. Ao criar (e só ao criar), a professora marca "Repetir esta aula toda semana", escolhe os dias da semana (cada um com seu horário de início e fim) e o término por número de aulas ou por data final.
6b. O servidor calcula as datas e a tela mostra uma prévia (data, dia da semana, horário, conflito e total). A série começa hoje ou depois e tem no máximo 60 aulas.
6c. Se qualquer data conflitar, a série inteira é recusada, com as datas em conflito, e nenhuma aula é criada; a criação é atômica. Cada aula da série é uma aula comum, sem vínculo com as outras.

**Fluxo de Listagem/Busca:**

7. Professora acessa "Aulas" e visualiza a lista (Data, Horário, Matéria, Turma/Aluno, Status), podendo filtrar por Status, Turma, Matéria, Data (de/até) e Horário de início (de/até); "Limpar filtros" aparece quando há filtro. Os filtros são aplicados pelo servidor. <!-- specs 074 e 079; código: aulas/page.tsx -->
   - **Filtro por Aluno:** existe só na API (`GET /api/aulas?alunoId=`), não na tela. <!-- spec 005 FR-007 -->

**Fluxo de Alteração:**

8. Professora seleciona uma aula e edita Descrição, Matéria, Data, horários ou Turma, salvando as alterações (repetindo as validações de horário de fim e conflito de agenda). Em aula "Realizada", só a Descrição pode ser alterada. <!-- spec 005 FR-006; spec 055 FR-008, FR-009 (US2 continua valendo) -->

**Fluxo de Exclusão (lógica):** <!-- lacuna da v1.4: o título prometia "excluir", mas a estória não tinha o fluxo -->

9. Nos detalhes da aula, a professora seleciona "Excluir"; o sistema faz a exclusão lógica da aula, sem restringir pelo status atual. <!-- spec 005 FR-008 -->

**Link da aula (opcional):** nos detalhes de uma aula ativa, não cancelada e que ainda não terminou, a professora pode informar, trocar ou remover um link (`http://` ou `https://`, até 500 caracteres). O link fica só na memória do servidor (perde-se se o sistema reiniciar), expira no fim da aula e segue no e-mail do lembrete da turma. <!-- spec 067 -->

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
    class Materia {
        +int Id
        +string Nome
        +string? Descricao
        +string? Nivel
        +bool Ativo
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
    class Professor {
        +int Id
        +string Nome
        +string Cpf
        +string Email
        +string Senha
        +string? Telefone
        +bool Ativo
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
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AulaAluno
    Materia "1" --> "0..*" Aula
    Professor "1" --> "0..*" Aula
    Turma "0..1" --> "0..*" Aula
    Aula "1" --> "0..*" AulaAluno
    Professor "1" --> "0..*" Turma
    Materia "0..1" --> "0..*" Turma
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
    MATERIAS {
        int id PK
        varchar(100) nome UK
        varchar(255) descricao "opcional"
        varchar(100) nivel "opcional"
        tinyint(1) ativo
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
    PROFESSOR {
        int id PK
        varchar(150) nome
        varchar(14) cpf UK
        varchar(150) email UK
        varchar(255) senha
        varchar(20) telefone "opcional"
        tinyint(1) ativo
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
    MATERIAS ||..o{ AULA : "materia_id"
    PROFESSOR ||..o{ AULA : "professor_id"
    TURMA |o..o{ AULA : "turma_id"
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    MATERIAS |o..o{ TURMA : "materia_id"
    PROFESSOR ||..o{ TURMA : "professor_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Aulas (lista com filtros)]

[SUBSTITUIR POR PRINT ATUAL: Nova aula (com "Repetir esta aula toda semana")]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula]

Diferenças do protótipo da v1.4 (p. 16) para a tela atual: <!-- código: aulas/page.tsx, AulaForm.tsx -->
- O protótipo "Agenda mensal e painel operacional" (cartões Hoje, Agendadas, Realizadas e Canceladas; calendário mensal; "Próximas aulas do mês") corresponde hoje à tela Agenda (Estória 10). O painel "Matérias mais lecionadas" não foi encontrado na Agenda. A tela "Aulas" é uma lista com filtros e a ação "Nova aula".
