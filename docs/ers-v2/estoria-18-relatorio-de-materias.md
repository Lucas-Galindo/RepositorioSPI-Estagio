# Estória 18: Relatório de Matérias

<!-- ERS v1.4, p. 46 a 49. Fase 2, Lote 6: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** API implementada, sem tela (exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório com as matérias cadastradas, para visualizar quais conteúdos estou lecionando e quantas aulas foram ministradas em cada uma.

> **API implementada, sem tela** (decisão 2 em decisoes.md). O relatório existe no servidor (`GET /api/relatorios/materias`), mas não há tela de relatório. A tela de detalhes da matéria (Estória 3) mostra as aulas e os alunos atendidos de uma matéria. <!-- spec 018; código: materias/[id]/page.tsx -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório de Matérias". **Sem tela.** <!-- spec 018 -->
2. Informa os filtros: Nível e/ou Período (parâmetros `nivel`, `inicio` e `fim` da API). <!-- spec 018 FR-001 -->
3. O sistema consulta as Matérias e as Aulas vinculadas a elas dentro do período informado; contam as aulas realizadas. <!-- spec 018 FR-001; spec 096 -->
4. O sistema devolve, para cada matéria: Nome, Descrição, Nível, quantidade de aulas no período e quantidade de alunos atendidos (alunos com presença). **Sem tela.** <!-- spec 018 FR-001; spec 096 -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
    class Materia {
        +int Id
        +string Nome
        +string? Descricao
        +string? Nivel
        +bool Ativo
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
    Aluno "1" --> "0..*" AulaAluno
    Materia "1" --> "0..*" Aula
    Aula "1" --> "0..*" AulaAluno
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
    MATERIAS {
        int id PK
        varchar(100) nome UK
        varchar(255) descricao "opcional"
        varchar(100) nivel "opcional"
        tinyint(1) ativo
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
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Detalhes da matéria (aulas cadastradas e alunos atendidos)]

Observação sobre o protótipo da v1.4 (p. 47): a tela "Dashboard da matéria" (Química, "Alunos atendidos", "Aulas da matéria") corresponde hoje aos detalhes da matéria (Estória 3); não é uma tela de relatório. <!-- código: materias/[id]/page.tsx -->
