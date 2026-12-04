# Período invertido nas listas (spec 095) — 2026-12-03

## Problema (reproduzido)
- Aulas, Contas a receber e Contas a pagar respondiam **lista vazia** com a data final antes da inicial, parecendo "não há registro".
- Nas três telas, quando uma consulta falhava, os totais e a contagem continuavam mostrando o resultado do filtro anterior.

## Correção
- As três listas recusam com a mesma mensagem já usada na Home e nos relatórios (spec 083): "A data final do periodo nao pode ser anterior a data inicial."
- Com erro, os totais mostram "—" e a contagem some. Os filtros continuam na tela.
- Período válido, uma data só ou nenhuma: sem mudança. Banco, serviços e cálculos inalterados.
- Um teste novo reprova qualquer consulta futura da API com duas datas que fique sem a recusa.

## Verificação
- Testes unitários: 957/957 (950 antes + 7).
- API real: 400 nas três listas e nos sete relatórios com período; consultas válidas com as mesmas contagens de antes (11 aulas, 8 contas a receber, 2 a pagar).
- Chrome automatizado, claro e escuro: 44/44, incluindo Home e Agenda sem pedido recusado.
- `tsc`, `eslint` e `build` sem erro. Nenhum dado criado ou alterado pelos testes.

## Como testar no navegador
1. Em cada uma das três listas, informe "de" 01/01/2026 e "até" 01/01/2025: aparece a explicação e, nas contas, os totais viram "—".
2. Corrija a segunda data ou clique em "Limpar filtros": a lista volta.
3. Datas iguais ou só uma delas continuam funcionando.

## Observado e não corrigido
- Em Aulas, um intervalo de **horário** invertido (de 18:00 a 08:00) ainda responde lista vazia.
- Enquanto se trocam as duas datas, o aviso pode aparecer por um momento e some ao ajustar a segunda.
