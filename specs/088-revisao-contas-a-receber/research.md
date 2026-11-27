# Research: spec 088

| # | Decisão | Motivo | Alternativas rejeitadas |
|---|---|---|---|
| R1 | Tipo do anexo pelo conteúdo também na entrega | cobre arquivos já gravados sem alterar dados | corrigir os registros |
| R2 | Limpar a data de pagamento no serviço, após a procedure | evita migração | alterar a procedure (mais um passo em produção) |
| R3 | Conta e aulas num `SaveChanges` | transação única | transação explícita |
| R4 | Travar só quando o valor enviado difere do atual | o formulário reenvia todos os campos | recusar qualquer edição |
