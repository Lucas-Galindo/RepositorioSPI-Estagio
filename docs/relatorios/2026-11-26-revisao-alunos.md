# Revisão do módulo de Alunos (card [IA] Alunos)

Data: 2026-11-26. Base: commit 593435d. Os defeitos que o card listava já tinham sido tratados pelas specs 080 e 081; esta é uma revisão nova do módulo (backend, formulário e rotinas que usam o aluno). Testes: `ValidacaoSistematica/AlunosRevisaoTests.cs` (descrevem o esperado; falha = erro confirmado).

## Erros confirmados na API real
| # | Erro | Efeito | Teste |
|---|---|---|---|
| E1 | Apagar um campo opcional na edição não apaga (o formulário envia vazio como "não informado") | a tela diz "atualizado com sucesso" e o valor antigo continua | `Apagar_campo_opcional_na_edicao_apaga_de_verdade` |
| E2 | O mesmo CPF com e sem pontuação é aceito duas vezes | dois cadastros da mesma pessoa | `Cpf_repetido_em_outro_formato_recebe_409` |
| E3 | CPF com letras é aceito e gravado como digitado | dado inválido no cadastro | `Cpf_com_letras_recebe_400` |
| E4 | CPF vazio conta como um CPF: o segundo aluno recebe "ja existe um aluno com este CPF" (só via API; a tela envia nulo) | mensagem enganosa | `Cpf_vazio_conta_como_sem_cpf` |
| E5 | Cadastro com turma de pacote matricula direto, sem pacote | fura a regra da spec 063 (aluno em turma de pacote sem cobrança) | `Cadastro_direto_em_turma_de_pacote_recebe_409` |
| E6 | Cadastro aceita turma excluída | matrícula em turma que não existe mais para a professora | `Cadastro_em_turma_excluida_e_recusado` |
| E7 | Aluno excluído pode ser matriculado em turma | aluno inativo volta a aparecer em turma | `Aluno_excluido_nao_entra_em_turma` |
| E8 | Valor da aula muito grande dá 500 | "Erro inesperado" em vez de dizer o limite | `Valor_da_aula_gigante_recebe_400` |

## Achado por leitura de código (não reproduzível pela API)
| # | Achado | Onde |
|---|---|---|
| E9 | A rotina mensal gera mensalidade para aluno **excluído**: excluir o aluno não encerra o vínculo, e a rotina só olha se o vínculo está ativo | `MensalidadeDispatcherService`, `VinculoCobrancaRepository.ListarAtivosPorModalidadeAsync` |

## Suspeita descartada
CPF formatado com espaço no fim não derruba o servidor.

## Situação dos dados locais (consulta só de leitura)
Nenhum CPF gravado e nenhum aluno excluído com vínculo ativo. Produção não foi consultada.

## Resoluções (spec 086)
| Erro | Resolução |
|---|---|
| E1 | Na edição, campo vazio apaga e campo não enviado mantém; o formulário passou a enviar o vazio |
| E2, E3, E4 | CPF só como 11 dígitos ou 000.000.000-00; gravado só com dígitos; repetição comparada pelos dígitos (inclusive contra antigos pontuados); vazio = sem CPF |
| E5, E6, E7 | Regra de matrícula num só lugar (`RegrasDeMatricula`), usada pelo cadastro do aluno, pela turma e pelo cadastro de pacote |
| E8 | Teto de 99.999.999,99 no valor da aula |
| E9 | A geração mensal pula aluno excluído; o vínculo não é alterado e volta a cobrar na reativação |

Decisões tomadas em 2026-11-26: mensalidade pausada enquanto o aluno está excluído; e-mail e senha obrigatórios no cadastro; e-mail pode ser trocado, nunca apagado.

## Verificação
- `dotnet test`: 916 aprovados. Bateria sistemática na API real: 450/450. Dados de teste limpos e conferidos.
- Frontend: `tsc`, `eslint` e `build` sem erro. Conferência no navegador pendente (parte 7 do roteiro).
- MUST NOT: sem mudança em banco, autenticação ou controllers; nenhuma exclusão física nem alteração de cobranças.

## Atenção
- Aluno antigo sem e-mail só salva uma edição depois de informar um. Como a edição não tem campo de senha, ele continua sem acesso.
- A lista de turmas do cadastro ainda mostra turmas de pacote; ao escolher uma, o sistema recusa com a explicação.
- Meses em que o aluno ficou excluído não são cobrados depois.

Sem commit/push.
