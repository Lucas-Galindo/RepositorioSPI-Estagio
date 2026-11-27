# Revisão da Autenticação (card [IA] Autenticação)

Data: 2026-11-26. Os dois defeitos que o card listava já tinham sido tratados pelas specs 080 e 084. Esta é uma revisão nova de login, sessão e recuperação de senha, no backend e no frontend.

## Erros encontrados
| # | Erro | Efeito | Como foi confirmado |
|---|---|---|---|
| A1 | O frontend não renova o token de acesso durante o uso; ele vence em 15 minutos (mais 5 de tolerância) | depois disso toda tela falha com "erro inesperado" e o que estava sendo digitado não salva; não volta sozinho para o login | leitura do código: `lib/api/client.ts` não trata 401 e `AuthContext` só renova ao recarregar |
| A2 | O token de renovação, que deveria valer uma vez só, aceita pedidos simultâneos | 8 pedidos com o mesmo token geraram 8 sessões; um token copiado pode ser reaproveitado | API real: `AuthRevisaoTests.Refresh_simultaneo_...` |
| A3 | Com "Manter conectada", duas abas disputam o token salvo | a aba que perde a disputa apaga o token que a outra acabou de gravar | leitura do código: `AuthContext` |
| A4 | O limite do "esqueci a senha" é um só para todo o sistema, não por endereço como o comentário diz | 3 pedidos de qualquer pessoa impedem a professora de recuperar a senha por 15 minutos | leitura do código: `AddFixedWindowLimiter` em `Program.cs` |
| A5 | A recusa por esse limite vem sem texto | a tela mostra "Ocorreu um erro inesperado" | API real: `AuthRevisaoTests.Limite_do_esqueci_senha_...` |
| A6 | Pedir um código novo não invalida os anteriores; trocar ou redefinir a senha também não | um e-mail antigo com código ainda serve para trocar a senha dentro dos 15 minutos | leitura do código: `RecuperacaoSenhaService`, `ProfessorService.AlterarSenhaAsync` |
| A7 | O aluno consegue entrar e cai na área da professora, que não funciona para ele | tela quebrada | achado anterior (card de decisão no Backlog) |

## Observações sem correção proposta
- Pelo tempo de resposta dá para inferir se um e-mail existe (o "esqueci a senha" espera o envio; o login só calcula a senha quando o usuário existe). Com uma única professora, o ganho para um atacante é pequeno.
- Depois de sair ou trocar a senha, o token de acesso já emitido continua válido até vencer (característica do JWT).
- O limite de tentativas de login fica em memória e, atrás de proxy, precisa do endereço real (card "Implantação").

## Resoluções (spec 087)
| Erro | Resolução |
|---|---|
| A1 | Ao receber 401 a tela renova o acesso e repete o pedido; os tokens novos ficam fora do estado do React, então nada do que está sendo digitado se perde. Sem renovação possível, volta ao login com "Sua sessão expirou" |
| A2 | O token é revogado por um UPDATE condicional antes de emitir o novo: de pedidos simultâneos, só um segue |
| A3 | Uma renovação por vez, inclusive entre abas; a recusa só apaga o token salvo se ele ainda for o recusado; falha de rede não apaga nada |
| A4, A5 | Limite do "esqueci a senha" por endereço, com a mensagem de quanto aguardar |
| A6 | Pedir um código, redefinir ou trocar a senha invalida os anteriores |
| A7 | Login de aluno com a senha certa é recusado: "O acesso do aluno ainda nao esta disponivel." Sessões de aluno antigas não são renovadas |

Decisões de 2026-11-26: sem expiração por inatividade; login do aluno recusado.

## Verificação
- `dotnet test`: 923 aprovados. Bateria sistemática na API real: 449/449; dados limpos e conferidos.
- Navegador (Chrome automatizado, 401 simulado): 8/8 — uma só renovação para várias chamadas, tela segue sem erro, token de acesso fora do armazenamento, sessão irrecuperável volta ao login com aviso, duas abas com "Manter conectada" sobrevivem a recargas juntas.
- Frontend: `tsc`, `eslint` e `build` sem erro.
- Não verificado: o vencimento real do token (esperar 20 minutos) e o envio do código por e-mail depois da invalidação — parte 8 do roteiro.

Sem commit/push.
