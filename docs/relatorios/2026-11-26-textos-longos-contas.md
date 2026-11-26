# Spec 082 — Limite de textos em contas a receber e a pagar

Data: 2026-11-26. Origem: card de Backlog "Bug: textos longos demais em contas a receber e contas a pagar dão 500".

## Mudança (só validadores do backend)
- Descrição até 255 e observações até 2000 (contas a receber e a pagar); favorecido até 150. Acima disso: 400 citando campo e limite.
- O limite de 2000 das observações é escolha da spec (a coluna é TEXT); ajustável em `ValidationExtensions.LimiteObservacoes`.
- Corrigido de passagem: descrição longa respondia "A Descricao e obrigatoria".

## Verificação
- `dotnet test`: 878 aprovados.
- API real, baterias `PagamentosTests` e `ContasPagarTests`: 9/9. Dados de teste limpos pelos IDs e conferidos.
- MUST NOT: só os 4 validadores e `ValidationExtensions`; sem banco, frontend, serviço ou corte de texto.

## Pendências
Sem commit/push. Sem `maxLength` no frontend (fora de escopo).
