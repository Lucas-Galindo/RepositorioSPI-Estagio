# Estória 7: Autenticar Usuário

<!-- ERS v1.4, p. 20 a 22. Fase 2, Lote 1: reescrita com base nas specs e no código. Classificação passo a passo em rastreio.md -->

**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA · **Situação:** parcial (professora e Administrador autenticam; login do aluno adiado)

COMO usuário do sistema (professora ou aluno), quero me autenticar informando e-mail e senha, para acessar de forma segura as funcionalidades correspondentes ao meu perfil.

> **Login do aluno: adiado.** O aluno tem e-mail e senha cadastrados, mas hoje o sistema recusa o login dele com "O acesso do aluno ainda nao esta disponivel." <!-- spec 087 FR-007; decisão 4 em decisoes.md -->

## Especificação do Requisito

**Fluxo Básico:**

1. Usuário acessa a tela de login. Não há seleção de perfil: existe um único campo "E-mail ou RA". <!-- spec 043; código: LoginForm.tsx. A v1.4 previa abas "Professora" e "Aluno" -->
2. Informa E-mail (ou RA) e Senha e confirma (clicando em "Entrar" ou pela tecla Enter). Pode marcar "Manter conectada". <!-- spec 043 -->
3. O sistema identifica o cadastro pelo que foi digitado: se contém "@", é um e-mail, procurado entre Professor, Aluno e Administrador, nessa ordem; se não contém "@", é um RA, procurado entre os Alunos. <!-- spec 043 -->
4. O sistema compara a Senha informada com o hash armazenado; a senha nunca é guardada em texto. <!-- spec 087 -->
5. Se a validação for bem-sucedida, o sistema inicia a sessão autenticada e redireciona o usuário: o Administrador para a tela de cadastro da professora (`/admin/cadastrar-professora`) e a professora para o Dashboard (`/dashboard`). <!-- spec 043, 044 -->

**Sessão:** o acesso vale 15 minutos e é renovado automaticamente (renovação de 7 dias, de uso único a cada troca). Se a renovação falhar, o usuário volta ao login com "Sua sessão expirou. Entre novamente." <!-- spec 087; código: appsettings Jwt, AuthContext -->

**Fluxo Alternativo - Falha na Autenticação:**

6. Se o e-mail/RA ou a senha não conferem, o sistema recusa o login (401) com "E-mail, senha ou perfil invalidos.", sem informar qual dado está errado, e mantém o usuário na tela de login. <!-- código: CredenciaisInvalidasException; a v1.4 tratava aqui a expiração por inatividade, o que era outro assunto -->
7. Se houver tentativas demais, o sistema bloqueia temporariamente: no máximo 5 falhas em 15 minutos para o mesmo login e endereço, e 30 por endereço; a resposta é 429 com o tempo de espera. <!-- spec 084 -->
8. Se o login for de aluno, o sistema recusa (403) com "O acesso do aluno ainda nao esta disponivel." <!-- spec 087 FR-007 -->

**Removido da v1.4:** "Caso o usuário fique inativo por um determinado período, o sistema expira a sessão automaticamente." A decisão da spec 087 é não expirar por inatividade; a sessão só termina pelo vencimento do acesso sem renovação, por logout ou por troca de senha. <!-- spec 087; decisão 8 em decisoes.md -->

**Recuperação de senha:** descrita em estória nova (Fase 3). A tela "Esqueci minha senha" existe no login. <!-- specs 043, 087 -->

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
    class PerfilUsuario {
        <<enumeration>>
        Professor
        Aluno
        Admin
    }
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

```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Login]

Diferenças do protótipo da v1.4 (p. 22) para a tela atual: <!-- código: LoginForm.tsx -->
- Não há abas "Professora" e "Aluno": o campo é único, "E-mail ou RA".
- Permanecem o painel lateral ("Sua rotina de ensino, organizada em um só lugar."), o título "Bem-vinda de volta", a opção "Manter conectada", o link "Esqueci minha senha", o botão "Entrar" e o texto "Ainda não tem cadastro? Fale com a professora responsável".
- O selo "Protótipo conceitual — sem autenticação real" não existe: a autenticação é real.
