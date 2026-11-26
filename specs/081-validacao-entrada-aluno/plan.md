# Implementation Plan: Validação de entrada do cadastro de aluno

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-19

## Summary
Só backend/Application: ajustar `CadastrarAlunoRequestValidator` e `AtualizarAlunoRequestValidator` (FluentValidation) com regras compartilhadas numa extensão em `Common/ValidationExtensions.cs`. Sem banco, sem frontend, sem contrato novo (400 já é o formato existente do `ValidationException`).

## Technical Context
.NET 10, FluentValidation, xUnit com testes de validador diretos. Constitution Check: sem violações (nenhuma exclusão física, regra no backend, sem lógica no frontend, sem migração).

## Design (ver research.md)
- R1 `500 "Value cannot be null (input)"`: a regra `Senha!` roda `Must` com null depois de `NotEmpty` falhar → usar `.Cascade(CascadeMode.Stop)` nas regras de senha e de e-mail do cadastro de aluno.
- R2 CEP "" aceito: o `.When(...)` no fim da cadeia `NotEmpty().Matches().When()` vale para a cadeia toda → trocar por `ApplyConditionTo.CurrentValidator` só no `Matches`.
- R3 Novas extensões: `TelefoneValido()` (regex `^[0-9 +\-()]+$`), `EstadoValido()` (`^[A-Za-z]{2}$`), e `MaximumLength` por campo (limites do banco).
- R4 Edição: mesmas regras de tamanho/formato nos campos enviados (não nulos); a regra de endereço obrigatório assimétrica não muda, exceto o CEP "" que passa a ser recusado.

## Estrutura
`src/SPI.Application/Common/ValidationExtensions.cs`, `Alunos/Validators/*.cs`, testes em `tests/SPI.Application.Tests/Alunos/AlunoValidatorsTests.cs`.
