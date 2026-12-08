# Estória 27: Acompanhar a Visão Geral e os Indicadores Financeiros

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 015, 022, 045, 048, 053; FinanceiroController.cs; RelatoriosController.cs (indicadores-financeiros) -->

**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada (a visão geral e os indicadores existem em tela; sem exportação)

COMO professora, quero ver a visão geral do financeiro e indicadores como inadimplência e fluxo de caixa, com os lançamentos do período, para decidir com base no que entra e no que sai.

## Especificação do Requisito

1. Em Financeiro, a aba "Visão Geral" combina contas a receber e a pagar do período corrente, filtrável por período e por texto de turma, matéria ou aluno (a busca textual afeta só as receitas), e mostra os vencimentos dos próximos 7 dias. <!-- spec 015 FR-003, FR-004; código: financeiro/page.tsx -->
2. No Dashboard Financeiro (Estória 15), a "Visão de Indicadores" mostra a inadimplência, o prazo médio de atraso, o dia de maior entrada e saída e o fluxo de caixa dos últimos 6 meses, com filtros de período, semestre, turma, matéria e aluno. <!-- spec 015 FR-005; código: relatorios/financeiro/page.tsx -->
3. A tabela de lançamentos lista as entradas e as saídas do período (descrição, data de vencimento) com status diferente de "Cancelado", incluindo as pendentes e atrasadas. Os botões "Entradas" e "Saídas" restringem a tabela; os filtros de turma, matéria e aluno valem só para as entradas. <!-- spec 022 FR-001 a FR-008 -->
4. Cada linha é clicável: uma entrada abre os detalhes da conta a receber e uma saída, os da conta a pagar. Ao voltar, os filtros e a aba ativa são restaurados exatamente como estavam, só durante a sessão de uso (não sobrevivem ao fechamento do navegador). <!-- spec 045 FR-001 a FR-003; spec 048 FR-001 a FR-004 -->
5. O botão "Limpar filtros" aparece só quando algum filtro difere do padrão e restaura todos, inclusive Entradas/Saídas. <!-- spec 048 FR-005, FR-006 -->
6. O alternador "Visão Financeiro" / "Visão de Indicadores" tem o visual de abas em largura total e troca o conteúdo sem mudar de rota. <!-- spec 053 -->
7. O cálculo de todos os valores é feito no servidor; a tela só exibe. A exportação em PDF, CSV ou Excel não existe (não implementado). <!-- specs 015, 048; decisão 3 em decisoes.md -->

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
    class ContaPagar {
        +int Id
        +string Descricao
        +int CategoriaDespesaId
        +string? Favorecido
        +decimal Valor
        +DateOnly? Competencia
        +DateOnly DataVencimento
        +DateOnly? DataPagamento
        +int? FormaPagamentoId
        +string Status
        +string? Observacoes
        +byte[]? ArquivoConteudo
        +string? ArquivoNomeOriginal
        +string? ArquivoTipoMime
        +int? ArquivoTamanhoBytes
        +DateTime? ArquivoDataUpload
    }
    class CategoriaReceita {
        +int Id
        +string Nome
        +bool Ativo
    }
    class CategoriaDespesa {
        +int Id
        +string Nome
        +bool Ativo
    }
    class FormaPagamento {
        +int Id
        +string Forma
        +string? Descricao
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
    Aluno "1" --> "0..*" Pagamento
    CategoriaDespesa "1" --> "0..*" ContaPagar
    CategoriaReceita "0..1" --> "0..*" Pagamento
    FormaPagamento "0..1" --> "0..*" ContaPagar
    FormaPagamento "0..1" --> "0..*" Pagamento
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
    CATEGORIA_RECEITA {
        int id PK
        varchar(80) nome UK
        tinyint(1) ativo
    }
    CATEGORIA_DESPESA {
        int id PK
        varchar(80) nome UK
        tinyint(1) ativo
    }
    FORMA_PAGAMENTO {
        int id PK
        varchar(50) forma UK
        varchar(255) descricao "opcional"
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
    CATEGORIA_DESPESA ||..o{ CONTA_PAGAR : "categoria_despesa_id"
    FORMA_PAGAMENTO |o..o{ CONTA_PAGAR : "forma_pagamento_id"
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    CATEGORIA_RECEITA |o..o{ PAGAMENTO : "categoria_receita_id"
    FORMA_PAGAMENTO |o..o{ PAGAMENTO : "forma_pagamento_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Financeiro > Visão Geral]

[SUBSTITUIR POR PRINT ATUAL: Dashboard Financeiro, Visão de Indicadores (tabela de lançamentos)]
