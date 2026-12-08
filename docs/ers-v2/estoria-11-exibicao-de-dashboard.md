# Estória 11: Exibição de Dashboard de Alunos

<!-- ERS v1.4, p. 30 a 32. Fase 2, Lote 5: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA · **Situação:** parcial (a Home mostra parte dos indicadores; os demais só existem na API)

COMO professora, quero visualizar um dashboard com indicadores resumidos do meu negócio, para acompanhar rapidamente minha rotina pedagógica e financeira.

## Especificação do Requisito

**Fluxo básico:**

1. Professora se autentica e é redirecionada ao Dashboard (Home). <!-- código: dashboard/page.tsx; Estória 7 -->
2. O sistema consulta e consolida, em tempo real, para um período (padrão: mês corrente) e, opcionalmente, para um aluno: total de aulas agendadas, total de alunos ativos, alunos atendidos, total de turmas ativas, valor pendente de recebimento, valor recebido no período, próximas aulas e lembretes pendentes. Os valores são calculados no servidor. <!-- spec 011 FR-001, FR-004; spec 071 FR-003, FR-004 -->
   - "Alunos atendidos" conta os alunos com presença em aula realizada no período. <!-- spec 071 FR-002; spec 096 -->
   - Se só a data final for informada, o período começa no 1º dia do mês dela; se só a inicial, termina um mês depois, menos um dia. <!-- spec 071 FR-005 -->
3. A Home exibe: "Próxima aula", "Alunos atendidos" (com presença em aula no período), "Recebidos no período" (contas a receber pagas no período), a "Agenda da semana" (clicar numa aula abre um pop-up de detalhes, sem editar) e a seção "Pacotes de aulas" (indicadores e lista de renovação; aulas dadas, restantes e estado de cada pacote), com filtro por aluno e por período. Os demais indicadores do passo 2 só existem na API. <!-- spec 011 FR-002, FR-003; specs 058, 061, 071; código: dashboard/page.tsx -->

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
    class Pagamento {
        +int Id
        +int AlunoId
        +string? Descricao
        +int? FormaPagamentoId
        +int? CategoriaReceitaId
        +DateOnly DataVencimento
        +DateOnly? DataPagamento
        +DateOnly? Competencia
        +decimal ValorFinal
        +string Status
        +string? Observacoes
        +byte[]? ArquivoConteudo
        +string? ArquivoNomeOriginal
        +string? ArquivoTipoMime
        +int? ArquivoTamanhoBytes
        +DateTime? ArquivoDataUpload
        +int? VinculoCobrancaId
        +bool LembreteVencimentoEnviado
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
    Aluno "1" --> "0..*" Pagamento
    Aluno "1" --> "0..*" VinculoCobranca
    Turma "0..1" --> "0..*" Aula
    VinculoCobranca "0..1" --> "0..*" Pagamento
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
    PAGAMENTO {
        int id PK
        int aluno_id FK
        varchar(255) descricao "opcional"
        int forma_pagamento_id FK "opcional"
        int categoria_receita_id FK "opcional"
        date data_vencimento
        date data_pagamento "opcional"
        date competencia "opcional"
        decimal(10_2) valor_final
        varchar(20) status
        text observacoes "opcional"
        mediumblob arquivo_conteudo "opcional"
        varchar(255) arquivo_nome_original "opcional"
        varchar(100) arquivo_tipo_mime "opcional"
        int_unsigned arquivo_tamanho_bytes "opcional"
        datetime arquivo_data_upload "opcional"
        int vinculo_cobranca_id FK "opcional"
        tinyint(1) lembrete_vencimento_enviado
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
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    VINCULO_COBRANCA |o..o{ PAGAMENTO : "vinculo_cobranca_id"
    ALUNOS ||..o{ VINCULO_COBRANCA : "aluno_id"
    TURMA |o..o{ VINCULO_COBRANCA : "turma_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Home (Dashboard)]

[SUBSTITUIR POR PRINT ATUAL: Home, seção "Pacotes de aulas"]

Observação sobre o protótipo da v1.4 (p. 32): a imagem que a v1.4 colocava sob esta estória é a tela "Alunos" (lista com busca por nome, RA ou matéria), que não é o Dashboard; ela pertence à Estória 2 e foi removida daqui. <!-- inconsistência registrada em rastreio.md -->
