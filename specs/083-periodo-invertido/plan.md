# Implementation Plan: Período invertido

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-26

- `Application/Common/Periodo.cs`: `Periodo.Invertido(inicio, fim)` (verdadeiro só com as duas datas e fim < início) e a mensagem.
- `Api/Filters/PeriodoValidoAttribute.cs`: filtro de ação que lê os dois parâmetros pelo nome e responde 400 antes de chamar o serviço. Aplicado em `DashboardController` e `FinanceiroController` (`periodoInicio`/`periodoFim`) e `RelatoriosController` (`inicio`/`fim`).
- Sem banco, serviço ou frontend. Constitution Check: sem violações (regra no backend).

**Pesquisa**: um filtro único evita repetir o `if` em várias ações; alternativa rejeitada: validar em cada serviço (exigiria exceção nova mapeada para 400).
