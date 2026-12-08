# Estória 16: Relatório do Período da Agenda

<!-- ERS v1.4, p. 42 a 44. Fase 2, Lote 6: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA · **Situação:** API implementada, sem tela (exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório analítico do período da minha agenda, para entender a taxa de ocupação e a distribuição das minhas aulas ao longo do tempo.

> **API implementada, sem tela** (decisão 2 em decisoes.md). O relatório existe no servidor (`GET /api/relatorios/periodo-agenda`), mas não há tela. <!-- spec 016 -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório do Período da Agenda" — uma tela própria dentro de Relatórios, diferente da Agenda operacional (Estória 10) e do Relatório de Agenda (Estória 12): aqui não há listagem aula a aula, apenas indicadores agregados. **Sem tela.** <!-- spec 016 -->
2. Informa os filtros: Período, Turma e/ou Matéria. Sem período, vale o mês corrente. <!-- spec 016 FR-001 -->
3. O sistema consulta as Aulas cadastradas dentro do período e filtros informados.
4. O sistema calcula a quantidade de aulas **por dia** (a v1.4 dizia "por dia/semana"; a semana não foi implementada), o total de aulas Agendadas, Realizadas e Canceladas e a Taxa de Ocupação, que é o percentual de aulas Realizadas sobre o total de aulas do período filtrado. <!-- spec 016 FR-001 a FR-003 -->
5. **Exportação em PDF ou CSV: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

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
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Materia "1" --> "0..*" Aula
    Turma "0..1" --> "0..*" Aula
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
    MATERIAS ||..o{ AULA : "materia_id"
    TURMA |o..o{ AULA : "turma_id"
    MATERIAS |o..o{ TURMA : "materia_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

Sem tela atual a mostrar (API implementada, sem tela).

Observação sobre o protótipo da v1.4 (p. 44): a imagem que a v1.4 colocava sob esta estória é a tela "Aulas — Agenda mensal e painel operacional" (calendário, "Matérias mais lecionadas", "Próximas aulas do mês"); ela pertence à Estória 10 (Agenda) e foi removida daqui. <!-- inconsistência registrada em rastreio.md -->
