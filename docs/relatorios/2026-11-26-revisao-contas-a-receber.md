# Revisão de Contas a receber (card [IA] Contas a receber)

Data: 2026-11-26. Base: commit 3bb246d. O defeito que o card listava (texto longo) já tinha sido tratado pela spec 082. Testes: `ValidacaoSistematica/PagamentosRevisaoTests.cs`.

## Erros confirmados na API real
| # | Erro | Efeito |
|---|---|---|
| C1 | O anexo guarda o tipo de arquivo **declarado por quem envia**: um arquivo com assinatura de PDF enviado como `text/html` é devolvido como `text/html` | a tela abre o anexo numa aba da própria aplicação; um arquivo assim poderia executar código nela (execução não demonstrada) |
| C2 | Voltar uma conta de "Pago" para "Pendente" ou "Cancelado" mantém a data de pagamento | data errada; um novo pagamento conserva a data antiga |
| C3 | Marcar como "Atrasado" grava esse texto, e a conta some do filtro "Atrasado" | conta vencida desaparece da cobrança |
| C4 | Apagar descrição ou observações na edição não apaga | a tela diz que salvou |
| C5 | Aula de **outro aluno** pode ser incluída na conta | cobrança ligada à aula errada |
| C6 | A mesma aula repetida dá "Erro inesperado" e **a conta fica gravada pela metade** | conta duplicada na nova tentativa |
| C7 | Valor muito grande dá "Erro inesperado" | |
| C8 | Anexo com nome muito longo dá "Erro inesperado" | |

## Por leitura de código
| # | Achado |
|---|---|
| C9 | "Hoje" é calculado em UTC: depois das 21h (no fuso do Brasil) a conta que vence hoje já aparece atrasada, e a registrada como paga recebe a data de amanhã |

## Também vale para Contas a pagar
C1 e C8 usam o mesmo código de anexo. C2, C3, C4, C7 e C9 devem ser conferidos no card [IA] Contas a pagar.

## Dados locais
Nenhuma conta com status ou anexo afetado (7 pagas com data, 1 pendente sem data; o único anexo é PDF).

## Resoluções (spec 088)
| Erro | Resolução |
|---|---|
| C1 | O tipo do anexo vem do conteúdo, ao gravar e ao entregar (receber e pagar) |
| C2 | Sair de "Pago" apaga a data de pagamento |
| C3 | "Atrasado" saiu da tela e da validação; o filtro usa o status calculado (inclui antigos gravados) |
| C4 | Descrição e observações apagadas são apagadas |
| C5, C6 | Aulas do próprio aluno, uma vez cada, ainda não cobradas; conta e aulas gravadas num único passo |
| C7 | Teto de 99.999.999,99 |
| C8 | Nome do anexo encurtado para caber, mantendo a extensão |
| C9 | "Hoje" pelo relógio do sistema (também em contas a pagar, parcelas e relatórios, que tinham o mesmo cálculo) |

Decisões de 2026-11-26: conta paga ou cancelada não muda de valor, vencimento, forma de pagamento nem competência; aula já cobrada é recusada.

## Verificação
- `dotnet test`: 935 aprovados. Bateria sistemática na API real: 460/460; dados limpos e conferidos.
- Frontend: `tsc`, `eslint` e `build` sem erro. Conferência no navegador pendente (parte 9 do roteiro).
- MUST NOT: sem banco, sem exclusão nem atualização em massa, sem regra nova no frontend.

## Ficou de fora
- A edição não permite apagar categoria nem competência já informadas.
- Registros antigos gravados como "Atrasado" não entram nas somas de pendentes dos relatórios (não há nenhum no banco local).

Sem commit/push.
