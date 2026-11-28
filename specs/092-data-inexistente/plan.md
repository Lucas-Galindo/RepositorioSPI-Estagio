# Implementation Plan: Data inexistente é avisada no próprio campo

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-27

## Design
- `lib/calendario.ts`: `textoDataParaIso(texto)` e `problemaDaData(texto)`, usando `lerIso` (já confere mês, dia e ano).
- `components/shared/DateInput.tsx`: usa essas funções; marca o campo (`aria-invalid`), mostra o aviso e aplica `setCustomValidity` (impede o envio do formulário sem mudar nenhum formulário). Escolher ou limpar pelo calendário sincroniza o texto.
- `styles/dashboard.css`: `.date-erro` com os tokens de perigo; sobreposta na barra de filtros (não desloca) e em fluxo dentro de `.field`.
- `scripts/verificar-calendario.mjs`: casos das duas funções.

**Constitution Check**: II: validação de formato do campo, não regra de negócio; o servidor continua validando. Sem banco. Sem violações.

**Pesquisa**: `<input type="date">` nativo rejeitado (a spec 069 o substituiu pelo formato fixo); validar em cada tela rejeitado (19 arquivos usam o campo).
