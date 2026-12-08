# Estória 10: Agendamento

<!-- ERS v1.4, p. 27 a 30. Fase 2, Lote 3: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA · **Situação:** parcial (visão diária/semanal e filtros na Agenda não implementados)

COMO professora, quero visualizar e organizar minha agenda de compromissos, para evitar conflitos de horário e planejar minha rotina de aulas.

## Especificação do Requisito

**Fluxo básico:**

1. Professora acessa a Agenda e visualiza o calendário mensal, navegável entre meses, exibindo todas as aulas cadastradas, com os indicadores Hoje, Agendadas, Realizadas e Canceladas (o mês navegado; "Hoje" reflete sempre o dia atual) e a lista "Próximas aulas do mês". <!-- spec 010 FR-001, FR-002; código: agenda/page.tsx -->
   - **Visão diária/semanal: não implementado.** A Agenda só tem a visão mensal; a agenda da semana aparece na Home (Estória 11). <!-- decisão 7 em decisoes.md; spec 061 -->
2. **Filtros por Status, Turma ou Aluno na Agenda: não implementado.** A Agenda não tem filtros; os filtros estão na tela Aulas (Estória 4). <!-- decisão 7 em decisoes.md; spec 074; spec 010 FR-005 -->
3. Professora clica em uma data vazia para agendar uma nova aula (janela "Agendar aula neste dia"), ou em uma aula existente para ver seus detalhes e editá-la ou excluí-la na própria janela. <!-- spec 010 FR-003, FR-004; código: agenda/page.tsx -->
   - O agendamento rápido serve só para agendar: não tem seção de presença e o botão é sempre "Agendar aula"; a aula nasce "Agendada", mesmo com data passada. A chamada é feita nos detalhes da aula (Estória 8). <!-- spec 064 FR-001, FR-002 -->
   - O agendamento rápido também oferece "Repetir" (série semanal; Estória 4). <!-- spec 077 FR-001 -->

**Fluxo de Validação de Conflito:**

4. Ao cadastrar ou alterar uma aula — seja pelo formulário completo (Estória 4) ou pelo agendamento rápido feito diretamente ao clicar em uma data do calendário — o sistema verifica, com a mesma validação central, se o novo horário se sobrepõe a outra aula ativa e não cancelada da professora no mesmo dia. <!-- spec 005 FR-004; spec 010 FR-003 -->
5. Havendo sobreposição, o sistema impede a confirmação e avisa a professora sobre o conflito de horário, em qualquer um dos dois pontos de entrada.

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
    class Professor {
        +int Id
        +string Nome
        +string Cpf
        +string Email
        +string Senha
        +string? Telefone
        +bool Ativo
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
    class AlunoTurma {
        +int AlunoId
        +int TurmaId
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
    PROFESSOR {
        int id PK
        varchar(150) nome
        varchar(14) cpf UK
        varchar(150) email UK
        varchar(255) senha
        varchar(20) telefone "opcional"
        tinyint(1) ativo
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
    ALUNOS_TURMA {
        int aluno_id PK, FK
        int turma_id PK, FK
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

[SUBSTITUIR POR PRINT ATUAL: Agenda (calendário mensal)]

[SUBSTITUIR POR PRINT ATUAL: Agendar aula (janela sobre o calendário)]

Diferenças do protótipo da v1.4 (p. 30) para a tela atual: <!-- código: agenda/page.tsx, AulaForm.tsx -->
- A janela do protótipo ("Agendar aula", com Matéria, "Turma ou aluno", horários e "Confirmar agendamento") foi substituída pela janela atual, que também tem Data, Descrição e "Repetir"; o botão é "Agendar aula".
