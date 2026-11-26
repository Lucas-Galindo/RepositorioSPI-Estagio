# Implementation Plan: E-mail de login único e cadastro de aluno atômico

**Branch**: `080-email-login-unico` | **Date**: 2026-11-18 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/080-email-login-unico/spec.md`

## Summary

Duas correções ligadas ao cadastro de aluno: (1) um verificador único de **e-mail de login** (aluno, Professora, Admin; sem diferenciar maiúsculas; excluídos contam) usado no cadastro e na edição de aluno e na troca de e-mail da Professora, mais um **índice único** de e-mail entre alunos (migração 29) para fechar a corrida; (2) o cadastro de aluno passa a gravar **tudo numa única chamada atômica** à stored procedure (que ganha o endereço e a turma, e um tratamento de erro com rollback), no lugar dos dois salvamentos de hoje. Detalhes e a razão de não envolver a procedure numa transação do EF em [research.md](research.md).

## Technical Context

**Language/Version**: C# / .NET 10

**Primary Dependencies**: ASP.NET Core, EF Core + Pomelo MySQL, FluentValidation, xUnit

**Storage**: MySQL. Migração 29: índice único `uq_alunos_email` e a procedure `sp_cadastrar_aluno` recriada com endereço, turma e rollback. Ver [data-model.md](data-model.md)

**Testing**: xUnit com fakes (verificador, serviços) + a bateria `ValidacaoSistematica` na API real ([quickstart.md](quickstart.md))

**Target Platform**: aplicação web, uma professora (single-tenant)

**Project Type**: web application (backend em camadas; sem mudança de frontend)

**Constraints**: nenhuma regra de login muda (FR-009); migração só no banco local com backup; a migração recusa rodar com e-mail repetido (FR-004)

## Constitution Check

| Princípio | Avaliação |
|---|---|
| I. Exclusão lógica | ✅ nada é apagado; aluno excluído continua ocupando o e-mail |
| II. Validação de negócio no backend | ✅ a regra mora no verificador do servidor; a tela só mostra a mensagem do 409 |
| III. Sem capacidade configurável sem implementação | ✅ nada configurável novo |
| IV. Autenticação e segredos | ✅ reforça a autenticação (impede tomar o login de outro perfil) |
| V. Documentação | ✅ spec, relatório e cards |

**Resultado**: sem violações. A stored procedure muda (comentário explicando o motivo, como pede a constituição para procedures).

## Project Structure

### Documentation

```text
specs/080-email-login-unico/
├── plan.md, research.md, data-model.md, quickstart.md, tasks.md
└── checklists/requirements.md
```

### Source Code

```text
database/29_email_login_unico_cadastro_atomico.sql        # NOVO
src/SPI.Domain/Repositories/IAlunoRepository.cs            # CadastrarViaProcedureAsync -> CadastrarAsync(NovoAluno)
src/SPI.Domain/Repositories/NovoAluno.cs                   # NOVO (dados do cadastro, sem EF)
src/SPI.Infrastructure/Repositories/AlunoRepository.cs     # chama a procedure completa
src/SPI.Application/Common/EmailLoginUnico.cs (+ interface) # NOVO verificador
src/SPI.Application/Alunos/Services/AlunoService.cs        # usa o verificador; um so passo atomico
src/SPI.Application/Professores/Services/ProfessorService.cs # idem na troca de e-mail da professora
src/SPI.Application/DependencyInjection/...                # registra o verificador
tests/SPI.Application.Tests/Alunos|Professores|Common/     # testes novos; fakes de IAlunoRepository ajustados
```

**Structure Decision**: segue as camadas e o padrão de repositórios com fakes; o verificador é uma classe pequena de aplicação (sem lógica de HTTP).

## Complexity Tracking

Sem violações; nada a justificar.
