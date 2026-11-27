# Spec 091 — Editar aluno adulto sem exigir responsável

Data: 2026-11-27. Origem: validação de tela do card "[Frontend] Alunos".

## Problema
Aluno adulto com endereço abria na edição com "Aluno é menor de idade" marcado, exigindo telefone e e-mail de um responsável. Com "mesmo endereço", o servidor devolve o endereço do aluno nos campos do responsável, e o formulário concluía que havia um.

## Correção
Só `frontend/components/alunos/AlunoForm.tsx`: os campos de endereço do responsável indicam responsável apenas quando o endereço é diferente do do aluno. Telefone e e-mail do responsável continuam indicando.

## Verificação
- `tsc`, `eslint` e `build` sem erro; só o formulário mudou.
- Chrome automatizado, claro e escuro: 14/14 (adulto abre desmarcado e salva; menor com mesmo endereço ou endereço diferente abre marcado e salvar sem mexer mantém os dados). Dados limpos e conferidos.

## Como conferir à mão
Alunos → um adulto → Editar: a caixa vem desmarcada e salvar funciona. Um menor: vem marcada com os dados do responsável.

## Limite conhecido
Adulto com telefone ou e-mail de responsável preenchidos continua abrindo como menor: o sistema não grava o indicador "menor de idade". Gravá-lo exigiria mudança no banco.
