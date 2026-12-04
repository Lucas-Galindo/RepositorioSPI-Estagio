# Faixas de erro das telas internas (spec 094) — 2026-12-03

## Problema
Nas telas internas, as mensagens de erro e alerta apareciam como texto grande e solto, sem fundo nem cor de erro, nos temas claro e escuro. Podiam passar despercebidas.

## Causa
Os 23 usos internos têm a mesma classe da faixa do login (`.err-banner`), mas o estilo só existia dentro da tela de login (`.spi-login`).

## Correção
Uma regra em `frontend/styles/dashboard.css`, limitada à área logada (`.app`), com os mesmos valores da faixa do login e as cores do tema. O aviso "Registro salvo! Deseja anexar o comprovante agora?" conserva a sua cor própria. Nenhum componente, texto, servidor ou banco mudou.

## Verificação
- Antes: faixas internas sem fundo e sem cor, nos dois temas (10 conferências reprovadas).
- Depois, no Chrome automatizado, claro e escuro: 24/24 em formulário de matéria, prévia da repetição, pop-up de vínculo, aviso de comprovante e zona de risco do Admin.
- Login e recuperação de senha: valores de estilo idênticos aos de antes (7/7).
- Contraste: 48 combinações de tema, nenhum par abaixo de 4,5:1. `tsc`, `eslint`, calendário e `build` sem erro.
- Dados `TESTE-` removidos e conferidos (contagens em 0). A exclusão da professora não foi solicitada.

## Como testar no navegador
1. Matérias > Nova matéria com o nome de uma que já existe: faixa vermelha com ícone.
2. Aulas > Nova aula > repetir > "Ver prévia" em branco: faixa com várias linhas.
3. Financeiro > Contas a Pagar > nova conta > salvar: aviso do comprovante em cor de aviso, com "Agora não" à direita.
4. Repetir no tema escuro e conferir que o login continua igual.
