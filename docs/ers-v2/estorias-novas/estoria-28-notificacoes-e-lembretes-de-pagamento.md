# Estória 28: Receber Notificações e Enviar Lembretes de Pagamento

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 059, 060, 062, 064, 066; NotificacoesController.cs; RegraLembretePagamento.cs; NotificacoesSino.tsx -->

**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO professora, quero ser avisada no sistema sobre pendências (aula sem frequência, aula próxima, pagamento atrasado e plano a renovar) e que o sistema lembre os alunos dos pagamentos pendentes, para não deixar nada importante passar.

## Especificação do Requisito

**Centro de Notificações:**

1. O sino do cabeçalho (só da professora; o Administrador não o vê) mostra a quantidade de notificações ativas não lidas, sem número quando é zero, e reconsulta a cada minuto com a tela aberta. A lista mostra as notificações das próprias aulas e alunos, das mais recentes para as mais antigas, distinguindo lidas e não lidas, com filtros por grupo (Todas, Aulas, Pagamentos e Planos). Abrir uma notificação a marca como lida, sem resolvê-la. <!-- specs 059 FR-006 a FR-009, 060; código: NotificacoesSino.tsx -->
2. Há quatro tipos, com no máximo uma notificação por aula ou por aluno, nunca duplicada entre verificações: <!-- código: TipoNotificacao.cs -->
   - **Aula sem frequência:** aula ativa "Agendada" cujo término já passou, sem frequência registrada. Mostra data e horário, matéria, turma (ou "Atendimento individual" com o aluno) e o botão "Ir para a aula". Aula em andamento não gera aviso. Some quando a frequência é registrada ou a aula é cancelada ou excluída. Vale para aulas antigas também, sem data de corte. <!-- spec 064 FR-010 a FR-014; spec 059 -->
   - **Aula em breve:** aula agendada que começa em breve (véspera, a partir das 08:00). <!-- código: AulaFutura; spec 060 -->
   - **Pagamento pendente:** um por aluno com pagamento "Pendente" vencido antes de hoje. O popup lista, por pendência, a descrição ou o vínculo, o valor, o vencimento, os dias em atraso e um atalho para o registro. Resolve quando o aluno não tem mais pendência e reaparece, como não lida, se voltar a ter. <!-- spec 060 FR-001 a FR-005 -->
   - **Renovação de plano:** aluno com plano Semestral ou Anual que termina em até 15 dias ou já terminou, sem renovação. <!-- spec 062 FR-014 -->
3. Uma notificação resolvida só volta se a situação voltar (a mesma notificação é reativada, como não lida). <!-- spec 059 FR-012 -->

**Lembrete de Pagamento Pendente por e-mail:**

4. Na aba Lembretes, a parte "Lembretes de pagamento" tem uma regra editável pela professora: ligada ou desligada, dia da semana e hora (padrão: segunda-feira, 08:00). <!-- spec 060 FR-010; spec 066; código: LembretePagamentoSection.tsx -->
5. Na regra ativa, a partir da hora do dia configurado, o sistema envia um e-mail por aluno com pendência vencida antes desse dia, ao e-mail do aluno e ao do responsável; nunca envia mais de um e-mail com sucesso por aluno por dia de envio e nunca envia e-mail à professora. <!-- spec 060 FR-006, FR-007 -->
6. Envio com falha é registrado e tentado de novo nas execuções seguintes do mesmo dia. Cada tentativa fica registrada com data e hora, aluno, destinatários e resultado, e o histórico aparece na aba. <!-- spec 060 FR-008, FR-009 -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
    class Notificacao {
        +int Id
        +int ProfessorId
        +TipoNotificacao Tipo
        +int? AulaId
        +int? AlunoId
        +DateTime CriadaEm
        +DateTime? LidaEm
        +DateTime? ResolvidaEm
    }
    class RegraLembretePagamento {
        +int Id
        +bool Ativo
        +int DiaSemana
        +TimeOnly Hora
    }
    class EnvioLembretePagamento {
        +int Id
        +int AlunoId
        +DateOnly DataEnvio
        +DateTime TentadoEm
        +string Destinatarios
        +string Resultado
        +int Tentativas
        +string? Detalhe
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
    class Professor {
        +int Id
        +string Nome
        +string Cpf
        +string Email
        +string Senha
        +string? Telefone
        +bool Ativo
    }
    class TipoNotificacao {
        <<enumeration>>
        AulaPendente
        AulaFutura
        PagamentoPendente
        RenovacaoPlano
    }
    Professor "1" --> "0..*" Aula
    Aluno "1" --> "0..*" EnvioLembretePagamento
    Aula "0..1" --> "0..*" Notificacao
    Aluno "0..1" --> "0..*" Notificacao
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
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
    PROFESSOR {
        int id PK
        varchar(150) nome
        varchar(14) cpf UK
        varchar(150) email UK
        varchar(255) senha
        varchar(20) telefone "opcional"
        tinyint(1) ativo
    }
    PROFESSOR ||..o{ AULA : "professor_id"
    ALUNOS ||..o{ ENVIO_LEMBRETE_PAGAMENTO : "aluno_id"
    ALUNOS |o..o{ NOTIFICACAO : "aluno_id"
    AULA |o..o{ NOTIFICACAO : "aula_id"
    PROFESSOR ||..o{ NOTIFICACAO : "professor_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Sino e lista de notificações]

[SUBSTITUIR POR PRINT ATUAL: Popup de notificação (aula sem frequência e pagamento pendente)]

[SUBSTITUIR POR PRINT ATUAL: Lembretes, parte "Lembretes de pagamento" (regra e histórico)]
