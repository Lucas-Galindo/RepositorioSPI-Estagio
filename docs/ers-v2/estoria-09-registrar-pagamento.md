# Estória 9: Registrar Pagamento

<!-- ERS v1.4, p. 24 a 27. Fase 2, Lote 4: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Fundamental · **Complexidade de Implementação:** BAIXA · **Situação:** implementada

COMO professora, quero registrar os pagamentos realizados pelos meus alunos, para controlar os valores recebidos e as pendências financeiras de cada um.

## Especificação do Requisito

**Fluxo básico:**

1. Professora acessa "Pagamentos" (planilha de pagamentos) e clica em "Registrar pagamento", ou cadastra a conta em Financeiro > Contas a Receber; as duas telas usam a mesma entidade e o mesmo formulário. <!-- spec 009; código: pagamentos/page.tsx, financeiro/contas-a-receber/novo/page.tsx -->
2. Seleciona o Aluno.
3. Opcionalmente, seleciona uma ou mais Aulas que o pagamento está cobrindo (vínculo registrado em Pagamento_Aula). As aulas precisam ser do aluno da conta, sem repetição, e o registro é tudo ou nada; uma aula já ligada a outra conta não cancelada do aluno é recusada, informando qual aula. <!-- spec 009 FR-001; spec 088 FR-006, FR-007 -->
4. Informa a Data de Vencimento, o Valor final e a Forma de Pagamento, e, se quiser, Categoria, Descrição, Competência e Observações. Valor acima do limite é recusado (400). <!-- spec 009 FR-004; spec 088 FR-008 -->
5. Define o Status inicial (Pendente, por padrão, ou Pago, caso o recebimento já tenha ocorrido no ato do registro). "Atrasado" não é escolhível: é calculado quando uma conta Pendente passa do vencimento. <!-- spec 009 FR-002, FR-003; spec 088 FR-004 -->
6. Confirma o registro; o sistema salva o pagamento. Se o Status for "Pago", o sistema também registra a Data de Pagamento. A data "de hoje" é a do relógio do sistema. <!-- spec 009 FR-002; spec 088 FR-005 -->

**Fluxo de Listagem/Busca:**

7. Professora acessa "Pagamentos" e visualiza a lista, podendo buscar por aluno (nome) e por RA e filtrar por status (Pago, Pendente, Atrasado, Cancelado), matéria, forma de pagamento e semestre. A tela Contas a Receber lista Descrição, Aluno, Categoria, Vencimento, Recebimento, Valor e Status, com filtros de status, turma, matéria, aluno, categoria e forma, e mostra o total de registros e o total pendente (Pendente + Atrasado). <!-- spec 009 FR-007; spec 014 FR-003; código: pagamentos/page.tsx, contas-a-receber/page.tsx -->

**Fluxo de Alteração**

8. Professora seleciona um pagamento e atualiza o Status (Pendente, Pago ou Cancelado) ou demais dados (Descrição, Categoria, Forma, Vencimento, Valor, Competência e Observações; o aluno e as aulas não mudam por este fluxo). Ao alterar o Status para "Pago", o sistema preenche a Data de Pagamento com a data corrente, se ainda não houver uma (editável); ao sair de "Pago", a data de pagamento é apagada. Em conta paga ou cancelada, valor, vencimento, forma e competência não podem mais ser alterados. Contas nunca são apagadas fisicamente. <!-- spec 009 FR-004 a FR-006; spec 088 FR-003, FR-010, FR-011 -->

**Anexo (comprovante):** cada conta pode ter um único arquivo anexado (JPG, PNG ou PDF, até 10 MB), guardado no banco de dados; um novo anexo substitui o anterior, e um arquivo inválido mantém o anterior. O tipo é conferido pelo conteúdo do arquivo. <!-- spec 023; spec 088 FR-001, FR-002 -->

**Pagamento gerado pelo sistema:** a presença registrada numa aula (Estória 8), a mensalidade automática, a semestralidade/anuidade e o acerto de saída de pacote criam contas a receber sem que a professora as registre; isso será descrito em estórias novas (Fase 3). <!-- specs 008, 039, 062, 078 -->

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
    class CategoriaReceita {
        +int Id
        +string Nome
        +bool Ativo
    }
    Aluno "1" --> "0..*" Pagamento
    Aula "1" --> "0..*" PagamentoAula
    CategoriaReceita "0..1" --> "0..*" Pagamento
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
    CATEGORIA_RECEITA {
        int id PK
        varchar(80) nome UK
        tinyint(1) ativo
    }
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    CATEGORIA_RECEITA |o..o{ PAGAMENTO : "categoria_receita_id"
    FORMA_PAGAMENTO |o..o{ PAGAMENTO : "forma_pagamento_id"
    AULA ||--o{ PAGAMENTO_AULA : "aula_id"
    PAGAMENTO ||--o{ PAGAMENTO_AULA : "pagamento_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Pagamentos (planilha)]

[SUBSTITUIR POR PRINT ATUAL: Registrar pagamento (Financeiro > Contas a Receber > Nova conta)]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da conta a receber (status e anexo)]

Diferenças do protótipo da v1.4 (p. 27) para a tela atual: <!-- código: pagamentos/page.tsx -->
- A tela Pagamentos tem os botões "Ver dashboard" (leva ao dashboard de Pagamentos) e "Registrar pagamento", busca por aluno e por RA e filtros de status, matéria, forma e semestre. Não há filtro de "Período" nem os cartões Recebido, Pendente, Atrasado e Total nessa tela: esses indicadores estão no dashboard de Pagamentos (Estória 14).
- A tabela do protótipo (Aluno, Data, Valor, Forma, Status) corresponde à tabela da planilha atual.
