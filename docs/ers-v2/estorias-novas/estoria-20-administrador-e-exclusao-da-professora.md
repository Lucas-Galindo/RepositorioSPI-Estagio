# Estória 20: Administrar o Acesso da Professora

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 002 (FR-008), 044, 046, 054; AdminSeeder.cs; ProfessorController.cs -->

**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO Administrador do sistema, quero cadastrar a professora e, quando necessário, excluí-la com confirmação por código e reativá-la, para manter sob controle seguro o acesso único da professora ao sistema.

## Especificação do Requisito

**Fluxo de Acesso do Administrador:**

1. O Administrador é criado automaticamente na primeira execução do sistema, com o e-mail e a senha definidos na configuração (`AdminSeed`, fora do código). Não há tela para cadastrar outro Administrador. <!-- código: AdminSeeder.cs; spec 002 FR-008 -->
2. Ao entrar, o Administrador é levado à tela de cadastro da professora (`/admin/cadastrar-professora`) e não vê o Dashboard nem o sino de notificações. <!-- specs 043, 044; código: Header.tsx -->
3. Nessa tela, o Administrador cadastra a professora (única) e consulta ou altera os dados dela (Estória 1). <!-- spec 002; ProfessorController (admin) -->

**Fluxo de Exclusão da Professora (com 2FA):**

4. Na "Zona de risco" da tela, apenas o Administrador vê o botão "Excluir Professor". <!-- spec 044 FR-001 -->
5. O sistema mostra um aviso destacado: excluir a única professora cadastrada torna o sistema inacessível para a rotina normal até uma nova professora ser cadastrada. O Administrador confirma ("Entendi, enviar código de confirmação"). <!-- spec 044 FR-006 -->
6. O sistema gera um código de verificação e o envia por e-mail ao endereço cadastrado da própria professora que será excluída, em texto dirigido a ela, e registra qual Administrador pediu a exclusão. Se a professora não tem e-mail, o pedido é recusado com mensagem clara. <!-- spec 054 FR-001 a FR-004 (substitui o destino da spec 044, que era o Administrador) -->
7. O código expira em 15 minutos e vale uma única vez; pedir um novo código invalida o anterior; um código errado, expirado ou já usado é recusado sem revelar o correto. Se o e-mail falhar, o Administrador é avisado e pode pedir o reenvio. <!-- spec 044 FR-003 a FR-005, FR-011; spec 054 FR-005 -->
8. O Administrador informa o código e confirma. O sistema desativa a professora de forma lógica (`Ativo = false`), sem apagar nenhum dado (turmas, alunos, aulas, histórico financeiro). A professora desativada não consegue entrar. Cancelar, ou não concluir, não altera nada e deixa de valer aquele código. <!-- spec 044 FR-007, FR-008, FR-010 -->

**Fluxo de Reativação:**

9. O Administrador seleciona "Reativar Professor"; o acesso é restaurado, sem novo código. <!-- spec 044 FR-009; código: PATCH /api/professor/admin/reativar -->

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
    class Admin {
        +int Id
        +string Nome
        +string Email
        +string Senha
        +bool Ativo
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
    class ExclusaoProfessorToken {
        +long Id
        +int AdminId
        +int ProfessorId
        +string TokenHash
        +DateTime CriadoEm
        +DateTime ExpiraEm
        +bool Usado
    }
    Admin "1" --> "0..*" ExclusaoProfessorToken
    Professor "1" --> "0..*" ExclusaoProfessorToken
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
    ADMIN {
        int id PK
        varchar(150) nome
        varchar(150) email UK
        varchar(255) senha
        tinyint(1) ativo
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
    EXCLUSAO_PROFESSOR_TOKEN {
        bigint id PK
        int admin_id FK
        int professor_id FK
        varchar(255) token_hash UK
        datetime criado_em
        datetime expira_em
        tinyint(1) usado
    }
    ADMIN ||..o{ EXCLUSAO_PROFESSOR_TOKEN : "admin_id"
    PROFESSOR ||..o{ EXCLUSAO_PROFESSOR_TOKEN : "professor_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Administração da professora (cadastro e consulta)]

[SUBSTITUIR POR PRINT ATUAL: Zona de risco (aviso e código de confirmação)]
