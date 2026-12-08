# Estória 19: Gerar Lembrete aos Clientes

<!-- ERS v1.4, p. 48 a 49. Fase 2, Resto: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA · **Situação:** implementada (só canal E-mail)

COMO professora, quero que o sistema gere e envie automaticamente lembretes aos alunos das minhas turmas sobre as próximas aulas, respeitando o canal e a antecedência configurados, para reduzir faltas e esquecimentos.

## Especificação do Requisito

1. O sistema verifica periodicamente os Lembretes com Status = "Pendente" (a cada 60 segundos, por configuração). <!-- código: LembreteDispatcherService; appsettings Lembretes:IntervaloVerificacaoSegundos -->
2. Para cada lembrete, compara a Hora Programada (calculada na Estória 5, com base na próxima aula da turma e na Antecedência configurada) com o horário atual. Os lembretes vencidos são tratados do mais antigo para o mais novo. <!-- código -->
3. Quando a Hora Programada é atingida, o sistema dispara o envio aos Destinatários configurados — alunos ativos da turma e, quando aplicável, seus responsáveis (pelo e-mail do responsável) — pelo único canal existente, E-mail. WhatsApp e SMS foram descontinuados; o Telefone do Responsável não é usado no envio. O e-mail traz a data e a hora da aula e, quando existir, o link temporário da aula. Cada ciclo envia no máximo 10 e-mails (configurável); o restante fica para o ciclo seguinte. <!-- spec 001; spec 067 FR-007; código: ObterEmailsDestinatarios, Lembretes:MaxEmailsPorCiclo -->
4. Em caso de envio bem-sucedido, o sistema altera o Status do lembrete para "Enviado". O status só muda quando todos os destinatários foram tentados: "Enviado" se ao menos um envio teve sucesso e "Falha" se nenhum teve (ou se não há destinatário com e-mail). Quem já foi tentado nunca recebe o mesmo lembrete de novo. <!-- código: LembreteDispatcherService; script database/18_lembrete_destinatarios_tentados.sql -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
    class Lembrete {
        +int Id
        +int TurmaId
        +string Status
        +DateTime HoraProgramada
        +string Destinatarios
        +string Canal
        +int AntecedenciaHora
        +bool Ativo
        +string? DestinatariosTentados
        +int EnviosComSucesso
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
    class AlunoTurma {
        +int AlunoId
        +int TurmaId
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
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AlunoTurma
    Turma "1" --> "0..*" AlunoTurma
    Turma "1" --> "0..*" Lembrete
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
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
    ALUNOS ||--o{ ALUNOS_TURMA : "aluno_id"
    TURMA ||--o{ ALUNOS_TURMA : "turma_id"
    TURMA ||..o{ LEMBRETE : "turma_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Lembretes (parte "Lembretes de aula", com Status Pendente, Enviado e Falha)]

Diferenças do protótipo da v1.4 (p. 49) para a tela atual: <!-- código: lembretes/page.tsx -->
- O canal é sempre E-mail; a tabela tem a coluna "Próxima notificação". Detalhes na Estória 5.
