# Estória 21: Recuperar Senha e Manter a Sessão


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

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: SenhaResetToken, RefreshToken, Professor, PerfilUsuario.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: senha_reset_token, refresh_token, professor.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Esqueci minha senha (pedido do código)]

[SUBSTITUIR POR PRINT ATUAL: Redefinir senha (código e nova senha)]
