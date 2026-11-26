# Implementation Plan: Limite de textos em contas

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-26

Só os 4 validadores FluentValidation (`Registrar`/`Atualizar` de Pagamentos e ContasPagar), usando `TamanhoMaximo` (criado na spec 081, `Common/ValidationExtensions.cs`). Sem banco, serviço ou frontend. Constitution Check: sem violações.

**Pesquisa**: o `WithMessage` ao fim de `NotEmpty().MaximumLength(255)` valia só para o `MaximumLength` (texto longo respondia "obrigatória"); cada regra passa a ter sua mensagem. Observações: constante única `LimiteObservacoes = 2000`.
