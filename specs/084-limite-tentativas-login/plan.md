# Implementation Plan: Limite de tentativas de login

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-26

- `Application/Auth/Services/LimitadorDeLogin.cs`: contador em memória (singleton), com `TimeProvider` para teste; reserva a tentativa antes de conferir a senha.
- `AuthController.Login`: consulta o limitador depois da validação do pedido; 429 com `Retry-After`; sucesso devolve a reserva. `AutenticacaoService` não muda.
- `Program.cs`: registro com os números de `Seguranca:Login`.

**Pesquisa**: o limitador nativo do ASP.NET conta todos os pedidos (inclusive os certos) e não separa por login, que vem no corpo; bloquear a conta no banco permitiria travamento por terceiros e exigiria migração. Constitution Check: sem violações.
