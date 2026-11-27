# Roteiro de teste no navegador — specs 080 a 085

## Antes de começar
1. **Reinicie a API e o frontend** (`.\run-dev.ps1`). Uma API que já estava aberta continua com o código antigo.
2. A migração 29 já está aplicada no banco local.
3. Crie os dados de teste com o prefixo `TESTE-`, para reconhecê-los depois.
4. Para colar um texto grande, rode no PowerShell e cole no campo (troque o número): `'a' * 2001 | Set-Clipboard`

Marque cada linha com ✅ ou ❌. Se der ❌, anote o que apareceu.

## 1. E-mail de login único (080) — Alunos > Novo
| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 1.1 | Cadastrar `TESTE-A` com um e-mail novo e senha | cadastra | |
| 1.2 | Cadastrar `TESTE-B` com o mesmo e-mail (tente também em MAIÚSCULAS) | "Ja existe um acesso com este e-mail." e nada é criado | |
| 1.3 | Cadastrar aluno com o e-mail da professora ou do admin | mesma mensagem | |
| 1.4 | Editar `TESTE-A` e salvar sem mudar o e-mail | salva | |
| 1.5 | Cadastrar dois alunos sem e-mail | os dois são criados | |
| 1.6 | Usar o mesmo e-mail **de responsável** em dois alunos | permitido | |
| 1.7 | Cadastrar com turma, endereço e responsável | tudo aparece nos detalhes e o aluno está na turma | |

## 2. Validação do aluno (081) — Alunos > Novo e Editar
| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 2.1 | Telefone do aluno `telefone-abc` | mensagem sobre o Telefone do aluno | |
| 2.2 | Telefone `(11) 99999-0000` | aceita | |
| 2.3 | Estado `12` | mensagem sobre a sigla do estado | |
| 2.4 | Número com 11 caracteres | "O campo Numero deve ter no maximo 10 caracteres." | |
| 2.5 | Rua com 151 caracteres | mensagem com o limite de 150 | |
| 2.6 | E-mail preenchido e senha vazia | pede a senha, sem "Erro inesperado" | |
| 2.7 | Depois de qualquer recusa, abrir a lista de alunos | nenhum aluno pela metade | |

Não dá para testar pela tela, porque o próprio navegador barra antes: CEP vazio, e-mail sem `@` e menor de idade sem e-mail do responsável. Os três têm teste automatizado.

## 3. Textos longos em contas (082) — Financeiro
| # | Onde | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|---|
| 3.1 | Contas a receber > Nova | Observações com 2001 caracteres | mensagem com o limite de 2000 | |
| 3.2 | mesma tela | Observações com 2000 | salva | |
| 3.3 | Contas a pagar > Nova | Fornecedor/favorecido com 151 | mensagem com o limite de 150 | |
| 3.4 | mesma tela | Descrição com 256 | mensagem com o limite de 255 (não "obrigatoria") | |
| 3.5 | Editar uma conta de cada tipo | repetir 3.1 e 3.3 | mesmas mensagens | |

## 4. Período invertido (083)
Use início `31/12/2026` e fim `01/01/2026`.
| # | Tela | O que deve acontecer | OK? |
|---|---|---|---|
| 4.1 | Financeiro | mensagem "A data final do periodo nao pode ser anterior a data inicial." | |
| 4.2 | Relatórios > Financeiro | mesma mensagem | |
| 4.3 | As duas telas, com início igual ao fim | funciona, sem mensagem | |
| 4.4 | As duas telas, só com uma das datas | como antes | |

Os relatórios de Alunos, Turmas e Pagamentos **não** mostram essa mensagem (ficam vazios). É esperado; há um card no Backlog para isso.

## 5. Limite de tentativas de login (084)
**Não use o seu e-mail nos erros**, para não ficar 15 minutos bloqueada(o). Se bloquear, reiniciar a API zera a contagem.
| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 5.1 | Errar 5 vezes a senha de `teste-bloqueio@exemplo.com` | 5 vezes a mensagem normal de login inválido | |
| 5.2 | Tentar a 6ª vez | "Muitas tentativas de login. Aguarde 15 minuto(s) e tente novamente." | |
| 5.3 | Entrar com a sua conta, certa, logo em seguida | entra normalmente | |
| 5.4 | Com um aluno de teste: errar 4 vezes e depois acertar; sair e errar mais 4 | não bloqueia (o acerto zera) | |

O aluno que entra cai numa área que ainda não funciona para ele: é a decisão pendente, não um defeito deste teste.

## 6. Home com período inválido (085)
| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 6.1 | Na Home, período `31/12/2026` até `01/01/2026` | mensagem do período; **os filtros continuam na tela**; os dois cartões mostram "—" | |
| 6.2 | Corrigir a data final para `31/12/2026` | mensagem some; pacotes e números voltam | |
| 6.3 | Com o período inválido, escolher um aluno | filtros e mensagem continuam | |
| 6.4 | Início igual ao fim | sem mensagem | |
| 6.5 | Fechar a janela da API e mudar um filtro | mensagem de falha; filtros continuam | |
| 6.6 | Olhar a agenda da semana durante 6.1 | continua igual | |
| 6.7 | Repetir 6.1 no tema claro e no escuro | mensagem legível nos dois | |

## Problemas conhecidos (não marcar como falha)
- Mensagens do servidor aparecem sem acentos.
- Não há contador de caracteres nos campos; o limite aparece ao salvar.
- Listas de Aulas e de contas ainda não foram testadas com período invertido.

## 7. Correções do módulo de Alunos (086)
**Atenção:** esta parte muda os itens 1.5 e 2.6: agora **todo aluno novo precisa de e-mail e senha**. O item 1.5 (dois alunos sem e-mail) deixa de valer.

| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 7.1 | Novo aluno sem e-mail ou sem senha | o navegador não deixa salvar | |
| 7.2 | Editar um aluno e apagar o e-mail | não salva | |
| 7.3 | Editar e trocar o e-mail por outro livre | salva | |
| 7.4 | Editar, apagar telefone, complemento e CPF, salvar e reabrir | os três ficam vazios | |
| 7.5 | Cadastrar com CPF `529.982.247-25` e depois outro com `52998224725` | o segundo é recusado | |
| 7.6 | CPF com letras | "O CPF informado e invalido." | |
| 7.7 | Novo aluno escolhendo uma turma de pacote | recusado com a explicação; aluno não é criado | |
| 7.8 | Excluir um aluno e tentar matriculá-lo numa turma (tela da turma), se ele aparecer na lista | recusado | |
| 7.9 | Valor da aula `1000000000` | mensagem com o limite | |

A pausa da mensalidade de aluno excluído acontece na geração mensal automática; não dá para provocar pela tela (tem teste automatizado).

## 8. Sessão e recuperação de senha (087)
**Atenção:** o aluno não entra mais. No item 5.4, ao acertar a senha o aluno vê o aviso do item 8.5 (o acerto continua zerando o limite).

| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 8.1 | Entrar, deixar a aba aberta por 25 minutos e então abrir outra tela | abre normalmente, sem pedir login | |
| 8.2 | Entrar, começar a preencher um cadastro, esperar 25 minutos e salvar | salva, e o que foi digitado não se perde | |
| 8.3 | Com "Manter conectada", abrir duas abas, fechar o navegador e reabrir as duas | as duas conectadas | |
| 8.4 | Entrar em duas abas e trocar a senha numa delas; esperar 25 minutos e usar a outra | volta ao login com "Sua sessão expirou. Entre novamente." | |
| 8.5 | Entrar com e-mail (ou RA) e senha de um aluno | "O acesso do aluno ainda nao esta disponivel." | |
| 8.6 | "Esqueci a senha": pedir um código, pedir outro e tentar o primeiro | o primeiro é recusado; o segundo funciona | |
| 8.7 | Pedir o código 4 vezes seguidas | "Muitos pedidos. Aguarde 15 minuto(s) e tente novamente." | |

O 8.6 troca a sua senha de verdade: guarde a nova. Reiniciar a API zera os limites.

## 9. Contas a receber (088)
| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 9.1 | Marcar uma conta como Pago e depois voltar para Pendente | a data de pagamento some | |
| 9.2 | Abrir uma conta | não existe mais o botão "Marcar como Atrasado" | |
| 9.3 | Conta vencida e não paga, filtro "Atrasado" | aparece | |
| 9.4 | Editar uma conta paga mudando o valor | recusa dizendo para voltar a Pendente | |
| 9.5 | Editar uma conta paga mudando só as observações | salva | |
| 9.6 | Editar e apagar descrição e observações | ficam vazias | |
| 9.7 | Nova conta com uma aula que já tem conta | recusa dizendo a data da aula | |
| 9.8 | Valor `1000000000` | mensagem com o limite | |
| 9.9 | Anexar um PDF e uma foto e abrir cada um | abrem normalmente | |
| 9.10 | Depois das 21h, conta que vence hoje | aparece Pendente, não Atrasado | |

## 10. Contas a pagar (089)
| # | O que fazer | O que deve acontecer | OK? |
|---|---|---|---|
| 10.1 | Marcar como Pago e voltar para Pendente | a data de pagamento some | |
| 10.2 | Abrir uma conta | não existe "Marcar como Atrasado" | |
| 10.3 | Conta vencida e não paga, filtro Atrasado | aparece | |
| 10.4 | Editar conta paga mudando o valor | recusa | |
| 10.5 | Editar conta paga mudando favorecido e observações | salva | |
| 10.6 | Apagar favorecido e observações | ficam vazios | |
| 10.7 | Valor `1000000000` | mensagem com o limite | |
