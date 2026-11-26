# Research: spec 085

| # | Decisão | Motivo | Alternativas rejeitadas |
|---|---|---|---|
| R1 | Mostrar os filtros também quando há erro | o filtro está dentro do bloco condicionado aos dados; é a causa de ele sumir | mover o filtro para outro lugar da tela (muda o layout sem necessidade) |
| R2 | Descartar o painel anterior no erro | evita números de outro período parecerem atuais (FR-004) | manter o último painel visível |
| R3 | Exibir `ApiError.message` | a API já devolve o texto; princípio II | comparar datas na tela |
| R4 | Não adicionar `maxLength`/contador nas contas | os formulários já mostram a mensagem do servidor; duplicaria o limite | `maxLength` no HTML |

Sem modelo de dados nem contrato novo.
