# Estória 8: Registrar Sessão de Aula

<!-- ERS v1.4, p. 22 a 24. Fase 2, Lote 3: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA · **Situação:** implementada

COMO professora, quero registrar a realização de uma sessão de aula (presença dos alunos), para manter atualizada a frequência de cada aluno.

## Especificação do Requisito

**Fluxo Básico**

1. A professora abre os detalhes de uma aula com Status = "Agendada" que já começou. A chamada é feita só nos detalhes da aula (não na Agenda nem no formulário de criação) e só é liberada quando o horário atual for maior ou igual a data + horário de início da aula, comparados juntos. Antes disso, a tela mostra "A chamada ficará disponível a partir das HH:MM de DD/MM/AAAA." e o servidor recusa o registro (409). O relógio é o do servidor. <!-- spec 064 FR-003 a FR-007 (substitui o lançamento na criação da spec 055); spec 008 FR-001 -->
2. O sistema exibe os alunos vinculados à aula (via Turma ou diretamente via AULA_ALUNOS) e, abaixo, os "Outros alunos" (reposição). A professora pode acrescentar à aula de turma ainda agendada um aluno de fora da turma (reposição) e removê-lo; o aluno de reposição aparece marcado. <!-- spec 008; spec 056 -->
3. A professora marca presença ou falta de cada aluno; a marcação explícita de cada um é exigida. <!-- spec 008 FR-002 -->
4. A professora confirma o registro da sessão.
5. O sistema atualiza a frequência dos alunos marcados como presentes (a falta não altera a frequência) e altera o Status da Aula para "Realizada". Para cada presença, gera a cobrança conforme o vínculo de cobrança do aluno: conta a receber Pendente para cobrança por aula, consumo de uma aula do saldo para pacote, e nada avulso para mensalidade; pacote esgotado bloqueia a presença daquele aluno. A frequência exibida do aluno é calculada pelas presenças em aulas realizadas e não excluídas. <!-- spec 008 FR-003 a FR-005; specs 038, 041, 056, 062, 096 -->
   - Uma aula que já tem frequência registrada não aceita nova chamada. <!-- spec 064 FR-009 -->
   - Em aula antiga (início já passado) sem frequência, a professora pode aplicar a chamada da turma nos detalhes, com a frequência e a cobrança de sempre. <!-- spec 064 FR-008 -->

**Fluxo Alternativo - Cancelamento:**

6. Em vez de registrar a sessão como realizada, a professora pode cancelar a aula (botão "Cancelar aula", com confirmação), alterando o Status para "Cancelada"; nesse caso a frequência dos alunos não é alterada. Aula já "Realizada" não pode ser cancelada. Ao cancelar, os lembretes da turma são recalculados. <!-- spec 008 FR-006, FR-007 -->

**Aviso de aula sem frequência:** toda aula "Agendada" cujo término já passou e que não tem frequência registrada gera uma única notificação para a professora (data e horário, matéria, turma ou "Atendimento individual" com o aluno), com o botão "Ir para a aula"; o aviso some quando a frequência é registrada ou a aula é cancelada ou excluída. Aula em andamento não gera aviso. <!-- spec 064 FR-010 a FR-013; specs 059 e 060 (centro de notificações, descrito em estória nova na Fase 3) -->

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
    class VinculoCobranca {
        +int Id
        +int AlunoId
        +int? TurmaId
        +ModalidadeCobranca Modalidade
        +decimal Valor
        +int? AulasIncluidas
        +int? SaldoAulas
        +int? TotalAulasPacote
        +DateOnly? DataInicio
        +DateOnly? DataFim
        +bool Ativo
        +DateTime? SaidaRegistradaEm
    }
    class ModalidadeCobranca {
        <<enumeration>>
        Avulsa
        Mensalidade
        Pacote
        Semestral
        Anual
    }
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AulaAluno
    Aluno "1" --> "0..*" VinculoCobranca
    Turma "0..1" --> "0..*" Aula
    Aula "1" --> "0..*" AulaAluno
    VinculoCobranca "0..1" --> "0..*" AulaAluno
    Turma "0..1" --> "0..*" VinculoCobranca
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
    VINCULO_COBRANCA {
        int id PK
        int aluno_id FK
        int turma_id FK "opcional"
        varchar(20) modalidade
        decimal(10_2) valor
        int aulas_incluidas "opcional"
        int saldo_aulas "opcional"
        tinyint(1) ativo
        datetime saida_registrada_em "opcional"
        int total_aulas_pacote "opcional"
        date data_inicio "opcional"
        date data_fim "opcional"
        varchar(30) chave_avulsa_ativa UK "opcional"
    }
    TURMA |o..o{ AULA : "turma_id"
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    VINCULO_COBRANCA |o..o{ AULA_ALUNO : "vinculo_cobranca_id"
    ALUNOS ||..o{ VINCULO_COBRANCA : "aluno_id"
    TURMA |o..o{ VINCULO_COBRANCA : "turma_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula (chamada liberada)]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da aula (chamada bloqueada antes do início)]

Diferenças do protótipo da v1.4 (p. 24) para a tela atual: <!-- código: aulas/[id]/page.tsx -->
- A tela tem a chamada (Presente/Faltou por aluno), "Cancelar aula", "Editar" e "Excluir", o bloco de reposição e o campo de link da aula; o botão "Registrar como realizada" depende de a chamada estar liberada.
- O painel "Lembretes da turma" não existe nos detalhes da aula, e o canal SMS foi descontinuado: os lembretes são só por e-mail e ficam na tela Lembretes (Estória 5).
