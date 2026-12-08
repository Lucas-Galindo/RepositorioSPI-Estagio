# Estória 2: Gerenciar Alunos

<!-- ERS v1.4, p. 10 a 12. Fase 2, Lote 1: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** parcial (cadastro, lista, edição, exclusão e reativação implementados; matéria principal e busca por matéria não implementadas; login do aluno adiado)

COMO professora, quero gerenciar o cadastro dos meus alunos (listar, buscar, cadastrar, alterar e excluir), para manter organizadas as informações de contato e de acesso de cada aluno atendido.

## Especificação do Requisito

**Fluxo de Cadastro:**

1. Professora acessa "Alunos" e clica em "Novo aluno".
2. Informa nome completo, CPF (opcional), Telefone do aluno e Email do aluno (obrigatório). <!-- spec 086: e-mail e senha obrigatórios -->
3. Informa a senha do aluno e o Email do Responsável. A senha fica guardada para o login próprio do aluno, que está **adiado**: hoje o aluno não consegue entrar (spec 087 FR-007; decisão 4 em decisoes.md).
4. Informa o Valor da aula (obrigatório) e, se quiser, seleciona a Turma (opcional). Turma de pacote ou turma inativa é recusada. <!-- spec 063, 086 -->
   - Informa também o endereço: CEP, rua e número são obrigatórios; bairro, cidade, estado e complemento são opcionais. Ao digitar o CEP, o sistema preenche o endereço automaticamente (consulta ViaCEP). <!-- código: AlunoForm.tsx -->
   - **Matéria principal: não implementado.** O campo previsto na v1.4 não existe no cadastro. <!-- decisão 5 em decisoes.md; não há o campo no código -->
5. O sistema valida a unicidade do CPF (quando informado), comparando só os dígitos, e a do e-mail, que não pode já pertencer a outro acesso (professora, aluno ou Administrador). Telefones têm os caracteres e o tamanho validados. <!-- spec 080, 081, 086 -->
6. Confirma o cadastro; o sistema gera automaticamente o RA (único) e define o aluno como Ativo. A geração do RA e o cadastro acontecem juntos: se um falhar, nenhum é gravado. <!-- spec 080 -->

**Fluxo Alternativo — Aluno menor de idade:**

7. Se o aluno for menor de idade, o sistema exige o preenchimento do Telefone e do Email do Responsável antes de permitir salvar o cadastro. O endereço do responsável pode ser informado; a opção "Mesmo endereço do aluno" copia o endereço do aluno. <!-- spec 081, 086; código: AlunoForm.tsx -->

**Fluxo de Listagem/Busca:**

8. A professora acessa "Alunos" e visualiza a lista, podendo filtrar por status (seletor) e buscar por nome ("Buscar por nome...") ou por RA ("Buscar por RA..."). A lista mostra Aluno, RA, Turma(s), Telefone, Valor da aula, Cobrança, Tipo e Status. <!-- spec 003, 068, 072; código: alunos/page.tsx. A v1.4 tinha este passo sob o fluxo de menor de idade -->
   - **Busca por matéria: não implementado.** A spec 003 (FR-005) prevê, mas o código não tem; vale o código. <!-- decisão 6 em decisoes.md -->

**Fluxo de Alteração:**

9. A professora seleciona um aluno na lista, abre a ficha, escolhe "Editar", altera os campos permitidos e salva. O e-mail continua obrigatório e não pode ser apagado. <!-- spec 026, 086, 091 -->

**Fluxo de Exclusão (lógica):**

10. A professora seleciona "Excluir" na ficha do aluno e confirma. <!-- spec 026: há confirmação -->
11. O sistema altera o aluno para Inativo, sem remover o registro do banco, preservando o histórico de aulas (via AULA_ALUNOS) e pagamentos vinculados. A cobrança mensal automática ignora alunos excluídos. <!-- spec 086 -->

**Fluxo de Reativação:**

12. Na ficha de um aluno inativo, a professora seleciona "Reativar" e o aluno volta a Ativo. <!-- spec 026 -->

**Frequência:** a frequência exibida do aluno é o número de presenças em aulas realizadas e não excluídas. <!-- spec 096 -->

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
    class AlunoTurma {
        +int AlunoId
        +int TurmaId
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
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AlunoTurma
    Turma "1" --> "0..*" AlunoTurma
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
    ALUNOS_TURMA {
        int aluno_id PK, FK
        int turma_id PK, FK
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
    ALUNOS ||--o{ ALUNOS_TURMA : "aluno_id"
    TURMA ||--o{ ALUNOS_TURMA : "turma_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Alunos (lista)]

[SUBSTITUIR POR PRINT ATUAL: Cadastrar novo aluno]

[SUBSTITUIR POR PRINT ATUAL: Ficha do aluno (Editar, Excluir, Reativar)]

Diferenças do protótipo da v1.4 (p. 12) para a tela atual: <!-- código: AlunoForm.tsx, alunos/page.tsx -->
- Não há "Matéria principal".
- O formulário inclui endereço (CEP, rua, número, bairro, cidade, estado, complemento) e, para menor de idade, o endereço do responsável.
- "Valor hora/aula" aparece como "Valor da aula".
- O formulário não tem o campo "Status de atividade": o status é alterado pela ficha (Excluir e Reativar).
