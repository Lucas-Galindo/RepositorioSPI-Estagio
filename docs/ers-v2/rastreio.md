# Rastreio ERS v1.4 → v2.0

Documento de trabalho da Fase 1. Para cada passo numerado de cada estória da ERS v1.4: a classificação e a spec ou o arquivo de código que a justifica. Nada aqui altera as estórias, que ainda estão com o texto original.

**Como ler.** Passos com sufixo (`3a`, `3b`, `4a`, `4b`, `1a`, `1b`) são passos que misturam coisas com situações diferentes e foram divididos. "sem passo" marca algo que o título prometia e a estória não descreve. Fontes: as 97 specs de `specs/` (as specs 002 a 019 são registros retroativos de cada estória) e o código em `src/` e `frontend/`.

**Legenda.** **mantido** · **alterado** · **removido** · **não implementado** · **a confirmar**. "A confirmar" aparece também como `[A CONFIRMAR: ...]` no texto.

## 1. Resumo numérico

### Passos das 19 estórias

| Classificação | Passos |
|---|---|
| mantido | 47 |
| alterado | 54 |
| removido | 2 |
| não implementado | 19 |
| a confirmar | 2 |
| **Total** | **124** |

### Por estória

| Estória | Título | mantido | alterado | removido | não implementado | a confirmar | Total |
|---|---|---|---|---|---|---|---|
| 1 | Gerenciar Professor | 7 | 4 | 0 | 0 | 0 | 11 |
| 2 | Gerenciar Alunos | 4 | 5 | 0 | 1 | 2 | 12 |
| 3 | Gerenciar Matéria | 5 | 2 | 0 | 0 | 0 | 7 |
| 4 | Gerenciar Aula | 4 | 5 | 0 | 0 | 0 | 9 |
| 5 | Gerenciar Lembretes dos Alunos | 6 | 2 | 1 | 0 | 0 | 9 |
| 6 | Gerenciar Turma | 4 | 3 | 0 | 0 | 0 | 7 |
| 7 | Autenticar Usuário | 1 | 4 | 1 | 0 | 0 | 6 |
| 8 | Registrar Sessão de Aula | 3 | 3 | 0 | 0 | 0 | 6 |
| 9 | Registrar Pagamento | 2 | 6 | 0 | 0 | 0 | 8 |
| 10 | Agendamento | 4 | 0 | 0 | 2 | 0 | 6 |
| 11 | Exibição de Dashboard de Alunos | 1 | 2 | 0 | 0 | 0 | 3 |
| 12 | Relatório de Agenda | 1 | 1 | 0 | 3 | 0 | 5 |
| 13 | Relatório de Histórico do Aluno | 1 | 2 | 0 | 3 | 0 | 6 |
| 14 | Relatório de Pagamentos | 0 | 4 | 0 | 1 | 0 | 5 |
| 15 | Relatório Financeiro | 1 | 3 | 0 | 1 | 0 | 5 |
| 16 | Relatório do Período da Agenda | 1 | 2 | 0 | 2 | 0 | 5 |
| 17 | Relatório de Alunos | 0 | 4 | 0 | 1 | 0 | 5 |
| 18 | Relatório de Matérias | 0 | 0 | 0 | 5 | 0 | 5 |
| 19 | Gerar Lembrete aos Clientes | 2 | 2 | 0 | 0 | 0 | 4 |

### Seções gerais (capítulos 1 a 5)

| Classificação | Seções |
|---|---|
| mantido | 6 |
| alterado | 7 |
| removido | 0 |
| não implementado | 0 |
| a confirmar | 0 |
| **Total** | **13** |

Pontos a confirmar no texto: ver a seção 6 (decisões) e os `[A CONFIRMAR]` das tabelas.

## 2. Estórias, passo a passo

### Estória 1: Gerenciar Professor

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| intro | Cadastro "na instalação do sistema" feito pela própria professora | alterado | O cadastro é feito pelo Admin (POST /api/professor/cadastro-inicial); não há autocadastro e só pode existir uma professora. spec 002 (FR-001); ProfessorController.cs |
| 1 | CPF único, com formato e dígito verificador válidos | mantido | spec 002 (FR-002) |
| 2 | Email único e com formato válido | alterado | spec 002 (FR-003); a unicidade passou a valer entre professora, alunos e Admin: spec 080 |
| 3 | Senha com no mínimo 8 caracteres, alfanumérica | mantido | spec 002 (FR-004) |
| 4 | Salva o cadastro (Professor → PessoaInfo) | alterado | PessoaInfo nunca existiu no código: spec 019; Telefone é opcional: Professor.cs |
| 5 | Tela "Meu Perfil" com Nome, CPF, Email e Telefone | mantido | spec 002 (FR-005); GET /api/professor/me |
| 6 | Edita Nome, Email e/ou Telefone | mantido | spec 002 (FR-005); o CPF não é editável |
| 7 | Opção "Alterar senha" no Meu Perfil | mantido | spec 002 (FR-006); PUT /api/professor/me/senha |
| 8 | Sistema solicita a senha atual | mantido | spec 002 (FR-006) |
| 9 | Informa senha atual e nova (mínimo 8, alfanumérica) | mantido | spec 002 (FR-004, FR-006) |
| 10 | Senha atual confere: atualiza; senão, erro | alterado | spec 002 (FR-006): ao trocar a senha, as sessões abertas em outros dispositivos são revogadas |

### Estória 2: Gerenciar Alunos

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Acessa "Alunos" e clica em "Novo aluno" | mantido | frontend/app/(app)/alunos/novo/page.tsx |
| 2 | Nome, CPF (opcional), Telefone e Email do aluno | alterado | spec 003 (FR-002: CPF opcional); o Email do aluno passou a ser obrigatório: specs 080 e 086; o telefone é validado: spec 081 |
| 3 | Senha do aluno (login próprio) e Email do Responsável | a confirmar | A senha passou a ser obrigatória junto com o Email: spec 086. O login de aluno é recusado hoje: spec 087. [A CONFIRMAR: a senha do aluno continua requisito, mesmo sem acesso do aluno?] |
| 4a | Seleciona a Matéria principal | não implementado | O campo não existe: Aluno.cs; na tela de relatório a matéria principal é derivada das aulas (specs 017 e 096) |
| 4b | Turma (opcional) e Valor da aula | alterado | A turma segue as regras de matrícula e turma de pacote é recusada no cadastro: specs 063 e 086; Valor da aula mantido |
| 5 | Valida a unicidade do CPF (quando informado) | mantido | spec 003 (FR-002); o CPF é comparado só pelos dígitos: spec 086 |
| 6 | Gera o RA e define STATUS_ATIVIDADE = Ativo | alterado | RA gerado de forma atômica pelo banco: spec 080 (003 FR-001); o status é o campo booleano Ativo: Aluno.cs |
| 7 | Menor de idade: exige Telefone e Email do Responsável | alterado | spec 003 (FR-004); endereço do responsável acrescentado: spec 028; correção ao editar adulto: spec 091 |
| 8 | Lista com busca por nome, RA ou matéria e filtro por status | a confirmar | A busca é por nome e RA, com filtro por turma e status (AlunoRepository.ListarAsync); a spec 003 (FR-005) cita matéria, o código não. [A CONFIRMAR: busca por matéria entra na v2.0?] |
| 9 | Seleciona o aluno e edita os campos permitidos | mantido | spec 003 (FR-006, FR-007); specs 086 e 091 |
| 10 | Seleciona "Excluir" no cadastro do aluno | mantido | spec 003 (FR-008); reativação: spec 026 |
| 11 | Altera para Inativo, sem remover, preservando histórico (AULA_ALUNOS) e pagamentos | alterado | spec 003 (FR-008); a mensalidade do aluno excluído fica pausada: spec 086; AulaAluno.cs existe no código |

### Estória 3: Gerenciar Matéria

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Acessa "Matérias" e clica em "Nova matéria" | mantido | frontend/app/(app)/materias/novo/page.tsx |
| 2 | Nome (obrigatório), Nível (texto livre) e Descrição (opcional) | mantido | spec 004 (FR-001, FR-002) |
| 3 | Valida que o nome não se repete | mantido | spec 004 (FR-001) |
| 4 | Confirma o cadastro | mantido | spec 004 |
| 5 | Lista com busca por nome ou nível | alterado | spec 004 (FR-003); filtro de status acrescentado: spec 090 |
| 6 | Edita Nome, Nível ou Descrição | mantido | spec 004 (FR-004) |
| sem passo | O título promete "excluir", mas a estória não tem fluxo de exclusão | alterado | Lacuna da ERS: exclusão lógica em spec 004 (FR-005); reativação em specs 026 e 090 |

### Estória 4: Gerenciar Aula

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Acessa "Aulas" e clica em "Nova aula" | mantido | frontend/app/(app)/aulas/nova/page.tsx |
| 2 | Matéria obrigatória; Turma opcional (sem turma = aula individual) | alterado | spec 005 (FR-001): sem turma é preciso informar o aluno da aula individual |
| 3 | Descrição, Data de Início, Hora de Início e Hora de Fim | mantido | spec 005 |
| 4 | Hora de Fim posterior à Hora de Início | mantido | spec 005 (FR-003) |
| 5 | Conflito de horário com outras aulas da professora | mantido | spec 005 (FR-004); spec 010 |
| 6 | Salva com Status = "Agendada" e associa a professora | alterado | spec 005 (FR-005); toda aula nasce Agendada, inclusive com data passada: spec 064 |
| 7 | Lista/agenda com busca e filtro por Status, Turma ou Aluno | alterado | Filtros por status, turma, matéria, data e horário: specs 074 e 079; o filtro por aluno existe só na API |
| 8 | Edita Descrição, Matéria, Data, horários ou Turma | alterado | spec 005 (FR-006): aula Realizada só aceita alterar a descrição (spec 055, US2) |
| sem passo | O título promete "excluir", mas a estória não tem fluxo de exclusão | alterado | Lacuna da ERS: exclusão lógica em spec 005 (FR-008) |

### Estória 5: Gerenciar Lembretes dos Alunos

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Acessa "Lembretes" e clica em "Novo lembrete" | mantido | frontend/app/(app)/lembretes/novo/page.tsx |
| 2 | Seleciona a Turma (obrigatório) | mantido | LembreteRequestValidator.cs |
| 3a | Canal: WhatsApp, E-mail ou SMS | removido | spec 001: só E-mail é aceito; WhatsApp e SMS foram descontinuados |
| 3b | Antecedência (em horas) e Destinatários (Alunos e/ou Responsáveis) | mantido | LembreteRequestValidator.cs: antecedência > 0; destinatários Alunos, Responsaveis ou AlunosEResponsaveis |
| 4 | Calcula a Hora Programada pela próxima aula menos a antecedência; Status = Pendente | mantido | LembreteService.cs; Lembrete.cs (HoraProgramada guarda data e hora) |
| 5 | Recalcula a Hora Programada a cada nova aula da turma | mantido | LembreteService.RecalcularAsync; spec 008 (FR-007) |
| 6 | Lista com busca/filtro por Turma ou Status | alterado | Aba dividida em lembretes de aula e de pagamento: spec 066; filtros por turma e status em lembretes/page.tsx |
| 7 | Edita Canal, Antecedência ou Destinatários | mantido | LembretesController.cs (PUT); o canal só pode ser E-mail |
| 8 | Seleciona "Excluir", removendo a configuração de envio | alterado | Exclusão lógica: Ativo = false e Status "Cancelado" (LembreteService.cs) |

### Estória 6: Gerenciar Turma

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Campos: Nome da turma, Professor (automático) | alterado | Acrescentados Tipo (Mensalidade ou Pacote), datas do pacote e Matéria: specs 063 e 075 |
| 2 | Relação N:N com Alunos via ALUNOS_TURMA | mantido | spec 006 (FR-002): o vínculo é uma ação dedicada, com as regras de matrícula da spec 086 |
| 3 | Status da turma (Ativa ou inativa) | mantido | spec 006; Turma.cs (Ativo) |
| 4 | Entidades do contexto: Turma, ALUNOS_TURMA, Alunos, Aula | mantido | Informativo; Turma.cs, AlunoTurma.cs |
| 5 | Lista com busca por nome e filtro por status | alterado | spec 006 (FR-004); filtros de status e matéria: specs 073 e 076 |
| 6 | Edita o Nome ou os Alunos vinculados | alterado | spec 006 (FR-005, FR-002); matéria da turma: spec 075; saída de turma de pacote com acerto: spec 078 |
| 7 | Seleciona "Excluir": Status "Inativa", preservando o histórico | mantido | spec 006 (FR-006); reativação: spec 026 |

### Estória 7: Autenticar Usuário

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Tela de login com seleção de perfil (Professora ou Aluno) | alterado | Formulário único de e-mail ou RA, sem escolha de perfil: spec 007 (FR-001); LoginForm.tsx |
| 2 | Informa Email e Senha | alterado | spec 007 (FR-002): identificador com @ é e-mail; sem @ é o RA do aluno |
| 3 | Busca o cadastro (Professor ou Alunos) pelo Email | alterado | spec 007 (FR-002): Professor, depois Aluno, depois Admin; e-mail único entre os perfis: spec 080 |
| 4 | Compara a Senha com o hash armazenado | mantido | spec 007 (FR-007) |
| 5 | Inicia a sessão e redireciona ao Dashboard do perfil | alterado | spec 007 (FR-003, FR-005): token de acesso e de renovação; o Admin vai para a tela de cadastro da professora; o login de aluno é recusado: spec 087 |
| 6 | Inatividade: o sistema expira a sessão | removido | Decisão da spec 087: sem expiração por inatividade; "Manter conectada" restaura a sessão: spec 007 (FR-004) |

### Estória 8: Registrar Sessão de Aula

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Seleciona, na Agenda, uma aula "Agendada" já iniciada ou concluída | alterado | A chamada é feita só nos detalhes da aula e só depois do início; o servidor recusa antes (409): spec 064 |
| 2 | Exibe os alunos vinculados (via Turma ou AULA_ALUNOS) | alterado | spec 008; reposição: aluno de fora da turma colocado na aula: spec 056 |
| 3 | Marca presença ou falta de cada aluno | mantido | spec 008 (FR-002) |
| 4 | Confirma o registro da sessão | mantido | spec 008 |
| 5 | Atualiza a FREQUENCIA e altera a aula para "Realizada" | alterado | spec 008 (FR-003, FR-004); gera a conta a receber conforme o vínculo de cobrança: specs 008 (FR-005), 038, 056, 062; a frequência exibida é calculada pelas aulas: spec 096 |
| 6 | Cancela a aula ("Cancelada") sem alterar a frequência | mantido | spec 008 (FR-006) |

### Estória 9: Registrar Pagamento

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Acessa "Pagamentos" e clica em "Registrar pagamento" | alterado | Telas Pagamentos e Financeiro > Contas a receber: frontend/app/(app)/pagamentos/novo e financeiro/contas-a-receber/novo |
| 2 | Seleciona o Aluno | mantido | spec 009 |
| 3 | Seleciona uma ou mais Aulas realizadas (Pagamento_Aula) | alterado | spec 009 (FR-001): as aulas são opcionais; aula já cobrada em outra conta é recusada: spec 088 |
| 4 | Data de Vencimento, Valor final e Forma de Pagamento | alterado | spec 009 (FR-004): também Descrição, Categoria, Competência e Observações |
| 5 | Status inicial (Pendente ou Pago) | mantido | spec 009 (FR-002) |
| 6 | Confirma; se "Pago", registra a Data de Pagamento | alterado | spec 009 (FR-002); regras da data de pagamento: spec 088 |
| 7 | Lista com busca por aluno e filtro por período ou status | alterado | spec 009 (FR-007): também forma, matéria e semestre em pagamentos/page.tsx |
| 8 | Atualiza o Status; ao marcar Pago, preenche a Data de Pagamento | alterado | spec 009 (FR-005, FR-006): status Pendente, Pago, Atrasado (calculado) e Cancelado; conta paga ou cancelada trava valor, vencimento, forma e competência: spec 088 |

### Estória 10: Agendamento

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1a | Calendário mensal com todas as aulas | mantido | spec 010 (FR-001); frontend/app/(app)/agenda/page.tsx |
| 1b | Opção de visão diária/semanal | não implementado | A Agenda só tem a visão mensal (agenda/page.tsx); a semana aparece na Home: spec 061 |
| 2 | Filtros por Status, Turma ou Aluno na Agenda | não implementado | A Agenda não tem filtros (agenda/page.tsx); os filtros estão na tela Aulas: spec 074 |
| 3 | Clica em data vazia para agendar, ou em aula para ver detalhes | mantido | spec 010 (FR-003, FR-004) |
| 4 | Verifica conflito de horário no formulário e no agendamento rápido | mantido | spec 005 (FR-004); spec 010 |
| 5 | Havendo sobreposição, impede e avisa | mantido | spec 010 |

### Estória 11: Exibição de Dashboard de Alunos

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Professora se autentica e vai ao Dashboard (Home) | mantido | frontend/app/(app)/dashboard/page.tsx |
| 2 | Consolida 7 indicadores em tempo real | alterado | spec 011 (FR-001): a API calcula todos; o período é único e aceita filtro de aluno: spec 071; "alunos atendidos" conta só presentes: spec 096 |
| 3 | Exibe todos os indicadores na mesma tela | alterado | spec 011 (FR-002, FR-003): a Home mostra próxima aula, alunos atendidos, recebidos no período, agenda da semana e pacotes (specs 058, 071); os demais indicadores só existem na API |

### Estória 12: Relatório de Agenda

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Acessa "Relatórios" e seleciona "Relatório de Agenda" | não implementado | Sem tela; só a API GET /api/relatorios/agenda: spec 012 (FR-002); adiada em 2026-12-03 (card em Projetos Futuros) |
| 2 | Filtros: Período, Status, Turma e/ou Aluno | alterado | Só na API: spec 012 (FR-001) |
| 3 | Consulta as Aulas que atendem aos filtros | mantido | RelatorioService.ObterAgendaAsync |
| 4 | Exibe lista/tabela com Data, Horas, Matéria, Turma/Aluno e Status | não implementado | Sem tela: spec 012 |
| 5 | Exporta em Excel ou PDF | não implementado | Nenhuma exportação existe no sistema (nenhum código de CSV, PDF ou Excel); spec 012 (nota) |

### Estória 13: Relatório de Histórico do Aluno

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Acessa "Relatórios" e seleciona "Relatório de Histórico do Aluno" | não implementado | Sem tela de relatório; só a API: spec 013; a ficha do aluno mostra aulas, pagamentos e frequência |
| 2 | Seletor de qualquer aluno (por nome ou RA) | não implementado | Sem tela: spec 013 |
| 3 | Filtros de Período, Status e/ou Turma | alterado | Só na API: spec 013 (FR-001) |
| 4 | Consulta as aulas do aluno (via AULA_ALUNOS) | mantido | RelatorioService.ObterHistoricoAlunoAsync; AulaAluno.cs |
| 5 | Exibe o histórico e o percentual de frequência | alterado | Percentual = presenças reais ÷ aulas realizadas no mesmo filtro, nunca acima de 100%: specs 033 e 096 |
| 6 | Exporta em CSV ou PDF | não implementado | Nenhuma exportação existe no sistema |

### Estória 14: Relatório de Pagamentos

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Seleciona "Relatório de Pagamentos" (tela distinta de Registrar Pagamento) | alterado | A tela Relatórios > Pagamentos é um dashboard; a listagem é a planilha de Pagamentos e Contas a receber: spec 014 |
| 2 | Filtros: Aluno, Período (vencimento) e/ou Status | alterado | spec 014 (FR-001, FR-002): também matéria, turma, forma e semestre |
| 3 | Consulta os Pagamentos e as Aulas vinculadas | alterado | spec 014: os filtros extras são aplicados no cliente |
| 4 | Exibe cada pagamento e o total pendente consolidado | alterado | spec 014 (FR-003, FR-004); spec 032: cartões Recebido, Pendente, Atrasado e Total, distribuição por status e últimos lançamentos |
| 5 | Exporta em PDF ou CSV | não implementado | Nenhuma exportação existe no sistema |

### Estória 15: Relatório Financeiro

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Seleciona "Relatório Financeiro" | mantido | frontend/app/(app)/relatorios/financeiro/page.tsx |
| 2 | Filtros: Período, Forma de Pagamento e/ou Aluno | alterado | spec 015 (FR-001): também turma e matéria |
| 3 | Consulta os Pagamentos com Status "Pago" | alterado | spec 015 (FR-001): o período vale para a data de pagamento |
| 4 | Total recebido e detalhamento por Forma e por Aluno | alterado | spec 015 (FR-001, FR-002): também total pago, saldos realizado e previsto, pendências e por turma; specs 029, 035 e 096 |
| 5 | Exporta em PDF ou CSV | não implementado | Nenhuma exportação existe no sistema |

### Estória 16: Relatório do Período da Agenda

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Seleciona "Relatório do Período da Agenda" | não implementado | Sem tela; só a API GET /api/relatorios/periodo-agenda: spec 016 |
| 2 | Filtros: Período, Turma e/ou Matéria | alterado | Só na API: spec 016 (FR-001); sem período, vale o mês corrente |
| 3 | Consulta as Aulas do período e filtros | mantido | RelatorioService.ObterPeriodoAgendaAsync |
| 4 | Aulas por dia/semana, comparativo por status e taxa de ocupação | alterado | spec 016 (FR-001 a FR-003): por dia, não por semana |
| 5 | Exporta em PDF ou CSV | não implementado | Nenhuma exportação existe no sistema |

### Estória 17: Relatório de Alunos

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Seleciona "Relatório de Alunos" | alterado | A tela Relatórios > Alunos é um dashboard: spec 017 (FR-001) |
| 2 | Filtros: Nome, Turma e/ou Status de Atividade | alterado | A tela filtra por período, semestre, matéria e aluno; a API filtra por nome, turma e status, sem tela: spec 017 (FR-003) |
| 3 | Consulta os Alunos que atendem aos filtros | alterado | spec 017 |
| 4 | Exibe os dados de cada aluno (contato, turmas, valor, frequência, status) | alterado | A tela mostra indicadores; os campos de contato só na API (spec 017 FR-003); ticket médio: spec 097 |
| 5 | Exporta em PDF ou CSV | não implementado | Nenhuma exportação existe no sistema |

### Estória 18: Relatório de Matérias

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Seleciona "Relatório de Matérias" | não implementado | Sem tela; só a API GET /api/relatorios/materias: spec 018 |
| 2 | Filtros: Nível e/ou Período | não implementado | Só na API |
| 3 | Consulta as Matérias e as Aulas do período | não implementado | Só na API; conta aulas realizadas: spec 096 |
| 4 | Exibe nome, descrição, nível, aulas no período e alunos atendidos | não implementado | Só na API; alunos atendidos = presentes: spec 096. A tela de detalhe da matéria existe (materias/[id]) |
| 5 | Exporta em PDF ou CSV | não implementado | Nenhuma exportação existe no sistema |

### Estória 19: Gerar Lembrete aos Clientes

| Passo | O que a ERS v1.4 diz | Classificação | Spec / código |
|---|---|---|---|
| 1 | Verifica periodicamente os Lembretes "Pendente" | mantido | LembreteDispatcherService.cs; spec 001 (FR-005) |
| 2 | Compara a Hora Programada com o horário atual | mantido | LembreteDispatcherService.cs |
| 3 | Dispara o envio aos destinatários pelo Canal definido | alterado | Só E-mail: spec 001; link opcional da reunião no e-mail: spec 067; envio por Gmail SMTP: spec 049 |
| 4 | Envio bem-sucedido: Status "Enviado" | alterado | Também Falha e Cancelado: LembreteService.cs; Lembrete.cs (DestinatariosTentados) |

## 3. Seções gerais

| Seção | Classificação | Observação |
|---|---|---|
| 1.1 Objetivo | mantido | Continua válido; o texto de revisão contínua passa a registrar a versão 2.0 |
| 1.2 Escopo | alterado | Atualizar: lembretes só por e-mail (001); acesso do aluno ainda não disponível (087); relatórios com tela hoje: Financeiro, Pagamentos, Alunos e Turmas (dashboards), os demais só na API; módulos novos (vínculo de cobrança, contas a pagar, notificações) |
| 1.3 Definições, Siglas e Abreviações | mantido | Acrescentar termos novos (vínculo de cobrança, pacote, mensalidade, 2FA, RA etc.) |
| 1.4 Referências | mantido | Mantido; a segunda linha da tabela está em branco no original |
| 1.5.1 Dados da Instituição | mantido | Copiar sem alteração |
| 1.5.2 Dados da Empresa | mantido | Copiar sem alteração (dados da titular) |
| 1.6 Visão Geral | alterado | Atualizar a descrição dos capítulos e incluir as estórias novas |
| 2.1 Lista de Funções/Estórias de Usuários | alterado | A tabela tem as colunas Situação e Parecer do Orientador em branco para as 19 estórias; incluir as estórias novas |
| 2.2 Modelo Conceitual de Classes | alterado | PessoaInfo nunca existiu (019); faltam AulaAluno, VinculoCobranca, ContaPagar etc.; ver Fase 4 |
| 3.1 Diagrama de Classes Final | alterado | Diverge do código: ver Fase 4 |
| 3.2 Diagrama Entidade-Relacionamento Final | alterado | Diverge do banco: ver Fase 4 |
| 4. Procedimentos de Instalação | alterado | .NET 10 e Next.js 16/React 19 (a ERS cita .NET 8 e React.js); banco criado pelos scripts database/01 a 29, sem migrations; credenciais por User Secrets e variáveis de ambiente; primeiro acesso do Admin cadastra a professora; placeholders não preenchidos no original |
| 5. Referências | mantido | Mantido; acrescentar fontes novas se houver |

## 4. Funcionalidades das specs que não pertencem a nenhuma estória

Candidatas às estórias novas (Fase 3), a partir da estória 20.

| Funcionalidade | Specs | Código |
|---|---|---|
| Admin e papéis (Professor, Admin, Aluno) | 002 (FR-008), 044, 054, 087 | AdminSeeder.cs; ProfessorController.cs; PerfilUsuario.cs |
| Exclusão e reativação da professora, com código 2FA por e-mail | 044, 054, 046 | ProfessorController.cs (admin/excluir, admin/reativar); ExclusaoProfessorToken.cs |
| Recuperação de senha por e-mail | 002 (US4), 043, 087 | AuthController.cs (esqueci-senha, redefinir-senha); SenhaResetToken.cs |
| Sessão: token de renovação, "Manter conectada", limite de tentativas de login | 007, 084, 087 | AuthController.cs; RefreshToken.cs; LimitadorDeLogin |
| E-mail de login único entre os perfis | 080 | EmailLoginUnico.cs |
| Vínculo de cobrança (Avulsa, Mensalidade, Pacote, Semestral, Anual) e cobrança automática por presença | 037, 038, 052, 056, 062, 063, 068, 072 | VinculoCobranca.cs; RegraCobrancaPresenca.cs |
| Job de cobrança de mensalidade e lembrete de vencimento | 039, 060 | MensalidadeDispatcherService; MensalidadeLembreteDispatcherService |
| Pacote de aulas: saldo, alerta de esgotamento, progresso, turma de pacote, saída com acerto | 041, 047, 058, 063, 078 | ProgressoPacote.cs; TurmasController.cs (saida) |
| Contas a pagar (despesas) e categorias | 082, 089 e código | ContaPagar.cs; ContasPagarController.cs; CategoriasDespesaController.cs |
| Contas a receber e categorias de receita | 009, 088 e código | PagamentosController.cs; CategoriasReceitaController.cs |
| Anexo de nota fiscal ou cupom (um arquivo por registro) | 023 | AnexoValidator.cs; endpoints /anexo |
| Visão geral financeira, indicadores, lançamentos clicáveis, entradas e saídas | 015, 022, 045, 048, 053, 096 | FinanceiroController.cs; RelatoriosController.cs (indicadores-financeiros) |
| Centro de notificações (aula sem frequência, pagamentos) e lembretes de pagamento | 059, 060, 064, 066 | NotificacoesController.cs; RegraLembretePagamento.cs |
| Chamada só nos detalhes da aula e aviso de aula sem frequência | 064 | RegraChamada.cs |
| Link da aula (temporário, só em memória) enviado no lembrete | 067 | LinkAulaTemporario.cs |
| Recorrência de aulas (série semanal, até 60, tudo ou nada) | 077, 093 | AulasController.cs (serie) |
| Reposição de aula (aluno de fora da turma) | 056 | AulaAluno.Reposicao; AulasController.cs (participantes) |
| Endereço do aluno e do responsável, com CEP | 028, 091 | Aluno.cs (campos de endereço) |
| Reativação de registros excluídos (aluno, turma, matéria) | 026 | Controllers (PATCH reativar) |
| Turma com tipo, matéria e período (pacote) | 063, 075, 076 | Turma.cs; TipoTurma.cs |
| Filtros e rótulos das listas (status, matéria, data, horário, período inválido, data inexistente) | 072 a 076, 079, 083, 090, 092, 095, 097 | telas de listas |
| Calendário próprio e campos de data | 069, 070, 092 | frontend/components/shared/Calendario.tsx; DateInput.tsx |
| Configurações: tema claro/escuro, cores e contraste | 051, 057 | frontend/app/(app)/configuracoes/page.tsx |
| Detalhes da aula em pop-up na Home | 061 | AulaDetalhesPopup.tsx |
| Backup automático do banco | 050 | database/backup/backup-database.ps1; registrar-tarefa-agendada.ps1 |
| E-mail por Gmail SMTP | 049 | configuração de envio |

## 5. Inconsistências internas da ERS v1.4

19 itens, com a página do PDF.

| # | Inconsistência | Páginas |
|---|---|---|
| 1 | AULA_ALUNOS é citada nas Estórias 2 (passo 11), 8 (passo 2) e 13 (passo 4), mas não existe em nenhum diagrama de classe ou ER, inclusive no 3.1 e no 3.2. | p. 11, 22, 34, 50 |
| 2 | Status aparece como boolean nas classes (Alunos, Aula, Pagamento) e como VARCHAR(45) ou CHAR nos diagramas ER; em Alunos, STATUS_ATIVIDADE é CHAR no ER e Status boolean na classe. | p. 11, 13, 25, 26, 50 |
| 3 | As Estórias 3 e 4 prometem "excluir" no COMO, mas só têm fluxos de Cadastro, Listagem e Alteração. (A Estória 5, que o pedido citava, tem fluxo de exclusão no passo 8; já as Estórias 2 e 6 também têm.) | p. 12, 13, 15, 17 |
| 4 | A Estória 1 fala em editar Telefone da professora, mas a tabela Professor do ER não tem coluna de telefone (a classe PessoaInfo tem). | p. 8, 9, 50 |
| 5 | A Estória 2 cita "Matéria principal" (passo 4) e busca por matéria (passo 8), mas Alunos não tem esse campo na classe nem no ER. | p. 10, 11 |
| 6 | Na Estória 2, o passo 8 (listagem) está sob o fluxo "Aluno menor de idade", e o passo 9, sob "Listagem/Busca", descreve edição; não existe fluxo de Alteração. | p. 10 |
| 7 | Na Estória 7, o "Fluxo Alternativo - Falha na Autenticação" tem só o passo da inatividade; nenhum passo trata credencial inválida. Os diagramas de contexto mostram Alunos (classe) e Aula (ER), sem relação com autenticação. | p. 21 |
| 8 | Os diagramas de Pagamento têm um único campo Data (classe), mas a Estória 9 usa Data de Vencimento e Data de Pagamento; no ER, DATA_PAGAMENTO é DATE na Estória 9 e VARCHAR(45) nas Estórias 11, 14, 15 e no 3.2. | p. 25, 26, 31, 39, 42, 50 |
| 9 | A relação Aula–Turma muda de lugar: Aula tem Turma_ID nas Estórias 3, 4, 7, 8 e 12; Turma tem Aula_ID nas Estórias 10, 11 e no 3.2; Aula não tem nenhum dos dois nas Estórias 9 e 14. A Estória 4 diz que a turma da aula é opcional. | p. 14, 23, 29, 31, 50 |
| 10 | Em Lembrete, HoraProgramada e AntecedenciaHora são Time na classe; no ER, HORA_PROGRAMADA é TIME e ANTECEDENCIA_HORA é INT (a Estória 5 fala em horas). A classe diz "Destinatario"; o ER diz DESTINATARIOS. | p. 17, 18 |
| 11 | Os títulos da lista 2.1 diferem dos da seção 2.3: Estória 3 (Matérias/Matéria), 5 (alunos/Alunos), 11 (Dashboard/Dashboard de Alunos), 13 (histórico de Aluno/Histórico do Aluno), 14 (Pendências financeiras/Pagamentos), 15 (Faturamento/Financeiro), 19 (clientes/Clientes). | p. 6, 7, 12, 16, 30, 34, 37, 40, 48 |
| 12 | Estória 6: os passos 1 a 4 são descrições de campos e entidades, não ações (o passo 4 é uma lista de entidades). | p. 19 |
| 13 | Os formatos de exportação variam: Excel ou PDF (Estória 12), CSV ou PDF (13), PDF ou CSV (14 a 18). | p. 32 a 46 |
| 14 | A Estória 14 filtra por status Pendente/Atrasado, mas a Estória 9 define Pendente e Pago (e o relatório precisa de Atrasado, que é calculado). | p. 24, 37 |
| 15 | Vários protótipos não correspondem à estória em que aparecem: a Estória 11 (dashboard) mostra a lista de Alunos; as Estórias 12 e 16 (relatórios) mostram a Agenda; a 13 mostra a ficha do aluno; a 17 mostra a tela Alunos; a 18 mostra o detalhe da matéria. A Estória 1 não tem protótipo de alteração de senha. | p. 32, 34, 37, 44, 46, 47 |
| 16 | A capa do documento diz "MANUAL DO SISTEMA", mas o conteúdo é uma ERS (seção 1.1). | p. 1, 3 |
| 17 | A tabela 1.4 tem a linha 2 em branco; a lista 5 tem um "]." solto depois do link da Oracle; a seção 4 deixa "[caminho do script no repositório]" e "[URL do repositório]" sem preencher, e o endereço da API em 4.3 termina em "https://localhost:". | p. 4, 51, 53 |
| 18 | A seção 2.1 pede Situação e Parecer do Orientador, mas as duas colunas estão em branco para as 19 estórias. | p. 6, 7 |
| 19 | O 3.2 desenha a tabela Turma com Aula_ID e a tabela Aula sem Turma_ID, contrariando as Estórias 3, 4 e 8. | p. 50 |

## 6. Decisões que dependem do usuário

| # | Assunto | Pergunta |
|---|---|---|
| 1 | Estrutura dos arquivos | A ERS tem capítulos além das estórias (1, 2.1, 2.2, 3, 4, 5). Proponho, além do que você pediu: `90-projeto-de-software.md`, `95-procedimentos-de-instalacao.md` e `99-referencias.md`; o capítulo 1, a lista 2.1 e o 2.2 ficam em `00-capa-e-introducao.md`. Pode ser assim? |
| 2 | Estórias só com API (12, 13, 16 e 18) | Os relatórios existem no servidor, mas não têm tela (adiadas em 2026-12-03). Manter as estórias com a situação "parcial: só API" ou tirar da v2.0? |
| 3 | Exportação (PDF, CSV, Excel) das Estórias 12 a 18 | Nada disso existe no código. Manter como requisito pendente ("adiado") ou remover? |
| 4 | Login do aluno (Estórias 2 e 7) | A ERS diz que o aluno se autentica; hoje o login dele é recusado (spec 087). Manter como requisito adiado, ou remover o perfil Aluno da v2.0? |
| 5 | Matéria principal do aluno (Estória 2) | O campo não existe. Remover da estória, ou registrar como requisito pendente? |
| 6 | Busca de alunos por matéria (Estória 2) | A spec 003 diz que existe; o código não tem. Qual vale? |
| 7 | Agenda: visão diária/semanal e filtros (Estória 10) | Não existem na Agenda. Remover, ou manter como pendente? |
| 8 | Expiração por inatividade (Estória 7, passo 6) | A decisão da spec 087 é não expirar. Posso registrar a remoção na v2.0? |
| 9 | Títulos das estórias | Usar os títulos da seção 2.3 (que são os do corpo) e corrigir a lista 2.1? E o título 2.3 "Exibição de Dashboard de Alunos", mantido, ou "Exibição de Dashboard"? |
| 10 | Situação e Parecer do Orientador (2.1) | Preencho "Situação" (implementada, parcial, pendente) e deixo o Parecer em branco, por ser do orientador? |
| 11 | Capa | Manter "MANUAL DO SISTEMA", ou trocar para "ESPECIFICAÇÃO DE REQUISITOS DE SOFTWARE (ERS)", versão 2.0, 12/2026? |
| 12 | Assinaturas | A última página do PDF é a folha de assinaturas eletrônicas da v1.4 (com e-mails e IPs). Não será copiada para a v2.0. Correto? |
| 13 | Estórias novas | Proponho agrupar as funcionalidades sem estória em cerca de 12 estórias (a partir da 20): Admin e exclusão da professora com 2FA; recuperação de senha e sessão; vínculo de cobrança; cobrança automática e mensalidade; pacote de aulas; contas a pagar; contas a receber e anexos; visão geral e indicadores financeiros; notificações; recorrência e reposição de aula; endereço e reativação; configurações do sistema. Concorda ou prefere outro agrupamento? |

## 7. Ordem proposta para a Fase 2 (lotes de 3)

| Lote | Estórias | Motivo |
|---|---|---|
| Lote 1 | 1 (Professor), 7 (Autenticar), 2 (Alunos) | Identidade e acesso: onde a ERS mais mudou (Admin, e-mail único, aluno sem login). |
| Lote 2 | 3 (Matéria), 6 (Turma), 4 (Aula) | Cadastros que sustentam a agenda. |
| Lote 3 | 8 (Sessão de Aula), 10 (Agendamento), 5 (Lembretes) | Rotina da aula e avisos. |
| Lote 4 | 9 (Pagamento), 15 (Relatório Financeiro), 14 (Relatório de Pagamentos) | Financeiro. |
| Lote 5 | 11 (Dashboard), 17 (Relatório de Alunos), 13 (Histórico do Aluno) | Indicadores e frequência. |
| Lote 6 | 12 (Relatório de Agenda), 16 (Período da Agenda), 18 (Relatório de Matérias) | Relatórios só com API. |
| Resto | 19 (Gerar Lembrete) e os capítulos 1, 2.1, 2.2, 4 e 5 | Fecha as 19 estórias e as seções gerais. |

## 8. Observações sobre o PDF de origem

- O PDF tem 54 páginas e foi gerado por "Microsoft Print To PDF" e assinado eletronicamente (página 54). **Nenhuma página tem texto extraível**: o único texto selecionável é o carimbo "URL do documento / Assinatura digital" do rodapé. O conteúdo das páginas 2 a 7 (e de todas as outras) é imagem.
- Por isso o texto foi lido por OCR (motor do Windows, pt-BR) e **conferido visualmente página a página** contra a imagem; as correções do OCR foram aplicadas (por exemplo "N:N" na Estória 6 e "sessões previstas" na Estória 4). O PDF não foi aberto para escrita, movido nem alterado.
- Não existe versão editável (.docx, .dotx, .odt) da ERS no repositório, nem `docs/ers/modelo.docx`.
- Os diagramas de classe e ER são imagens e foram transcritos como texto (classes, atributos e tabelas legíveis); os recortes parciais dos diagramas de contexto estão assinalados. Os protótipos não foram copiados: cada um tem uma descrição em texto.
- A Estória 11 mantém o COMO sem ponto final, como no original.

## 9. Cobertura da seção 4 pelas estórias novas (Fase 3)

| Funcionalidade (seção 4) | Onde ficou |
|---|---|
| Admin e papéis; exclusão e reativação da professora com 2FA | Estória 20 |
| Recuperação de senha; sessão, "Manter conectada" | Estória 21 (limite de tentativas de login: Estória 7) |
| E-mail de login único | Estórias 1, 2 e 7 |
| Vínculo de cobrança; selo de cobrança | Estória 22 |
| Cobrança por presença; job de mensalidade; lembrete de vencimento da mensalidade | Estória 23 |
| Pacote de aulas, turma de pacote, saída com acerto | Estória 24 (turma com tipo e matéria: Estória 6) |
| Contas a pagar e categorias | Estória 25 |
| Contas a receber | Estória 9; anexo e confirmação de status: Estória 26 |
| Visão geral financeira, indicadores, lançamentos clicáveis | Estória 27 (dashboard: Estória 15) |
| Centro de notificações; lembretes de pagamento; aviso de aula sem frequência | Estória 28 (chamada: Estória 8) |
| Link da aula | Estória 4 |
| Recorrência de aulas; reposição | Estória 29 |
| Endereço do aluno; reativação de registros | Estória 30 |
| Filtros e rótulos das listas | Estórias 2, 3, 4, 6, 9 |
| Calendário próprio e campos de data; configurações (tema, cores) | Estória 31 |
| Detalhes da aula em pop-up na Home | Estória 11 |
| Backup automático do banco; e-mail por Gmail SMTP | Capítulo 4 (instalação) e 1.2 (escopo); sem estória própria por serem requisitos não funcionais |
