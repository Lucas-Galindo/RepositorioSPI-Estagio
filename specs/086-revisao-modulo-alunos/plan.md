# Implementation Plan: Correções do módulo de Alunos

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-26

## Summary
Backend (validadores, `AlunoService`, regra de matrícula, geração de mensalidade) e o formulário de aluno. Sem migração.

## Constitution Check
- I: nada é apagado fisicamente; vínculo do excluído fica guardado.
- II: regras no backend; o formulário só marca campos obrigatórios (padrão já usado) e envia o que a professora digitou.
- III, IV: sem opção nova; senha continua só como hash.
- V: substitui o e-mail opcional da spec 003 e o cenário "vários sem e-mail" da 080 (FR-009 registra).

## Design (ver research.md)
- `Alunos/Validators`: cadastro exige `Email` e `Senha`; edição exige `Email`; CPF só `11 dígitos` ou `000.000.000-00` (aparado) + dígito verificador; `ValorAula` até 99.999.999,99.
- `AlunoService`: no cadastro, texto vazio vira nulo e CPF vira dígitos; na edição, campo ausente (nulo) mantém e vazio apaga.
- `AlunoRepository.ExisteCpfAsync`: compara pelos dígitos (tira `.` e `-` do que está gravado).
- `Application/Turmas/RegrasDeMatricula.cs` (novo): turma excluída, aluno excluído e turma de pacote; usada por `AlunoService.CadastrarAsync`, `TurmaService.VincularAlunoAsync` e na matrícula feita por `VinculoCobrancaService`.
- `MensalidadeDispatcherService`: pular vínculo cujo aluno está inativo.
- `AlunoForm.tsx`: `required` em e-mail (e senha no cadastro); na edição, enviar "" nos campos opcionais esvaziados.
- Bateria: `CorpoAluno` e os corpos de aluno passam a ter e-mail e senha.

## Fora de escopo
Campo de senha na edição; normalizar CPFs antigos; mudar cobranças já geradas; lembretes de cobranças existentes.
