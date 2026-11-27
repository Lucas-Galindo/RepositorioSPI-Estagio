# Research: spec 086

| # | Decisão | Motivo | Alternativas rejeitadas |
|---|---|---|---|
| R1 | Nulo mantém, "" apaga | preserva o contrato atual para quem não envia o campo | nulo apagar (quebraria pedidos parciais) |
| R2 | CPF gravado só com dígitos; comparação tira a pontuação do gravado | cobre dados antigos sem migração; o índice único passa a pegar os novos | migração dos antigos (altera dados; não há local) |
| R3 | Regra de matrícula num só lugar | três caminhos matriculam; hoje cada um confere uma coisa | repetir o `if` |
| R4 | Filtrar o excluído na geração, não na consulta | a consulta é usada só ali, e o teste do job cobre a regra | desativar vínculos ao excluir (rejeitado pela usuária/usuário) |
| R5 | Edição exige e-mail no pedido | decisão "obrigatório ter e-mail"; o formulário sempre envia | exigir só quando enviado (deixaria aluno antigo sem e-mail para sempre) |
