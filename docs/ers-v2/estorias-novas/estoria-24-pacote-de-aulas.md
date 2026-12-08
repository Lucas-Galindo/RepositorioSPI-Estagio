# Estória 24: Gerenciar Pacote de Aulas e Turma de Pacote

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 041, 047, 052, 058, 063, 078; ProgressoPacote.cs; TurmasController.cs (saida); PacotesPanel.tsx -->

**Classificação:** Fundamental · **Complexidade de Implementação:** ALTA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero vender aulas em pacote, acompanhar o consumo do saldo, ser avisada quando o pacote acaba e acertar a saída de um aluno de uma turma de pacote, para controlar o que cada aluno já usou e o que ainda deve.

## Especificação do Requisito

**Fluxo de Acompanhamento do Pacote:**

1. O pacote é um vínculo de cobrança de modalidade Pacote (Estória 22), com total de aulas e saldo. As **aulas dadas** são as presenças registradas com aquele pacote; faltas e aulas canceladas não contam. As **restantes** são o total menos as dadas, no mínimo zero; se o total não foi informado, é estimado como dadas mais o saldo. <!-- spec 058 FR-001, FR-002; spec 052 -->
2. O estado do pacote é "Esgotado" (0 restantes), "Atenção" (1 ou 2 restantes), "Em dia" (nos demais casos) ou "Sem total" (quando o total não pode ser determinado). A ficha do aluno e a Home usam o mesmo cálculo, no servidor. <!-- spec 058 FR-003, FR-004 -->
3. Na ficha do aluno, cada pacote mostra o total (com a marca "estimado", quando for o caso), as aulas dadas, as restantes, a barra de progresso e o estado, e a professora pode abrir a lista das aulas dadas. <!-- spec 058 FR-005, FR-006 -->
4. A edição recusa um total menor que as aulas já dadas. <!-- spec 058 FR-008 -->
5. Na Home, a seção "Pacotes de aulas" mostra os indicadores Pacotes ativos, Próximos do fim, Aulas dadas e Aulas restantes e a lista "Precisam de renovação" (pacotes ativos esgotados ou próximos do fim, esgotados primeiro), com filtro por aluno e por período; cada pacote aparece como um cartão com o estado escrito e o saldo em destaque, e clicar leva à ficha do aluno. <!-- spec 058 FR-009, FR-010; spec 047; código: PacotesPanel.tsx -->

**Fluxo de Pacote Esgotado:**

6. A presença de um aluno com pacote esgotado e sem outra cobrança possível é recusada, sem impedir a aula nem os demais alunos; o motivo "Pacote esgotado" fica gravado. A renovação é sempre uma decisão manual da professora (editar o saldo ou cadastrar outro pacote); o sistema não renova nem cobra sozinho. <!-- spec 041 FR-005 a FR-012 -->

**Fluxo da Turma de Pacote:**

7. Toda turma tem um tipo, Mensalidade ou Pacote. A turma de Pacote tem data de início e de fim e é fechada: o pacote de turma só pode ser cadastrado enquanto a turma não começou, o cadastro matricula o aluno na turma, e depois do início não entra aluno novo (quem já tem pacote ativo dela pode ser matriculado de novo). O tipo, a turma do pacote e a data de início não mudam depois de criados; a data de fim pode ser ajustada. <!-- spec 063 FR-001 a FR-005 -->
8. Todo pacote pertence a um grupo: uma turma de pacote ou as aulas individuais. Um pacote só vale para as aulas do seu grupo. Ao fim da turma, os pacotes dela ficam inativos sem perder o saldo. <!-- spec 063 FR-002, FR-008 -->

**Fluxo de Saída com Acerto:**

9. Na turma de pacote em andamento, para cada aluno com o pacote ativo dessa turma, a professora seleciona "Registrar saída", separada de "Remover". O sistema mostra o resumo: aulas consumidas, total, valor do pacote, valor por aula, valor devido pelo consumo (valor do pacote × consumidas ÷ total, arredondado uma vez), valor já pago (informado pela professora; em branco é zero) e a diferença. <!-- spec 078 FR-001 a FR-004 -->
10. Se o valor pago for menor que o devido, é criada uma conta a receber "Pendente" com a diferença e o vencimento informado; se for maior ou igual, nenhuma conta é criada e nada é devolvido. <!-- spec 078 FR-005, FR-006 -->
11. Depois da confirmação explícita, a saída é atômica: o aluno sai da turma e das aulas agendadas que ainda não começaram, o pacote é encerrado (aulas não usadas perdidas, histórico preservado) e a conta da diferença é criada. O aluno não volta pelo pacote, e a saída não pode ser desfeita. "Remover" continua reversível e sem acerto. <!-- spec 078 FR-007 a FR-011 -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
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
    Aluno "1" --> "0..*" AlunoTurma
    Aluno "1" --> "0..*" Pagamento
    Aluno "1" --> "0..*" VinculoCobranca
    Turma "1" --> "0..*" AlunoTurma
    VinculoCobranca "0..1" --> "0..*" Pagamento
    Turma "0..1" --> "0..*" VinculoCobranca
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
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
    VINCULO_COBRANCA |o..o{ PAGAMENTO : "vinculo_cobranca_id"
    ALUNOS ||..o{ VINCULO_COBRANCA : "aluno_id"
    TURMA |o..o{ VINCULO_COBRANCA : "turma_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Home, seção "Pacotes de aulas"]

[SUBSTITUIR POR PRINT ATUAL: Ficha do aluno com o progresso do pacote]

[SUBSTITUIR POR PRINT ATUAL: Registrar saída de aluno de turma de pacote (resumo do acerto)]
