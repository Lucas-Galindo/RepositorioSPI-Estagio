# Implementation Plan: Correções de Contas a pagar

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-26

## Constitution Check
I: nada apagado. II: a trava passa a um lugar só (`Common/ContaEncerrada`), usado por contas a receber e a pagar. III: "Marcar como Atrasado" sai da tela e da validação. Sem violações.

## Design
`ContaPagarService`: limpar a data ao desfazer o pagamento; filtro Atrasado pelo status calculado; `TextoOpcional` em favorecido e observações; trava. Validadores: teto do valor e status. Controller: 409 no PUT. Frontend: tirar o botão e enviar os textos como estão. Sem banco.

## Pesquisa
Mesmas decisões da spec 088 (sem migração: a data é limpa no serviço). A trava foi extraída em vez de copiada.
