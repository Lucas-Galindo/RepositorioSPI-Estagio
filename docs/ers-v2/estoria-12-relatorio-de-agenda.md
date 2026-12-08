# Estória 12: Relatório de Agenda

<!-- ERS v1.4, p. 32 a 34. Fase 2, Lote 6: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** API implementada, sem tela (exportação Excel/PDF não implementada)

COMO professora, quero emitir um relatório da minha agenda de aulas, para visualizar de forma organizada os compromissos previstos em um período.

> **API implementada, sem tela** (decisão 2 em decisoes.md; tela adiada em 2026-12-03). O relatório existe no servidor (`GET /api/relatorios/agenda`), mas nenhuma tela o consome. A necessidade de ver a agenda filtrada é atendida pela tela Agenda (calendário, Estória 10) e pela tela Aulas (lista com filtros, Estória 4). <!-- spec 012 FR-002 -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório de Agenda". **Sem tela:** a lista de relatórios mostra só dashboards. <!-- spec 012 FR-002; código: relatorios/page.tsx -->
2. Informa os filtros: Período, Status, Turma e/ou Aluno (parâmetros `inicio`, `fim`, `status`, `turmaId`, `alunoId` da API). <!-- spec 012 FR-001 -->
3. O sistema consulta as Aulas que atendem aos filtros informados.
4. O sistema devolve a lista com Data, Hora Início, Hora Fim, Matéria, Turma/Aluno e Status de cada aula. **Sem tela.** <!-- spec 012 FR-001 -->
5. **Exportação em Excel ou PDF: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md; spec 012 -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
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
    class Materia {
        +int Id
        +string Nome
        +string? Descricao
        +string? Nivel
        +bool Ativo
    }
    class AulaAluno {
        +int AulaId
        +int AlunoId
        +bool? Presente
        +string? MotivoNaoRegistro
        +int? VinculoCobrancaId
        +bool Reposicao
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
    Aluno "1" --> "0..*" AulaAluno
    Materia "1" --> "0..*" Aula
    Turma "0..1" --> "0..*" Aula
    Aula "1" --> "0..*" AulaAluno
    Materia "0..1" --> "0..*" Turma
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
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
    MATERIAS {
        int id PK
        varchar(100) nome UK
        varchar(255) descricao "opcional"
        varchar(100) nivel "opcional"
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
    MATERIAS ||..o{ AULA : "materia_id"
    TURMA |o..o{ AULA : "turma_id"
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    MATERIAS |o..o{ TURMA : "materia_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

Sem tela atual a mostrar (API implementada, sem tela).

Observação sobre o protótipo da v1.4 (p. 34): a imagem que a v1.4 colocava sob esta estória é a tela "Agenda mensal" (calendário, "Matérias mais lecionadas", "Próximas aulas do mês"); ela pertence à Estória 10 e foi removida daqui. <!-- inconsistência registrada em rastreio.md -->
