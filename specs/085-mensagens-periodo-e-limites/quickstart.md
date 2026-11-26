# Quickstart: validar a spec 085

Pré-requisito: API local e `npm run dev` no frontend, login como professora.

| # | Passo | Esperado |
|---|---|---|
| 1 | Home, "Período a partir de" 31/12/2026 e "Período até" 01/01/2026 | mensagem do período; filtros visíveis com as datas; cartões com "—" |
| 2 | Corrigir "Período até" para 31/12/2026 | mensagem some; pacotes e números voltam |
| 3 | Escolher um aluno com o período inválido | filtros e mensagem continuam |
| 4 | Início igual ao fim | sem mensagem |
| 5 | Parar a API e mudar um filtro | mensagem de falha; filtros continuam |
| 6 | Agenda da semana durante o passo 1 | continua igual |
| 7 | Tema claro e escuro, no passo 1 | mensagem legível |
