# Implementation Plan: Correções de Contas a receber

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-26

## Constitution Check
I: nada apagado. II: regras no backend; a tela só exibe a recusa. III: a opção "Marcar como Atrasado" sai da tela e da validação (era gravada e não tratada). Sem violações.

## Design (ver research.md)
- `AnexoValidator`: `TipoPeloConteudo` e `NomeSeguro`; usados ao gravar e ao entregar, em contas a receber e a pagar.
- `PagamentoService`: status diferente de Pago limpa a data; filtro Atrasado pelo status efetivo; aulas distintas, do aluno e ainda não cobradas (`IPagamentoRepository.ListarAulasJaCobradasAsync`); conta e vínculos num único salvamento; trava de conta paga/cancelada; texto vazio apaga (`Common/TextoOpcional`, reaproveitado pelo `AlunoService`).
- Validadores: teto do valor; status só Pendente, Pago ou Cancelado.
- "Hoje": `DateTime.Now` no lugar de `DateTime.UtcNow` onde vira data.
- Controller: declarar 409 no POST e no PUT.
- Frontend: tirar o botão "Marcar como Atrasado"; edição envia descrição e observações como estão.

## Fora de escopo
Demais itens de Contas a pagar (card próprio); apagar categoria/competência pela edição.
