# Spec 085 — Home explica o período inválido sem perder o filtro

Data: 2026-11-26.

## Problema
Na Home, quando a consulta do painel era recusada, o bloco com os filtros de aluno e período sumia: sem motivo na tela e sem como corrigir a data sem recarregar. Regressão da spec 083 (antes dela a consulta respondia zeros), encontrada antes de qualquer publicação.

## Resolução
Um arquivo, `frontend/app/(app)/dashboard/page.tsx`: o bloco aparece quando há dados **ou** erro; a mensagem do servidor é mostrada abaixo dos filtros; o painel anterior é descartado no erro.

## Verificação
- `tsc --noEmit`, `eslint` e `npm run build` sem erro.
- MUST NOT: só esse arquivo mudou no frontend; a página não compara datas nem repete limites; agenda da semana intacta.
- **Falta** a conferência no navegador (roteiro em `2026-11-26-roteiro-teste-navegador.md`, parte 6).

Sem commit/push.
