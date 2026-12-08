# Estória 26: Anexar Comprovante e Mudar o Status das Contas

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 023, 043, 088, 089; AnexoValidator.cs; AnexoComprovante.tsx -->

**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero anexar o comprovante (nota fiscal ou cupom) a uma conta a pagar ou a receber e mudar o status da conta com segurança, para manter o registro financeiro comprovado e sem alterações por engano.

## Especificação do Requisito

**Fluxo de Anexo:**

1. No registro de uma conta a pagar ou a receber, a professora usa "Anexar arquivo". É aceito um único arquivo por registro. <!-- spec 023 FR-001 -->
2. São aceitos apenas JPG, PNG e PDF, de até 10 MB. O tipo é conferido pelo conteúdo real do arquivo (não pelo nome ou extensão), e o nome longo é ajustado ao limite sem recusar o arquivo. <!-- spec 023 FR-002, FR-003; spec 088 FR-001, FR-002 -->
3. O arquivo é guardado no banco de dados, junto do nome original, tipo, tamanho e data do envio. <!-- spec 023 FR-005 -->
4. Se o arquivo for inválido, o sistema explica o motivo e mantém o anexo anterior. Um arquivo válido substitui por completo o anterior. <!-- spec 023 FR-004, FR-006, FR-007 -->
5. O registro mostra o nome do anexo e permite visualizá-lo ou baixá-lo. <!-- spec 023 FR-008 -->

**Fluxo de Mudança de Status:**

6. Os botões de status (Pendente, Pago, Cancelado) pedem uma confirmação explícita que diz qual mudança será aplicada e o efeito dela (marcar como Pago preenche a data de pagamento; Cancelado encerra o registro). Cancelar a confirmação não altera nada. Clicar no status atual não faz nada. "Atrasado" não é escolhível: é calculado. <!-- spec 043 FR-005 a FR-009; spec 088 FR-004 -->
7. Sair de "Pago" apaga a data de pagamento; em conta paga ou cancelada, valor, vencimento, forma e competência ficam travados. Nada é apagado fisicamente. <!-- spec 088 FR-003, FR-010, FR-011; spec 089 -->

**Categorias e formas de pagamento:** as categorias de receita, as categorias de despesa e as formas de pagamento são consultadas pelo sistema (listagens); não há tela de cadastro delas. <!-- código: CategoriasReceitaController, CategoriasDespesaController, FormasPagamentoController (só GET) -->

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
    CATEGORIA_DESPESA ||..o{ CONTA_PAGAR : "categoria_despesa_id"
    FORMA_PAGAMENTO |o..o{ CONTA_PAGAR : "forma_pagamento_id"
    CATEGORIA_RECEITA |o..o{ PAGAMENTO : "categoria_receita_id"
    FORMA_PAGAMENTO |o..o{ PAGAMENTO : "forma_pagamento_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Detalhes da conta com o anexo]

[SUBSTITUIR POR PRINT ATUAL: Confirmação de mudança de status]
