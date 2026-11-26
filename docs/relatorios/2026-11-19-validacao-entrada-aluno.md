# Spec 081 — Validação de entrada do cadastro de aluno

Data: 2026-11-19. Origem: card de Backlog "Bug: validação de entrada do cadastro de aluno", achado pela bateria sistemática.

## Causas e correções (só backend, sem banco nem frontend)
- 500 "Value cannot be null": a regra de senha rodava com valor nulo depois de falhar; agora a cadeia para na primeira falha (`Cascade(Stop)`), tanto no e-mail quanto na senha.
- CEP vazio aceito: o `.When` no fim da cadeia condicionava também o "obrigatório"; agora vale só para a regra de formato (`ApplyConditionTo.CurrentValidator`), no cadastro e na edição (aluno e responsável).
- Novas regras: telefone (dígitos, espaço, + - ( )), estado (2 letras) e tamanho máximo igual ao das colunas (telefones 20, número 10, rua 150, complemento/bairro/cidade 100, e-mails 150) para aluno e responsável.

## Verificação
- `dotnet test`: 872 aprovados (848 + 24 novos em `AlunoValidatorsTests`).
- API real + bateria `AlunosTests`: 34/34 (antes 15 falhas). Limpeza por IDs, contagens iguais à linha de base.
- MUST NOT: nenhuma alteração em frontend, banco, Infrastructure ou `AlunoService` por esta spec; o diff removeu só as quatro linhas `.When` do CEP e a chamada de senha (ganhou Cascade).

## Pendências
Sem commit/push (spec 080 e 081 estão no working tree). Telefones antigos fora do formato só travam a edição se reenviados.
