# Estória 3: Gerenciar Matéria

<!-- ERS v1.4, p. 12 a 14. Fase 2, Lote 2: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** implementada (busca por nível só na API)

COMO professora, quero gerenciar as matérias que leciono (listar, buscar, cadastrar, alterar e excluir), para organizar meu conteúdo pedagógico livremente, sem me limitar a um único tipo de conteúdo.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Professora acessa "Matérias" e clica em "Nova matéria".
2. Informa nome (obrigatório, até 100 caracteres), Nível de ensino (texto livre, até 100 caracteres, ex.: "Fundamental II", "Inglês Conversação") e Descrição (opcional, até 255 caracteres). <!-- spec 004 FR-001, FR-002; MateriaRequestValidator -->
3. O sistema valida que o nome não se repete entre as matérias já cadastradas (também na alteração, ignorando a própria matéria). <!-- spec 004 FR-001 -->
4. Confirma o cadastro.

**Fluxo de Listagem/Busca:**

5. A professora acessa "Matérias" e visualiza a lista (Nome, Nível, Descrição, Status), podendo filtrar por status (todos, Ativo, Inativo) e buscar por nome. O filtro e a busca são aplicados pelo servidor e combinam entre si; "Limpar filtros" aparece quando há filtro. <!-- spec 004 FR-003; spec 090; código: materias/page.tsx -->
   - **Busca por nível:** existe na API (`GET /api/materias?nivel=`), mas a tela não oferece o campo. <!-- código: MateriaRepository.ListarAsync; materias/page.tsx. A v1.4 e a spec 004 FR-003 previam busca por nome ou nível na lista -->

**Fluxo de Alteração:**

6. A professora seleciona uma matéria e edita Nome, Nível ou Descrição, salvando as alterações. Valores não informados na atualização são preservados. <!-- spec 004 FR-004 -->

**Fluxo de Exclusão (lógica):** <!-- lacuna da v1.4: o título prometia "excluir", mas a estória não tinha o fluxo -->

7. Na tela de detalhes da matéria, a professora seleciona "Excluir" e confirma. O sistema marca a matéria como inativa, sem removê-la, preservando o histórico de aulas vinculadas. <!-- spec 004 FR-005 -->
8. Na matéria inativa, a professora seleciona "Reativar" e a matéria volta a Ativa. <!-- spec 026, 090 -->

**Detalhes da matéria:** a tela de detalhes mostra as aulas cadastradas da matéria (em qualquer status) e os alunos atendidos. <!-- código: materias/[id]/page.tsx -->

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
    Materia "1" --> "0..*" Aula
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
    MATERIAS ||..o{ AULA : "materia_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Matérias (lista)]

[SUBSTITUIR POR PRINT ATUAL: Cadastrar nova matéria]

[SUBSTITUIR POR PRINT ATUAL: Detalhes da matéria (Editar, Excluir, Reativar)]

Diferenças do protótipo da v1.4 (p. 14) para a tela atual: <!-- código: MateriaForm.tsx, materias/page.tsx -->
- O formulário de cadastro mantém Nome*, Nível de ensino e Descrição, com "Cancelar" e "Salvar matéria". Os exemplos de preenchimento são "Matemática" e "Fundamental II" (no protótipo: "Ex.: Biologia" e "Ensino Médio").
- A lista tem seletor de status e busca por nome.
