# Estória 13: Relatório de Histórico do Aluno

<!-- ERS v1.4, p. 34 a 37. Fase 2, Lote 5: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Saída · **Complexidade de Implementação:** BAIXA · **Situação:** API implementada, sem tela (exportação PDF/CSV não implementada)

COMO professora, quero emitir um relatório com o histórico de aulas de um aluno específico, para acompanhar seu progresso e frequência ao longo do tempo.

> **API implementada, sem tela** (decisão 2 em decisoes.md). O relatório existe no servidor (`GET /api/relatorios/historico-aluno/{alunoId}`), mas não há tela de relatório. A ficha do aluno mostra a próxima aula, a frequência, as turmas e as contas a receber recentes. <!-- spec 013; código: alunos/[id]/page.tsx -->

## Especificação do Requisito

1. Professora acessa "Relatórios" e seleciona "Relatório de Histórico do Aluno". **Sem tela:** só pela API. <!-- spec 013 -->
2. O sistema deve exibir um seletor que permita escolher qualquer aluno cadastrado (por nome ou RA). **Sem tela.** Na API, o aluno é informado pelo identificador. <!-- spec 013 -->
3. Após selecionar o aluno, informa os filtros de Período, Status e/ou Turma (parâmetros da API). <!-- spec 013 FR-001 -->
4. O sistema consulta as aulas em que o aluno esteve vinculado (via AULA_ALUNOS) dentro do período informado. <!-- código: RelatorioService.ObterHistoricoAlunoAsync -->
5. O sistema devolve o histórico com Data, horários, Matéria, Turma e Status de cada aula, além do percentual de frequência: presenças reais do aluno divididas pelas aulas "Realizadas" no mesmo filtro, nunca acima de 100%, e 0% quando não há aula realizada. <!-- spec 013 FR-001, FR-002; specs 033 e 096 -->
6. **Exportação em CSV ou PDF: não implementado.** Nenhuma exportação existe no sistema. <!-- decisão 3 em decisoes.md -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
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
    class AulaAluno {
        +int AulaId
        +int AlunoId
        +bool? Presente
        +string? MotivoNaoRegistro
        +int? VinculoCobrancaId
        +bool Reposicao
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
    AULA_ALUNO {
        int aula_id PK, FK
        int aluno_id PK, FK
        tinyint(1) presente "opcional"
        varchar(30) motivo_nao_registro "opcional"
        int vinculo_cobranca_id FK "opcional"
        tinyint(1) reposicao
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
    ALUNOS ||--o{ AULA_ALUNO : "aluno_id"
    AULA ||--o{ AULA_ALUNO : "aula_id"
    MATERIAS |o..o{ TURMA : "materia_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Ficha do aluno (próxima aula, frequência, turmas, contas a receber)]

Observação sobre o protótipo da v1.4 (p. 37): a tela "Dashboard individual do aluno" corresponde hoje à ficha do aluno (Estória 2), com "Próxima aula", "Frequência" ("N presença(s) em N aula(s) realizada(s)"), "Turmas" e "Contas a receber recentes" (na v1.4, "Pagamentos"); não é uma tela de relatório. <!-- código: alunos/[id]/page.tsx -->
