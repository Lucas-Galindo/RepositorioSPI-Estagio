# Spec 092 — Data inexistente é avisada no próprio campo

Data: 2026-11-27. Origem: validação de tela (card do bug de datas).

## Problema
"31/02/2026" era enviada ao servidor e a tela mostrava "One or more validation errors occurred."; "99/99/2026" ou data pela metade eram ignoradas em silêncio, e o formulário ou filtro seguia com o valor anterior.

## Correção
O campo de data (usado no sistema todo) confere se o dia existe; avisa "Essa data não existe." ou "Data incompleta. Use dd/mm/aaaa."; não envia a data errada e impede salvar o formulário. Mudança em `DateInput.tsx`, `lib/calendario.ts`, `dashboard.css` e no script de verificação.

## Verificação
- `verificar-calendario`: 120 (14 novas); `verificar-contraste`, `tsc`, `eslint` e `build` sem erro.
- Chrome automatizado, claro e escuro: 54/54 num filtro (Home e Financeiro) e num formulário (conta a pagar).
- Regressão em aulas e cobranças: sem falha nova (resta só a mensagem em inglês da prévia de repetição, card próprio).

## Como conferir à mão
Financeiro: digitar 31/02/2026 no período. Nova conta a pagar: deixar o vencimento como "10/05" e tentar salvar.

## Fora desta spec
- Anos fora de 1900–2100 agora também são avisados.
- Os campos de mês (competência) e de horário continuam ignorando em silêncio valores inválidos.
