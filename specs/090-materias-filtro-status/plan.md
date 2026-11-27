# Implementation Plan: Filtro de status em Matérias

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-27

Só `frontend/app/(app)/materias/page.tsx`: estado `status`, enviado como `ativo` por `listarMaterias` (já aceita), seletor e botão "Limpar filtros" com as classes de Turmas, e a mensagem de lista vazia conforme haja filtro. A guarda de "última resposta" já existe.

**Constitution Check**: II: o servidor filtra; III: a opção tem implementação (parâmetro `ativo`). Sem violações. **Pesquisa**: repetir o padrão da 073; filtrar na tela foi rejeitado (princípio II). Sem modelo de dados nem contrato novo.
