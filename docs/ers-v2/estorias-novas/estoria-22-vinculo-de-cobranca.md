# Estória 22: Gerenciar Vínculo de Cobrança do Aluno

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 037, 052, 056, 062, 063, 068; VinculosCobrancaController.cs; VinculosCobrancaSection.tsx -->

**Classificação:** Básica · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero definir como cada aluno é cobrado (por aula, mensalidade, pacote, semestralidade ou anuidade), para que o sistema gere as cobranças e controle o saldo de aulas de acordo com o combinado com cada aluno.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Na ficha do aluno, na seção "Vínculos de Cobrança", a professora adiciona um vínculo por um formulário em janela. <!-- spec 037 FR-011; código: VinculosCobrancaSection.tsx -->
2. Escolhe a Modalidade: **Avulsa** (por aula), **Mensalidade**, **Pacote**, **Semestral** ou **Anual**, e informa o Valor (maior que zero). <!-- specs 037, 062 -->
3. Regras por modalidade: <!-- specs 037, 052, 056, 062, 063 -->
   - **Avulsa:** vale por contexto, uma turma ou o atendimento individual (a turma precisa ser ativa e o aluno precisa participar dela), com no máximo uma Avulsa ativa por contexto.
   - **Mensalidade:** é do aluno, sem turma; o número de "aulas incluídas" é um teto mensal opcional, contado pelas presenças do aluno no mês. É exclusiva: não coexiste com outro vínculo ativo do aluno.
   - **Pacote:** informa o total de aulas e o saldo; pertence a uma turma de pacote ou às aulas individuais (Estória 24). Não coexiste com mensalidade, semestralidade nem anuidade ativas. O aluno pode ter um pacote ativo por turma de pacote e, ao mesmo tempo, no máximo um pacote de aulas individuais (sem turma); um segundo pacote na mesma turma, ou um segundo de aulas individuais, é recusado. <!-- spec 063 FR-022 (substitui o "no máximo um pacote" da spec 056); código: VinculoCobrancaService.GarantirRegrasDeCombinacaoAsync -->
   - **Semestral (6 meses) e Anual (12 meses):** são do aluno, sem turma, com data de início, valor total do período e de 1 a 24 parcelas, no máximo uma por mês. O formulário sugere parcelas mensais iguais, que podem ser ajustadas; se a soma difere do valor total, aparece um aviso, sem bloquear. Ao salvar, o sistema cria de uma vez o vínculo e todas as parcelas como contas a receber "Pendente", nas categorias "Semestralidade" ou "Anuidade". São exclusivos, exceto outro plano cujo período não se sobreponha (renovação antecipada).
4. Cada validação é aplicada também na edição e na reativação. <!-- spec 037 FR-008 -->

**Fluxo de Listagem:**

5. A seção lista os vínculos do aluno (turma ou "Atendimento individual", modalidade, valor e o campo da modalidade). Um selo de cobrança aparece na lista de alunos (categoria principal e "+N"; aluno sem vínculo: "Sem vínculo (valor da aula)"), na página da turma e na chamada da aula, sempre calculado no servidor. <!-- spec 037 FR-009; spec 068 -->

**Fluxo de Alteração:**

6. A professora edita turma, modalidade, valor, aulas incluídas e saldo. Não é possível reduzir o total do pacote abaixo das aulas já dadas, nem o teto da mensalidade abaixo das aulas já dadas no mês. Um plano Semestral ou Anual salvo não pode ser editado; os ajustes são feitos em cada conta, em Contas a Receber. <!-- spec 052 FR-007, FR-010; spec 062 FR-011 -->

**Fluxo de Exclusão (lógica) e Reativação:**

7. A exclusão é lógica (`Ativo = false`). Excluir um plano pede confirmação e cancela só as parcelas pendentes com vencimento depois de hoje, mantendo as pagas e as vencidas; nenhum pagamento é apagado. <!-- spec 037 FR-010; spec 062 FR-012 -->
8. Reativar um vínculo é recusado se já houver outro ativo para a mesma combinação; reativar um plano excluído é recusado, com orientação para criar um novo. <!-- spec 037 FR-014; spec 062 FR-013 -->
9. Quando um plano termina em até 15 dias ou já terminou, sem renovação, a professora recebe uma notificação de renovação (Estória 28). <!-- spec 062 FR-014 -->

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
    ALUNOS ||..o{ PAGAMENTO : "aluno_id"
    VINCULO_COBRANCA |o..o{ PAGAMENTO : "vinculo_cobranca_id"
    ALUNOS ||..o{ VINCULO_COBRANCA : "aluno_id"
    TURMA |o..o{ VINCULO_COBRANCA : "turma_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Ficha do aluno, seção "Vínculos de Cobrança"]

[SUBSTITUIR POR PRINT ATUAL: Novo vínculo de cobrança (Avulsa, Mensalidade e Pacote)]

[SUBSTITUIR POR PRINT ATUAL: Novo plano Semestral/Anual com parcelas]
