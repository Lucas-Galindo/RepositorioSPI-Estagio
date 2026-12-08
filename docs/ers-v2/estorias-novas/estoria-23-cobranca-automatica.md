# Estória 23: Gerar Cobranças Automáticas

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 038, 039, 041, 052, 056, 062, 063; RegraCobrancaPresenca.cs; MensalidadeDispatcherService; MensalidadeLembreteDispatcherService -->

**Classificação:** Fundamental · **Complexidade de Implementação:** ALTA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero que o sistema decida e gere automaticamente a cobrança de cada presença e de cada mensalidade, de acordo com o vínculo de cobrança do aluno, para não precisar lançar cada valor manualmente.

## Especificação do Requisito

**Fluxo de Cobrança por Presença:**

1. Ao registrar a presença de um aluno numa aula (Estória 8), o sistema decide a cobrança dele, de forma independente para cada aluno, na seguinte ordem: <!-- spec 063 FR-007; spec 038 FR-007; código: RegraCobrancaPresenca -->
   1. **Mensalidade ou plano (Semestral/Anual) válido:** nenhuma cobrança nem consumo de pacote. Um plano só vale se a data da aula estiver entre o início e o fim dele. <!-- spec 062 FR-009 -->
   2. **Pacote aplicável com saldo:** consome 1 aula do saldo, sem gerar conta a receber. O pacote só vale para as aulas do seu grupo (uma turma de pacote, ou as aulas individuais); o grupo é decidido pela turma da aula. <!-- spec 063 FR-008 -->
   3. **Avulsa do contexto da aula:** gera uma conta a receber "Pendente" com o valor do vínculo.
   4. **Pacote aplicável esgotado, sem outra opção:** a presença é barrada ("Pacote esgotado"), sem impedir os demais alunos da aula. <!-- spec 041 FR-005, FR-006, FR-012 -->
   5. **Sem vínculo aplicável:** gera a conta a receber pelo valor da aula do aluno. <!-- spec 038 FR-002 -->
2. Falta não gera cobrança nem consome pacote. <!-- spec 038 FR-008 -->
3. Quando uma presença é cobrada como Avulsa porque o pacote do aluno acabou, a professora vê um aviso informativo. <!-- spec 056 FR-013 -->
4. Cada presença registra qual vínculo foi aplicado, para auditar as aulas dadas por vínculo. <!-- spec 052 FR-004; spec 056 FR-014 -->
5. A regra de decisão existe num único lugar do sistema; a tela nunca decide cobrança. <!-- spec 063 FR-010 -->

**Fluxo de Cobrança Mensal Automática:**

6. O sistema verifica periodicamente (intervalo configurável) se chegou o último dia do mês, às 23h, ou depois. <!-- spec 039 FR-001, FR-008 -->
7. Para cada vínculo de Mensalidade ativo, gera uma conta a receber "Pendente" com o valor do vínculo, na categoria "Mensalidade", com competência do mês que termina, descrição que identifica a mensalidade e o contexto, e vencimento no dia 10 do mês seguinte. <!-- spec 039 FR-002, FR-006, FR-007, FR-012 -->
8. Nunca gera duas cobranças da mesma competência para o mesmo vínculo e não gera para vínculo excluído; a falha de um vínculo não impede os outros. A mensalidade cobra sempre o valor cheio, ainda que o aluno tenha tido menos aulas. <!-- spec 039 FR-004, FR-005, FR-011; spec 052 FR-011 -->
9. Pacote e Avulsa não geram cobrança mensal. <!-- spec 039 FR-009 -->

**Lembrete de vencimento da mensalidade:**

10. Quando um pagamento gerado pelo sistema a partir de um vínculo (mensalidade ou parcela de semestralidade/anuidade) está "Pendente" e o vencimento chega a 5 dias (configurável) ou já passou, o sistema envia um e-mail ao aluno e ao responsável, uma única vez por pagamento, mesmo que o envio falhe. <!-- specs 060 (o lembrete de 5 dias "continua como está") e 062 FR-017 (vale também para as parcelas, com texto geral "pagamento"); código: MensalidadeLembreteDispatcherService; appsettings MensalidadeLembrete:AntecedenciaDias; database/19 -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
    class AulaAluno {
        +int AulaId
        +int AlunoId
        +bool? Presente
        +string? MotivoNaoRegistro
        +int? VinculoCobrancaId
        +bool Reposicao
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
    class ModalidadeCobranca {
        <<enumeration>>
        Avulsa
        Mensalidade
        Pacote
        Semestral
        Anual
    }
    Aluno "1" --> "0..*" Pagamento
    Aluno "1" --> "0..*" AulaAluno
    Aluno "1" --> "0..*" VinculoCobranca
    Aula "1" --> "0..*" AulaAluno
    VinculoCobranca "0..1" --> "0..*" AulaAluno
    VinculoCobranca "0..1" --> "0..*" Pagamento
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
    AULA_ALUNO {
        int aula_id PK, FK
        int aluno_id PK, FK
        tinyint(1) presente "opcional"
        varchar(30) motivo_nao_registro "opcional"
        int vinculo_cobranca_id FK "opcional"
        tinyint(1) reposicao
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
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    VINCULO_COBRANCA |o..o{ AULA_ALUNO : "vinculo_cobranca_id"
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    VINCULO_COBRANCA |o..o{ PAGAMENTO : "vinculo_cobranca_id"
    ALUNOS ||..o{ VINCULO_COBRANCA : "aluno_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Contas a Receber com cobranças geradas pelo sistema]

[SUBSTITUIR POR PRINT ATUAL: Chamada da aula com o selo de cobrança de cada aluno]
