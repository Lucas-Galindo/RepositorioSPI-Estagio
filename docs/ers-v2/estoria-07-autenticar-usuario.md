# Estória 7: Autenticar Usuário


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

**Recuperação de senha:** descrita na Estória 21. A tela "Esqueci minha senha" existe no login. <!-- specs 043, 087 -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Admin, Professor, Aluno, RefreshToken, PerfilUsuario.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: admin, professor, alunos, refresh_token.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Login]
