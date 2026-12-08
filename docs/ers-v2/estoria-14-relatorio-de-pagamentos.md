# Estória 14: Relatório de Pagamentos

<!-- ERS v1.4, p. 37 a 40. Fase 2, Lote 4: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (dashboard e listagem implementados; exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório dos pagamentos dos meus alunos, para saber quais valores ainda preciso receber.

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Dashboard de Pagamentos" — uma tela de consulta própria, distinta da tela de Registrar Pagamento (Estória 9). A listagem dos pagamentos é a planilha de Pagamentos e Contas a Receber. <!-- spec 014 FR-004; código: relatorios/pagamentos/page.tsx. Na v1.4 o nome era "Relatório de Pagamentos" -->
2. Informa os filtros: Aluno, Período (pela Data de Vencimento) e/ou Status (Pendente/Atrasado), e ainda Semestre, Matéria, Turma e Forma de Pagamento. <!-- spec 014 FR-001, FR-002 -->
3. O sistema consulta os Pagamentos (e as Aulas vinculadas via Pagamento_Aula) que atendem aos filtros; Aluno, período e status são aplicados no servidor e os demais filtros extras, sobre o resultado já obtido. <!-- spec 014 FR-001, FR-002 -->
4. O sistema exibe os cartões Recebido, Pendente, Atrasado e Total, a distribuição por status e os últimos lançamentos (Aluno, Vencimento, Valor, Status); o valor pendente (Pendente + Atrasado) usa uma única regra de cálculo compartilhada com a Home. Na planilha de Contas a Receber aparecem a data de recebimento e o total pendente consolidado. <!-- spec 014 FR-003, FR-004; spec 032 -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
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
    class PagamentoAula {
        +int PagamentoId
        +int AulaId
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
    class FormaPagamento {
        +int Id
        +string Forma
        +string? Descricao
        +bool Ativo
    }
    Aluno "1" --> "0..*" Pagamento
    Aula "1" --> "0..*" PagamentoAula
    FormaPagamento "0..1" --> "0..*" Pagamento
    Pagamento "1" --> "0..*" PagamentoAula
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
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
    FORMA_PAGAMENTO {
        int id PK
        varchar(50) forma UK
        varchar(255) descricao "opcional"
        tinyint(1) ativo
    }
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    FORMA_PAGAMENTO |o..o{ PAGAMENTO : "forma_pagamento_id"
    AULA ||--o{ PAGAMENTO_AULA : "aula_id"
    PAGAMENTO ||--o{ PAGAMENTO_AULA : "pagamento_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Dashboard de Pagamentos]

[SUBSTITUIR POR PRINT ATUAL: Contas a Receber (listagem com total pendente)]

Diferenças do protótipo da v1.4 (p. 40) para a tela atual: <!-- código: relatorios/pagamentos/page.tsx, contas-a-receber/page.tsx -->
- O protótipo é a planilha de pagamentos; o relatório atual é um dashboard (cartões, distribuição por status, últimos lançamentos), acessado em Relatórios.
