# Estória 17: Relatório de Alunos

<!-- ERS v1.4, p. 44 a 46. Fase 2, Lote 5: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (dashboard implementado; lista de contato só na API; exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório com a lista de meus alunos, para ter uma visão geral de quem são meus alunos ativos e suas informações de contato.

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Dashboard de Alunos" (na v1.4, "Relatório de Alunos"), uma visão de indicadores sobre a base de alunos. <!-- spec 017 FR-001; código: relatorios/alunos/page.tsx -->
2. Informa os filtros da tela: Período, Semestre, Matéria e Aluno. A consulta da API (sem tela) filtra por Nome, Turma e Status de Atividade (Ativo/Inativo). <!-- spec 017 FR-003; código -->
3. O sistema consulta os Alunos que atendem aos filtros informados.
4. A tela exibe os indicadores Total de alunos, Ticket médio (valor recebido dividido pelos alunos que pagaram) e Em turma, a "Distribuição por matéria", a "Situação e modalidade" (ativos, inativos, em turma, individual) e a "Distribuição por turma". Os dados de cada aluno (Nome, RA, telefone do aluno, telefone e e-mail do responsável, turmas, valor da aula, frequência e status) só existem na API; a lista de alunos com contato está na tela Alunos (Estória 2). <!-- spec 017 FR-003; spec 097 (ticket médio); código -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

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
    class AlunoTurma {
        +int AlunoId
        +int TurmaId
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
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AlunoTurma
    Aluno "1" --> "0..*" Pagamento
    Turma "1" --> "0..*" AlunoTurma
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
    ALUNOS_TURMA {
        int aluno_id PK, FK
        int turma_id PK, FK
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
    ALUNOS ||--o{ ALUNOS_TURMA : "aluno_id"
    TURMA ||--o{ ALUNOS_TURMA : "turma_id"
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Dashboard de Alunos]

Diferenças do protótipo da v1.4 (p. 46) para a tela atual: <!-- código: relatorios/alunos/page.tsx -->
- O protótipo tinha os cartões "Total de alunos", "Faturado no mês", "Ticket médio" e "Atendimento"; a tela atual tem "Total de alunos", "Ticket médio" e "Em turma".
- A "Distribuição por matéria" e a "Situação" existem ("Situação e modalidade"); há também "Distribuição por turma".
- A busca "Buscar por nome, RA ou matéria...", os botões "Filtros" e "Novo aluno" e a lista de alunos não estão neste dashboard: ficam na tela Alunos.
