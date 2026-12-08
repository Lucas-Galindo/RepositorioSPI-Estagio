# Estória 1: Gerenciar Professor


**Classificação:** Básica · **Complexidade de Implementação:** BAIXA · **Situação:** implementada

COMO professora responsável pelo sistema, quero gerenciar meu cadastro (visualizar, cadastrar e alterar meus dados), para manter minhas informações de acesso e contato sempre atualizadas.

## Especificação do Requisito

**Fluxo de Cadastro (na instalação do sistema):**

Ao instalar o sistema, o Administrador (conta criada na instalação) informa Nome, CPF, Email e Senha para criar o cadastro único da professora. <!-- spec 002 FR-001; spec 080 -->

1. O sistema valida que o CPF é único e possui formato e dígito verificador válidos. <!-- spec 002 -->
2. O sistema valida que o Email é único e possui formato válido. A unicidade vale entre professora, alunos e Administrador: o mesmo e-mail não pode servir a dois acessos (erro 409, "Ja existe um acesso com este e-mail."). <!-- spec 080 FR-007 -->
3. O sistema valida que a Senha possua no mínimo 8 caracteres e é alfanumérica. <!-- spec 002 -->
4. O sistema salva o cadastro da professora. <!-- spec 019: a entidade PessoaInfo da v1.4 nunca existiu; o texto "Professor → PessoaInfo" foi removido -->

Limites dos campos: Nome obrigatório, até 150 caracteres; Telefone opcional, até 20 caracteres. <!-- spec 002; validators do código -->

**Fluxo de Visualização e Alteração:**

5. A professora autenticada acessa a tela "Meu Perfil" e visualiza seus dados (Nome, CPF, Email, Telefone).
6. A professora edita Nome, Email e/ou Telefone e salva as alterações. O CPF é exibido, mas não é editável. <!-- código: perfil/page.tsx -->

**Fluxo alternativo — Alteração de Senha:**

7. A professora acessa a opção "Alterar senha" dentro do Meu Perfil.
8. O sistema solicita a senha atual para confirmação.
9. A professora informa a senha atual e a nova senha (mínimo 8 caracteres, alfanumérica).
10. Se a senha atual conferir, o sistema atualiza a senha; caso contrário, exibe erro e mantém a senha anterior.
11. Ao alterar a senha, as outras sessões da professora são encerradas e ela vê "Senha alterada com sucesso. Faça login novamente." <!-- spec 002 FR-006 -->

**Funcionalidades relacionadas, descritas nas Estórias 20 e 21:** exclusão da professora com código de confirmação (2FA) e reativação; recuperação de senha pela tela "Esqueci minha senha".

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Professor.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: professor.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Meu Perfil]
