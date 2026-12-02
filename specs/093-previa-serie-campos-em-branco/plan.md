# Implementation Plan: Prévia da repetição diz em português o que falta

**Spec**: [spec.md](spec.md) | **Date**: 2026-12-02

## Causa (reproduzida na API)
"Ver prévia" não passa pela validação do formulário. A tela envia `":00"` como horário e `""` como data; a leitura do corpo falha antes do validador e o ASP.NET responde "One or more validation errors occurred.". Dia vazio vira `Number("") = 0` (domingo).

## Design
- `Dtos/RecorrenciaAulaRequest.cs`: `DataInicial`, `DiaSemana`, `HoraInicio` e `HoraFim` passam a aceitar ausência (`null`).
- `Validators/RecorrenciaAulaRequestValidator.cs`: exige a data inicial e as linhas completas (uma mensagem para todas as linhas); sobreposição, ordem dos horários e data final só são comparadas com os valores presentes.
- `Validators/ReferenciasDaAulaRules.cs`: "Escolha a materia." e "Escolha o aluno (ou uma turma)." (vale também para a aula única).
- `Services/AulaService.cs` e `GeradorSerieAulas.cs`: leem `.Value` (só rodam depois do validador); cálculo inalterado.
- `lib/api/aulas.ts` e `AulaForm.tsx`: campo vazio vai como `null`; a prévia mostra todas as mensagens.

**Constitution Check**: II: a validação fica no servidor; a tela só deixa de inventar valores. Sem banco. Sem violações.

**Pesquisa**: rejeitado validar na tela antes do pedido (duplica regra) e trocar a resposta padrão de corpo inválido na API inteira (daria mensagem genérica, sem dizer o que falta, e muda todos os endpoints).
