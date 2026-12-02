# Prévia da repetição de aula: mensagens em português (spec 093) — 2026-12-02

## Problema
Em "Nova aula" > "Repetir esta aula toda semana" > "Ver prévia", com campos em branco:
- aparecia "One or more validation errors occurred.", sem dizer o que faltava;
- com os horários preenchidos e o dia **não escolhido**, a tela enviava o dia como `0` e a prévia era calculada para **domingo**, sem avisar (achado durante a correção).

## Causa
"Ver prévia" não passa pela validação do formulário. A tela enviava `":00"` como horário e `""` como data; o servidor falhava ao ler o corpo, antes do validador. Dia vazio virava `Number("") = 0`.

## Correção
- A tela envia vazio como vazio (`null`), sem inventar valor.
- O servidor aceita a ausência e recusa com mensagem em português; a prévia mostra todas as faltas de uma vez.
- As mensagens de matéria e aluno passaram a "Escolha a materia." e "Escolha o aluno (ou uma turma)." (valem também na aula única).
- Cálculo das datas, limite de 60, conflito de horário e banco: inalterados.

## Verificação
- Reproduzido antes na API real: 5 combinações com resposta em inglês.
- Testes unitários: 950/950 (941 antes + 9 novos).
- `tsc`, `eslint` e `build` do frontend sem erro.
- Chrome automatizado, tema claro e escuro: 20/20. Dados `TESTE-` removidos e conferidos (contagens em 0).

## Como testar no navegador
1. Aulas > Nova aula > marcar "Repetir esta aula toda semana" > "Ver prévia" sem preencher nada: lista em português do que falta.
2. Preencher matéria, aluno, data, horários e número de aulas, **sem** escolher o dia: aviso sobre a linha, nenhuma data.
3. Escolher "Domingo" e pedir a prévia: aparecem domingos.
4. "Agendar aulas" cria a série; a aula única continua como antes.

## Observado e não corrigido
- As faixas de erro das telas internas aparecem sem estilo (texto grande, sem fundo vermelho): o estilo de `.err-banner` só existe para a tela de login. É anterior a esta correção.
- As mensagens do servidor continuam sem acentos, como as demais.
- Um pedido malformado que a tela não produz ainda recebe a resposta padrão em inglês.
