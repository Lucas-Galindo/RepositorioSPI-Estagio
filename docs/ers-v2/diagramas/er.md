# Diagrama Entidade-Relacionamento (extraído do banco MySQL)

<!-- Gerado em 2026-12-08 a partir do information_schema do banco local (schema spi_db, scripts database/01 a 29): colunas, tipos, chaves primárias, estrangeiras e únicas. Nenhuma credencial foi lida ou gravada. -->

O banco tem **23 tabelas**. Legenda: PK chave primária, FK chave estrangeira, UK valor único; "opcional" indica coluna que aceita nulo. Nos tipos, `_` substitui a vírgula e o espaço (por exemplo, `decimal(10_2)` é decimal(10,2)). Linha contínua: a chave estrangeira faz parte da chave primária (tabela de associação); linha pontilhada: relação comum; `|o` indica relação opcional (chave estrangeira aceita nulo).

## Visão geral (tabelas e relações)

```mermaid
erDiagram
    ALUNOS ||--o{ ALUNOS_TURMA : "aluno_id"
    TURMA ||--o{ ALUNOS_TURMA : "turma_id"
    MATERIAS ||..o{ AULA : "materia_id"
    PROFESSOR ||..o{ AULA : "professor_id"
    TURMA |o..o{ AULA : "turma_id"
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    VINCULO_COBRANCA |o..o{ AULA_ALUNO : "vinculo_cobranca_id"
    CATEGORIA_DESPESA ||..o{ CONTA_PAGAR : "categoria_despesa_id"
    FORMA_PAGAMENTO |o..o{ CONTA_PAGAR : "forma_pagamento_id"
    ALUNOS ||..o{ ENVIO_LEMBRETE_PAGAMENTO : "aluno_id"
    ADMIN ||..o{ EXCLUSAO_PROFESSOR_TOKEN : "admin_id"
    PROFESSOR ||..o{ EXCLUSAO_PROFESSOR_TOKEN : "professor_id"
    TURMA ||..o{ LEMBRETE : "turma_id"
    ALUNOS |o..o{ NOTIFICACAO : "aluno_id"
    AULA |o..o{ NOTIFICACAO : "aula_id"
    PROFESSOR ||..o{ NOTIFICACAO : "professor_id"
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    CATEGORIA_RECEITA |o..o{ PAGAMENTO : "categoria_receita_id"
    FORMA_PAGAMENTO |o..o{ PAGAMENTO : "forma_pagamento_id"
    VINCULO_COBRANCA |o..o{ PAGAMENTO : "vinculo_cobranca_id"
    AULA ||--o{ PAGAMENTO_AULA : "aula_id"
    PAGAMENTO ||--o{ PAGAMENTO_AULA : "pagamento_id"
    PROFESSOR ||..o{ SENHA_RESET_TOKEN : "professor_id"
    MATERIAS |o..o{ TURMA : "materia_id"
    PROFESSOR ||..o{ TURMA : "professor_id"
    ALUNOS ||..o{ VINCULO_COBRANCA : "aluno_id"
    TURMA |o..o{ VINCULO_COBRANCA : "turma_id"
```

## Acesso e segurança

```mermaid
erDiagram
    ADMIN {
        int id PK
        varchar(150) nome
        varchar(150) email UK
        varchar(255) senha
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
    EXCLUSAO_PROFESSOR_TOKEN {
        bigint id PK
        int admin_id FK
        int professor_id FK
        varchar(255) token_hash UK
        datetime criado_em
        datetime expira_em
        tinyint(1) usado
    }
    SENHA_RESET_TOKEN {
        bigint id PK
        int professor_id FK
        varchar(255) token_hash UK
        datetime criado_em
        datetime expira_em
        tinyint(1) usado
    }
    REFRESH_TOKEN {
        bigint id PK
        int usuario_id
        varchar(20) perfil
        varchar(255) token_hash UK
        datetime criado_em
        datetime expira_em
        datetime revogado_em "opcional"
        varchar(255) substituido_por_token_hash "opcional"
        varchar(45) ip_criacao "opcional"
        varchar(255) user_agent "opcional"
    }
    ADMIN ||..o{ EXCLUSAO_PROFESSOR_TOKEN : "admin_id"
    PROFESSOR ||..o{ EXCLUSAO_PROFESSOR_TOKEN : "professor_id"
    PROFESSOR ||..o{ SENHA_RESET_TOKEN : "professor_id"
```

## Cadastros e aulas

```mermaid
erDiagram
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
    ALUNOS_TURMA {
        int aluno_id PK, FK
        int turma_id PK, FK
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
    AULA_ALUNO {
        int aula_id PK, FK
        int aluno_id PK, FK
        tinyint(1) presente "opcional"
        varchar(30) motivo_nao_registro "opcional"
        int vinculo_cobranca_id FK "opcional"
        tinyint(1) reposicao
    }
    LEMBRETE {
        int id PK
        int turma_id FK
        varchar(20) status
        datetime hora_programada
        varchar(255) destinatarios
        varchar(20) canal
        int antecedencia_hora
        tinyint(1) ativo
        text destinatarios_tentados "opcional"
        int envios_com_sucesso
    }
    RA_CONTROLE {
        int ano PK
        tinyint semestre PK
        int ultimo_sequencial
    }
    ALUNOS ||--o{ ALUNOS_TURMA : "aluno_id"
    TURMA ||--o{ ALUNOS_TURMA : "turma_id"
    MATERIAS ||..o{ AULA : "materia_id"
    PROFESSOR ||..o{ AULA : "professor_id"
    TURMA |o..o{ AULA : "turma_id"
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    TURMA ||..o{ LEMBRETE : "turma_id"
    MATERIAS |o..o{ TURMA : "materia_id"
    PROFESSOR ||..o{ TURMA : "professor_id"
```

## Financeiro e cobrança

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
    AULA_ALUNO {
        int aula_id PK, FK
        int aluno_id PK, FK
        tinyint(1) presente "opcional"
        varchar(30) motivo_nao_registro "opcional"
        int vinculo_cobranca_id FK "opcional"
        tinyint(1) reposicao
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
    PAGAMENTO_AULA {
        int pagamento_id PK, FK
        int aula_id PK, FK
    }
    FORMA_PAGAMENTO {
        int id PK
        varchar(50) forma UK
        varchar(255) descricao "opcional"
        tinyint(1) ativo
    }
    CATEGORIA_RECEITA {
        int id PK
        varchar(80) nome UK
        tinyint(1) ativo
    }
    CONTA_PAGAR {
        int id PK
        varchar(255) descricao
        int categoria_despesa_id FK
        varchar(150) favorecido "opcional"
        decimal(10_2) valor
        date competencia "opcional"
        date data_vencimento
        date data_pagamento "opcional"
        int forma_pagamento_id FK "opcional"
        varchar(20) status
        text observacoes "opcional"
        mediumblob arquivo_conteudo "opcional"
        varchar(255) arquivo_nome_original "opcional"
        varchar(100) arquivo_tipo_mime "opcional"
        int_unsigned arquivo_tamanho_bytes "opcional"
        datetime arquivo_data_upload "opcional"
    }
    CATEGORIA_DESPESA {
        int id PK
        varchar(80) nome UK
        tinyint(1) ativo
    }
    TURMA |o..o{ AULA : "turma_id"
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    VINCULO_COBRANCA |o..o{ AULA_ALUNO : "vinculo_cobranca_id"
    CATEGORIA_DESPESA ||..o{ CONTA_PAGAR : "categoria_despesa_id"
    FORMA_PAGAMENTO |o..o{ CONTA_PAGAR : "forma_pagamento_id"
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    CATEGORIA_RECEITA |o..o{ PAGAMENTO : "categoria_receita_id"
    FORMA_PAGAMENTO |o..o{ PAGAMENTO : "forma_pagamento_id"
    VINCULO_COBRANCA |o..o{ PAGAMENTO : "vinculo_cobranca_id"
    AULA ||--o{ PAGAMENTO_AULA : "aula_id"
    PAGAMENTO ||--o{ PAGAMENTO_AULA : "pagamento_id"
    ALUNOS ||..o{ VINCULO_COBRANCA : "aluno_id"
    TURMA |o..o{ VINCULO_COBRANCA : "turma_id"
```

## Notificações e lembretes de pagamento

```mermaid
erDiagram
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
    NOTIFICACAO {
        int id PK
        int professor_id FK
        varchar(40) tipo
        int aula_id FK "opcional"
        int aluno_id FK "opcional"
        datetime criada_em
        datetime lida_em "opcional"
        datetime resolvida_em "opcional"
    }
    REGRA_LEMBRETE_PAGAMENTO {
        int id PK
        tinyint(1) ativo
        tinyint dia_semana
        time hora
    }
    ENVIO_LEMBRETE_PAGAMENTO {
        int id PK
        int aluno_id FK
        date data_envio
        datetime tentado_em
        varchar(500) destinatarios
        varchar(20) resultado
        int tentativas
        varchar(500) detalhe "opcional"
    }
    PROFESSOR ||..o{ AULA : "professor_id"
    ALUNOS ||..o{ ENVIO_LEMBRETE_PAGAMENTO : "aluno_id"
    ALUNOS |o..o{ NOTIFICACAO : "aluno_id"
    AULA |o..o{ NOTIFICACAO : "aula_id"
    PROFESSOR ||..o{ NOTIFICACAO : "professor_id"
```
