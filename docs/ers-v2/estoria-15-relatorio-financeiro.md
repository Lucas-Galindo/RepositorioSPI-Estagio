# Estória 15: Relatório Financeiro

<!-- ERS v1.4, p. 40 a 42. Fase 2, Lote 4: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (dashboard financeiro implementado; exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório financeiro, para saber o total recebido em um determinado período.

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Dashboard Financeiro" (na v1.4, "Relatório Financeiro"), que tem duas visões: "Visão Financeiro" e "Visão de Indicadores". Há também a "Visão Geral" em Financeiro, mais simples, que combina contas a receber e a pagar. <!-- código: relatorios/financeiro/page.tsx, financeiro/layout.tsx; specs 015 FR-003, 053 -->
2. Informa os filtros: Período (pela data de pagamento), Forma de Pagamento e/ou Aluno, e ainda Semestre, Turma e Matéria. <!-- spec 015 FR-001 -->
3. O sistema consulta os pagamentos no período; o período vale para a data de pagamento. <!-- spec 015 FR-001 -->
4. O sistema calcula o total recebido (e o total pago em despesas), o saldo realizado, a receita pendente, a despesa pendente e o saldo previsto, e o detalhamento dos valores recebidos por Forma de Pagamento, por Aluno e por Turma (turma das aulas efetivamente cobertas, ou "Atendimento particular"). A Visão de Indicadores traz inadimplência, prazo médio de atraso, dia de maior entrada e saída e fluxo de caixa dos últimos 6 meses. <!-- spec 015 FR-001, FR-002, FR-005; specs 029, 035, 096 -->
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
    CATEGORIA_DESPESA ||..o{ CONTA_PAGAR : "categoria_despesa_id"
    FORMA_PAGAMENTO |o..o{ CONTA_PAGAR : "forma_pagamento_id"
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    CATEGORIA_RECEITA |o..o{ PAGAMENTO : "categoria_receita_id"
    FORMA_PAGAMENTO |o..o{ PAGAMENTO : "forma_pagamento_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Dashboard Financeiro (Visão Financeiro)]

[SUBSTITUIR POR PRINT ATUAL: Dashboard Financeiro (Visão de Indicadores)]

[SUBSTITUIR POR PRINT ATUAL: Financeiro > Visão Geral]

Diferenças do protótipo da v1.4 (p. 42) para a tela atual: <!-- código: relatorios/financeiro/page.tsx -->
- O protótipo "Planilha financeira" com "Saldo acumulado" e botão "Cadastro financeiro" não existe com esse nome: o cadastro de contas está em Financeiro > Contas a Receber e Contas a Pagar, e o dashboard tem cartões (Recebido, Pago, Saldo realizado, Receita pendente, Despesa pendente, Saldo previsto), a tabela de lançamentos (Descrição, Data, ...) e as duas visões. Não foi encontrada a coluna "Saldo acumulado".
