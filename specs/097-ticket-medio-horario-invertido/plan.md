# Implementation Plan: Ticket médio e horário invertido

**Spec**: [spec.md](spec.md) | **Date**: 2026-12-03

## Design
- `Common/Periodo.cs`: `HorarioInvertido(de, ate)` e a mensagem.
- `Api/Filters/HorarioValidoAttribute.cs`, no molde do `PeriodoValidoAttribute`; aplicado a `AulasController.Listar`. A tela de Aulas já mostra a mensagem e esconde a contagem (095).
- `relatorios/alunos/page.tsx`: divisor passa a ser os alunos distintos entre os pagamentos somados; textos do cartão.
- Nota na spec 074.

**Constitution Check**: II: a recusa fica no servidor. V: nota na 074. Sem banco. Sem violações.
