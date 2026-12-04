# Implementation Plan: Recusar período invertido nas listas

**Spec**: [spec.md](spec.md) | **Date**: 2026-12-03

## Design
- `AulasController.Listar`: `[PeriodoValido("dataInicio", "dataFim")]` e `[ProducesResponseType(400)]`.
- `PagamentosController.Listar` e `ContasPagarController.Listar`: `[PeriodoValido("vencimentoInicio", "vencimentoFim")]` e `[ProducesResponseType(400)]`.
- Telas `aulas`, `financeiro/contas-a-receber` e `financeiro/contas-a-pagar`: com `erro`, totais "—" e contagem vazia. A mensagem do servidor já é exibida pela tela.
- Teste: o filtro recusa nas três listas, e **toda** ação com duas datas na API está coberta por ele com os nomes certos (um nome errado faria o filtro passar direto).

**Constitution Check**: II: a regra fica no servidor. Sem banco. Sem violações.

**Pesquisa**: reaproveitar o filtro da 083; nada novo a criar na aplicação.
