# Implementation Plan: Home explica o período inválido

**Branch**: `085-mensagens-periodo-e-limites` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)

## Summary

Só um arquivo: `frontend/app/(app)/dashboard/page.tsx`. Guardar a mensagem da falha do painel e desenhar o bloco de filtros quando houver dados **ou** erro.

## Technical Context

Next.js 16 / React 19 / TypeScript. Sem biblioteca nova, sem teste automatizado de frontend no projeto: verificação por `tsc`, `eslint`, `build` e conferência no navegador.

## Constitution Check

- I (exclusão lógica): não se aplica.
- II (validação só no backend): cumprido; a tela só exibe a mensagem recebida, sem comparar datas.
- III, IV: não se aplicam.
- V: complementa 071 e 083, citadas na spec; nenhuma precisa mudar de comportamento descrito além da observação já registrada.

## Design

- Novo estado `erroPainel` (texto), separado do `erro` da agenda.
- No `.then`: `setDashboard(r)` e `setErroPainel("")`. No `.catch`: `setDashboard(null)` (como hoje, para os cartões mostrarem "—") e `setErroPainel(excecao instanceof ApiError ? excecao.message : "Não foi possível carregar o painel.")`. A guarda `atual` continua valendo para os dois.
- Bloco "Pacotes de aulas": condição passa de `dashboard &&` para `(dashboard || erroPainel) &&`; a mensagem aparece abaixo dos filtros; `PacotesPanel` só com `dashboard`.
- Estilo: reaproveitar o bloco de aviso já usado na página (`empty-state` com ícone `warn`); nada de CSS novo.

## Project Structure

`frontend/app/(app)/dashboard/page.tsx` (único arquivo alterado). Documentos em `specs/085-mensagens-periodo-e-limites/`.
