# Spec 084 — Limite de tentativas de login

Data: 2026-11-26. Origem: card de Backlog "Segurança: limitar tentativas de login com senha errada".

## Mudança
- 5 falhas em 15 minutos para o mesmo login + endereço bloqueiam por 15 minutos (429, com `Retry-After` e mensagem na tela de login). Teto de 30 falhas por endereço.
- A tentativa é reservada antes de conferir a senha (pedidos em paralelo não passam do limite); variações de maiúsculas, acentos e espaços contam juntas; a resposta não revela se o usuário existe.
- Números configuráveis em `Seguranca:Login` (`MaximoPorLogin`, `MaximoPorIp`, `JanelaMinutos`).

## Verificação
- `dotnet test`: 895 aprovados. API real, `AuthTests` e `AuthAprofundadoTests`: 30/30. Dados limpos e conferidos.
- MUST NOT: sem banco nem frontend; `AutenticacaoService`, refresh, logout e recuperação de senha sem mudança.

## Atenção para produção
- A contagem fica em memória (uma instância; reiniciar zera).
- Atrás de proxy reverso é preciso repassar o endereço real (ForwardedHeaders); sem isso o teto por endereço vale para todos juntos.
- Ataque distribuído por muitos endereços ganha 5 tentativas em cada um (escolha para um terceiro não conseguir trancar a conta da professora).

Sem commit/push.
