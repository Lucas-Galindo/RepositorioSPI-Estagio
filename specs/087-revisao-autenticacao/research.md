# Research: spec 087

| # | Decisão | Motivo | Alternativas rejeitadas |
|---|---|---|---|
| R1 | Renovar ao receber 401, não por relógio | cobre abas suspensas e relógio errado; um só ponto | temporizador (falha com o computador em repouso) |
| R2 | Tokens vigentes fora do estado do React | atualizar o estado recarregaria telas que buscam dados quando a sessão muda, apagando o que se digita | propagar a sessão nova a todas as telas |
| R3 | `navigator.locks` para uma renovação por vez entre abas; ler o token mais recente dentro do bloqueio | evita duas abas gastarem o mesmo token | mensagens entre abas (mais código) |
| R4 | Só aceitar a renovação se o perfil continuar o mesmo | outra aba pode ter entrado com outra conta | trocar de identidade em silêncio |
| R5 | `UPDATE` condicional para o uso único | atômico no banco, sem transação nova | bloqueio em memória (não cobre duas instâncias) |
| R6 | A bateria assina um token de aluno com a chave local | sem login de aluno, é o jeito de continuar provando que as rotas o recusam | remover 85 casos de permissão |
