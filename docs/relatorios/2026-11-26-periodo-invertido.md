# Spec 083 — Recusar período invertido

Data: 2026-11-26. Origem: card de Backlog "período invertido aceito nas consultas da Home/Financeiro/Relatórios".

- Filtro de ação `PeriodoValido` na Home, no Financeiro e nos Relatórios: fim antes do início responde 400 "A data final do periodo nao pode ser anterior a data inicial.". Com uma data só (ou nenhuma), nada muda.
- `dotnet test`: 885 aprovados. API real, `ConsultasTests`: 24/24; dados limpos e conferidos.
- MUST NOT: nos controllers só atributos e `using`; sem serviço, banco ou frontend; as datas não são trocadas.
- Observação: as telas não mostram o texto do erro (a Home exibe "—"; os relatórios, o erro de carregamento). As listas de Aulas e contas, que também filtram por data, ficaram fora.
- Sem commit/push.

## Correção (análise posterior)
A observação acima estava incompleta: na Home o bloco que contém os campos de período some quando a consulta é recusada (regressão desta spec, ainda não publicada) — tratada na spec 085. Financeiro e relatórios que consultam o servidor já exibem a mensagem da API.
