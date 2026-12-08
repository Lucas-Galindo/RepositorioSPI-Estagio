# Estória 21: Recuperar Senha e Manter a Sessão

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 002 (US4), 043, 084, 087; RecuperacaoSenhaService.cs; AuthController.cs -->

**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada (a professora recupera a senha; o aluno não entra no sistema)

COMO professora, quero recuperar minha senha por e-mail e ter minha sessão renovada com segurança, para voltar a acessar o sistema sem expor meus dados e sem precisar entrar de novo a toda hora.

## Especificação do Requisito

**Fluxo de Recuperação de Senha:**

1. Na tela de login, a professora seleciona "Esqueci minha senha" (`/recuperar-senha`) e informa o e-mail. <!-- spec 043; código: EsqueciSenhaForm.tsx -->
2. O sistema responde da mesma forma para um e-mail cadastrado e ativo e para um não cadastrado ou inativo, para não revelar quais e-mails existem. Só a professora recebe o código; falhas reais de envio ficam no registro do servidor, sem mudar a resposta. <!-- spec 043 FR-003, FR-004; código: RecuperacaoSenhaService -->
3. Para uma conta válida, o sistema envia por e-mail um código de uso único com validade de 15 minutos. Pedir um novo código invalida os anteriores. <!-- spec 087 FR-006; código: SenhaResetToken -->
4. Há limite de pedidos por endereço; a recusa informa quanto tempo aguardar. <!-- spec 087 FR-005 -->
5. A professora informa o código, a nova senha (mínimo 8 caracteres, alfanumérica) e a confirmação. O sistema atualiza a senha, invalida os códigos anteriores e encerra as sessões abertas. <!-- spec 002; spec 087 FR-006 -->

**Fluxo de Sessão:**

6. O acesso vale 15 minutos e a renovação, 7 dias. Quando o acesso vence, o sistema o renova automaticamente e repete a ação uma única vez; sem renovação possível, leva ao login com "Sua sessão expirou. Entre novamente." <!-- spec 087 FR-001, FR-002; appsettings Jwt -->
7. Cada token de renovação gera no máximo uma nova sessão, mesmo com pedidos simultâneos. Com "Manter conectada", as abas do navegador compartilham o token mais recente, e uma recusa não apaga um token mais novo gravado por outra aba. <!-- spec 087 FR-003, FR-004 -->
8. O token de acesso não fica no armazenamento do navegador; tokens e senhas não são registrados em log. <!-- spec 087 FR-008 -->
9. Ao sair (logout), a sessão é encerrada. <!-- código: AuthController (logout) -->

O limite de tentativas de login está na Estória 7.

## Diagrama de Classe do Contexto

<!-- Fase 4: diagrama extraído das entidades do código (src/SPI.Domain/Entities). O diagrama completo está em diagramas/classes.md. O diagrama do PDF v1.4 foi substituído; as diferenças estão em diagramas/diferencas.md. -->

```mermaid
classDiagram
    class SenhaResetToken {
        +long Id
        +int ProfessorId
        +string TokenHash
        +DateTime CriadoEm
        +DateTime ExpiraEm
        +bool Usado
    }
    class RefreshToken {
        +long Id
        +int UsuarioId
        +PerfilUsuario Perfil
        +string TokenHash
        +DateTime CriadoEm
        +DateTime ExpiraEm
        +DateTime? RevogadoEm
        +string? SubstituidoPorTokenHash
        +string? IpCriacao
        +string? UserAgent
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
    class PerfilUsuario {
        <<enumeration>>
        Professor
        Aluno
        Admin
    }
    Professor "1" --> "0..*" SenhaResetToken
```

## Diagrama de ER do Contexto

<!-- Fase 4: diagrama extraído do banco MySQL (information_schema). O ER completo está em diagramas/er.md. -->

```mermaid
erDiagram
    SENHA_RESET_TOKEN {
        bigint id PK
        int professor_id FK
        varchar(255) token_hash UK
        datetime criado_em
        datetime expira_em
        tinyint(1) usado
    }
    REFRESH_TOKEN {
        bigint id PK
        int usuario_id
        varchar(20) perfil
        varchar(255) token_hash UK
        datetime criado_em
        datetime expira_em
        datetime revogado_em "opcional"
        varchar(255) substituido_por_token_hash "opcional"
        varchar(45) ip_criacao "opcional"
        varchar(255) user_agent "opcional"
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
    PROFESSOR ||..o{ SENHA_RESET_TOKEN : "professor_id"
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Esqueci minha senha (pedido do código)]

[SUBSTITUIR POR PRINT ATUAL: Redefinir senha (código e nova senha)]
