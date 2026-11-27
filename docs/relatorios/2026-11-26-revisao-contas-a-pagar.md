# Revisão de Contas a pagar (card [IA] Contas a pagar)

Data: 2026-11-26. Base: commit 3397131. O defeito que o card listava (texto longo) já tinha sido tratado pela spec 082; o anexo e o cálculo de "hoje" foram corrigidos na 088. Testes: `ValidacaoSistematica/ContasPagarRevisaoTests.cs`.

## Erros confirmados na API real
| # | Erro | Efeito |
|---|---|---|
| P1 | Voltar uma conta de "Pago" para "Pendente" ou "Cancelado" mantém a data de pagamento | data errada nos relatórios |
| P2 | Marcar como "Atrasado" grava o texto e a conta some do filtro "Atrasado" | despesa vencida desaparece |
| P3 | Apagar favorecido ou observações na edição não apaga | a tela diz que salvou |
| P4 | Valor muito grande dá "Erro inesperado" | |
| P5 | Conta já paga aceita mudança de valor | o que foi pago muda depois |

## Dados locais
2 contas, ambas pagas com data. Nenhuma afetada.

## Resoluções (spec 089)
- P1: sair de "Pago" apaga a data. P2: "Atrasado" saiu da tela e da validação. P3: favorecido e observações apagados são apagados. P4: teto de 99.999.999,99. P5: conta paga ou cancelada não muda valor, vencimento, forma de pagamento nem competência (regra única em `ContaEncerrada`, também usada por contas a receber).

## Verificação
- `dotnet test`: 941. Bateria sistemática na API real: 465/465; dados limpos e conferidos.
- Frontend: `tsc`, `eslint` e `build` sem erro; navegador pendente (parte 10 do roteiro).
- MUST NOT: sem banco, sem exclusão nem atualização em massa, sem regra nova no frontend.

