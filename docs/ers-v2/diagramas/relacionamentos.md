# Relacionamentos para Astah e MySQL Workbench

Documento de apoio para desenhar os diagramas que entram nos espaços marcados da ERS. Fica fora da ERS. Fontes: classes em `src/SPI.Domain/Entities` e esquema do banco `spi_db` (consulta somente à estrutura, em `information_schema`).

**Legenda dos tipos (classe):** `int`, `long`, `byte`, `String`, `float` (decimal no código), `boolean`, `DateTime`, `Date` (DateOnly), `Time` (TimeOnly), `byte[]`. `[0..1]` marca atributo opcional (aceita nulo). Enumerações são citadas pelo nome.

**Convenção de associação:** cada chave estrangeira do banco vira uma associação entre classes. Em todas as chaves o banco usa `ON DELETE NO ACTION` (a exclusão no sistema é lógica, pelo campo `Ativo`), então **nenhuma composição pode ser provada** pelo código ou pelo banco; todas as ligações abaixo são *associação*. Não há herança: nenhuma entidade deriva de outra.

`[A CONFIRMAR: se a equipe quer desenhar como composição as ligações em que o filho não existe sem o pai, por exemplo AulaAluno em Aula, AlunoTurma em Turma, PagamentoAula em Pagamento e os tokens em Professor; o código as trata como associação]`

## A. Classes e atributos (padrão Astah)

### Admin  (tabela `admin`)

```
Admin
- Id : int
- Nome : String
- Email : String
- Senha : String
- Ativo : boolean
```

### Aluno  (tabela `alunos`)

```
Aluno
- Id : int
- Ra : String
- Nome : String
- Cpf : String [0..1]
- TelefoneAluno : String [0..1]
- TelefoneResponsavel : String [0..1]
- Email : String [0..1]
- Senha : String [0..1]
- EmailResponsavel : String [0..1]
- ValorAula : float
- Frequencia : int
- Ativo : boolean
- Cep : String [0..1]
- Rua : String [0..1]
- Numero : String [0..1]
- Complemento : String [0..1]
- Bairro : String [0..1]
- Cidade : String [0..1]
- Estado : String [0..1]
- ResponsavelMesmoEndereco : boolean
- ResponsavelCep : String [0..1]
- ResponsavelRua : String [0..1]
- ResponsavelNumero : String [0..1]
- ResponsavelComplemento : String [0..1]
- ResponsavelBairro : String [0..1]
- ResponsavelCidade : String [0..1]
- ResponsavelEstado : String [0..1]
```

### AlunoTurma  (tabela `alunos_turma`)

```
AlunoTurma
- AlunoId : int
- TurmaId : int
```

### Aula  (tabela `aula`)

```
Aula
- Id : int
- Descricao : String [0..1]
- MateriaId : int
- ProfessorId : int
- TurmaId : int [0..1]
- DataInicio : Date
- HoraInicio : Time
- HoraFim : Time
- Status : String
- Ativo : boolean
- FrequenciaRegistradaEm : DateTime [0..1]
```

### AulaAluno  (tabela `aula_aluno`)

```
AulaAluno
- AulaId : int
- AlunoId : int
- Presente : boolean [0..1]
- MotivoNaoRegistro : String [0..1]
- VinculoCobrancaId : int [0..1]
- Reposicao : boolean
```

### CategoriaDespesa  (tabela `categoria_despesa`)

```
CategoriaDespesa
- Id : int
- Nome : String
- Ativo : boolean
```

### CategoriaReceita  (tabela `categoria_receita`)

```
CategoriaReceita
- Id : int
- Nome : String
- Ativo : boolean
```

### ContaPagar  (tabela `conta_pagar`)

```
ContaPagar
- Id : int
- Descricao : String
- CategoriaDespesaId : int
- Favorecido : String [0..1]
- Valor : float
- Competencia : Date [0..1]
- DataVencimento : Date
- DataPagamento : Date [0..1]
- FormaPagamentoId : int [0..1]
- Status : String
- Observacoes : String [0..1]
- ArquivoConteudo : byte[] [0..1]
- ArquivoNomeOriginal : String [0..1]
- ArquivoTipoMime : String [0..1]
- ArquivoTamanhoBytes : int [0..1]
- ArquivoDataUpload : DateTime [0..1]
```

### EnvioLembretePagamento  (tabela `envio_lembrete_pagamento`)

```
EnvioLembretePagamento
- Id : int
- AlunoId : int
- DataEnvio : Date
- TentadoEm : DateTime
- Destinatarios : String
- Resultado : String
- Tentativas : int
- Detalhe : String [0..1]
```

### ExclusaoProfessorToken  (tabela `exclusao_professor_token`)

```
ExclusaoProfessorToken
- Id : long
- AdminId : int
- ProfessorId : int
- TokenHash : String
- CriadoEm : DateTime
- ExpiraEm : DateTime
- Usado : boolean
```

### FormaPagamento  (tabela `forma_pagamento`)

```
FormaPagamento
- Id : int
- Forma : String
- Descricao : String [0..1]
- Ativo : boolean
```

### Lembrete  (tabela `lembrete`)

```
Lembrete
- Id : int
- TurmaId : int
- Status : String
- HoraProgramada : DateTime
- Destinatarios : String
- Canal : String
- AntecedenciaHora : int
- Ativo : boolean
- DestinatariosTentados : String [0..1]
- EnviosComSucesso : int
```

### Materia  (tabela `materias`)

```
Materia
- Id : int
- Nome : String
- Descricao : String [0..1]
- Nivel : String [0..1]
- Ativo : boolean
```

### Notificacao  (tabela `notificacao`)

```
Notificacao
- Id : int
- ProfessorId : int
- Tipo : TipoNotificacao
- AulaId : int [0..1]
- AlunoId : int [0..1]
- CriadaEm : DateTime
- LidaEm : DateTime [0..1]
- ResolvidaEm : DateTime [0..1]
```

### Pagamento  (tabela `pagamento`)

```
Pagamento
- Id : int
- AlunoId : int
- Descricao : String [0..1]
- FormaPagamentoId : int [0..1]
- CategoriaReceitaId : int [0..1]
- DataVencimento : Date
- DataPagamento : Date [0..1]
- Competencia : Date [0..1]
- ValorFinal : float
- Status : String
- Observacoes : String [0..1]
- ArquivoConteudo : byte[] [0..1]
- ArquivoNomeOriginal : String [0..1]
- ArquivoTipoMime : String [0..1]
- ArquivoTamanhoBytes : int [0..1]
- ArquivoDataUpload : DateTime [0..1]
- VinculoCobrancaId : int [0..1]
- LembreteVencimentoEnviado : boolean
```

### PagamentoAula  (tabela `pagamento_aula`)

```
PagamentoAula
- PagamentoId : int
- AulaId : int
```

### Professor  (tabela `professor`)

```
Professor
- Id : int
- Nome : String
- Cpf : String
- Email : String
- Senha : String
- Telefone : String [0..1]
- Ativo : boolean
```

### RaControle  (tabela `ra_controle`)

```
RaControle
- Ano : int
- Semestre : byte
- UltimoSequencial : int
```

### RefreshToken  (tabela `refresh_token`)

```
RefreshToken
- Id : long
- UsuarioId : int
- Perfil : PerfilUsuario
- TokenHash : String
- CriadoEm : DateTime
- ExpiraEm : DateTime
- RevogadoEm : DateTime [0..1]
- SubstituidoPorTokenHash : String [0..1]
- IpCriacao : String [0..1]
- UserAgent : String [0..1]
```

### RegraLembretePagamento  (tabela `regra_lembrete_pagamento`)

```
RegraLembretePagamento
- Id : int
- Ativo : boolean
- DiaSemana : int
- Hora : Time
```

### SenhaResetToken  (tabela `senha_reset_token`)

```
SenhaResetToken
- Id : long
- ProfessorId : int
- TokenHash : String
- CriadoEm : DateTime
- ExpiraEm : DateTime
- Usado : boolean
```

### Turma  (tabela `turma`)

```
Turma
- Id : int
- ProfessorId : int
- Nome : String
- Ativo : boolean
- Tipo : TipoTurma
- DataInicio : Date [0..1]
- DataFim : Date [0..1]
- MateriaId : int [0..1]
```

### VinculoCobranca  (tabela `vinculo_cobranca`)

```
VinculoCobranca
- Id : int
- AlunoId : int
- TurmaId : int [0..1]
- Modalidade : ModalidadeCobranca
- Valor : float
- AulasIncluidas : int [0..1]
- SaldoAulas : int [0..1]
- TotalAulasPacote : int [0..1]
- DataInicio : Date [0..1]
- DataFim : Date [0..1]
- Ativo : boolean
- SaidaRegistradaEm : DateTime [0..1]
```

### Enumerações

- **ModalidadeCobranca**: Avulsa, Mensalidade, Pacote, Semestral, Anual
- **PerfilUsuario**: Professor, Aluno, Admin
- **TipoNotificacao**: AulaPendente, AulaFutura, PagamentoPendente, RenovacaoPlano
- **TipoTurma**: Mensalidade, Pacote

## B. Relacionamentos entre classes

Lê-se: a classe de origem guarda a chave estrangeira e aponta para a classe de destino. A multiplicidade da origem é sempre `0..*` (uma linha de destino pode ter vários da origem). Papel = nome da propriedade de navegação no código (`—` quando não existe).

| # | Origem | Destino | Tipo | Mult. origem | Mult. destino | Papel na origem (vê o destino) | Papel no destino (vê a origem) | Chave |
|---|---|---|---|---|---|---|---|---|
| 1 | AlunoTurma | Aluno | associação | 0..* | 1 | Aluno | AlunosTurma | alunos_turma.aluno_id |
| 2 | AlunoTurma | Turma | associação | 0..* | 1 | Turma | AlunosTurma | alunos_turma.turma_id |
| 3 | Aula | Materia | associação | 0..* | 1 | Materia | Aulas | aula.materia_id |
| 4 | Aula | Professor | associação | 0..* | 1 | Professor | Aulas | aula.professor_id |
| 5 | Aula | Turma | associação | 0..* | 0..1 | Turma | Aulas | aula.turma_id |
| 6 | AulaAluno | Aluno | associação | 0..* | 1 | Aluno | AulaAlunos | aula_aluno.aluno_id |
| 7 | AulaAluno | Aula | associação | 0..* | 1 | Aula | AulaAlunos | aula_aluno.aula_id |
| 8 | AulaAluno | VinculoCobranca | associação | 0..* | 0..1 | VinculoCobranca | — | aula_aluno.vinculo_cobranca_id |
| 9 | ContaPagar | CategoriaDespesa | associação | 0..* | 1 | CategoriaDespesa | ContasPagar | conta_pagar.categoria_despesa_id |
| 10 | ContaPagar | FormaPagamento | associação | 0..* | 0..1 | FormaPagamento | ContasPagar | conta_pagar.forma_pagamento_id |
| 11 | EnvioLembretePagamento | Aluno | associação | 0..* | 1 | Aluno | — | envio_lembrete_pagamento.aluno_id |
| 12 | ExclusaoProfessorToken | Admin | associação | 0..* | 1 | Admin | — | exclusao_professor_token.admin_id |
| 13 | ExclusaoProfessorToken | Professor | associação | 0..* | 1 | Professor | — | exclusao_professor_token.professor_id |
| 14 | Lembrete | Turma | associação | 0..* | 1 | Turma | Lembretes | lembrete.turma_id |
| 15 | Notificacao | Aluno | associação | 0..* | 0..1 | Aluno | — | notificacao.aluno_id |
| 16 | Notificacao | Aula | associação | 0..* | 0..1 | Aula | — | notificacao.aula_id |
| 17 | Notificacao | Professor | associação | 0..* | 1 | — | — | notificacao.professor_id |
| 18 | Pagamento | Aluno | associação | 0..* | 1 | Aluno | Pagamentos | pagamento.aluno_id |
| 19 | Pagamento | CategoriaReceita | associação | 0..* | 0..1 | CategoriaReceita | Pagamentos | pagamento.categoria_receita_id |
| 20 | Pagamento | FormaPagamento | associação | 0..* | 0..1 | FormaPagamento | Pagamentos | pagamento.forma_pagamento_id |
| 21 | Pagamento | VinculoCobranca | associação | 0..* | 0..1 | VinculoCobranca | — | pagamento.vinculo_cobranca_id |
| 22 | PagamentoAula | Aula | associação | 0..* | 1 | Aula | PagamentosAula | pagamento_aula.aula_id |
| 23 | PagamentoAula | Pagamento | associação | 0..* | 1 | Pagamento | PagamentosAula | pagamento_aula.pagamento_id |
| 24 | SenhaResetToken | Professor | associação | 0..* | 1 | Professor | — | senha_reset_token.professor_id |
| 25 | Turma | Materia | associação | 0..* | 0..1 | Materia | — | turma.materia_id |
| 26 | Turma | Professor | associação | 0..* | 1 | Professor | Turmas | turma.professor_id |
| 27 | VinculoCobranca | Aluno | associação | 0..* | 1 | Aluno | VinculosCobranca | vinculo_cobranca.aluno_id |
| 28 | VinculoCobranca | Turma | associação | 0..* | 0..1 | Turma | VinculosCobranca | vinculo_cobranca.turma_id |

**Associações muitos-para-muitos (classes de associação):**

| Classe de associação | Liga | Cardinalidade | Atributos próprios |
|---|---|---|---|
| AlunoTurma | Aluno e Turma | 0..* — 0..* | (nenhum além das duas chaves) |
| AulaAluno | Aula e Aluno | 0..* — 0..* | Presente, MotivoNaoRegistro, VinculoCobrancaId, Reposicao |
| PagamentoAula | Pagamento e Aula | 0..* — 0..* | (nenhum além das duas chaves) |

**Sem chave estrangeira no banco (não provado):**

- RefreshToken.UsuarioId refere Professor, Aluno ou Admin conforme PerfilUsuario; o banco não tem chave estrangeira nessa coluna. `[A CONFIRMAR: desenhar como três associações opcionais ou deixar sem ligação]`
- Notificacao.ProfessorId tem chave estrangeira no banco, mas a classe não tem propriedade de navegação para Professor (aparece como `—` no papel).
- RaControle (Ano, Semestre, UltimoSequencial) é só um contador usado para gerar o RA do Aluno; não tem chave estrangeira nem ligação.

## C. Tabelas (MySQL Workbench)

### admin  (classe Admin)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| nome | varchar(150) | não | — | — |
| email | varchar(150) | não | UK | uq_admin_email(email) |
| senha | varchar(255) | não | — | — |
| ativo | tinyint(1) | não | — | — |

### alunos  (classe Aluno)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| ra | varchar(20) | não | UK | uq_alunos_ra(ra) |
| nome | varchar(150) | não | — | — |
| cpf | varchar(14) | sim | UK | uq_alunos_cpf(cpf) |
| telefone_aluno | varchar(20) | sim | — | — |
| telefone_responsavel | varchar(20) | sim | — | — |
| email | varchar(150) | sim | UK | uq_alunos_email(email) |
| senha | varchar(255) | sim | — | — |
| email_responsavel | varchar(150) | sim | — | — |
| valor_aula | decimal(10,2) | não | — | — |
| frequencia | int | não | — | — |
| ativo | tinyint(1) | não | — | — |
| cep | varchar(8) | sim | — | — |
| rua | varchar(150) | sim | — | — |
| numero | varchar(10) | sim | — | — |
| complemento | varchar(100) | sim | — | — |
| bairro | varchar(100) | sim | — | — |
| cidade | varchar(100) | sim | — | — |
| estado | varchar(2) | sim | — | — |
| responsavel_mesmo_endereco | tinyint(1) | não | — | — |
| responsavel_cep | varchar(8) | sim | — | — |
| responsavel_rua | varchar(150) | sim | — | — |
| responsavel_numero | varchar(10) | sim | — | — |
| responsavel_complemento | varchar(100) | sim | — | — |
| responsavel_bairro | varchar(100) | sim | — | — |
| responsavel_cidade | varchar(100) | sim | — | — |
| responsavel_estado | varchar(2) | sim | — | — |

### alunos_turma  (classe AlunoTurma)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| aluno_id | int | não | PK, FK | → alunos.id |
| turma_id | int | não | PK, FK | → turma.id |

### aula  (classe Aula)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| descricao | varchar(255) | sim | — | — |
| materia_id | int | não | FK | → materias.id |
| professor_id | int | não | FK | → professor.id |
| turma_id | int | sim | FK | → turma.id |
| data_inicio | date | não | — | — |
| hora_inicio | time | não | — | — |
| hora_fim | time | não | — | — |
| status | varchar(20) | não | — | — |
| ativo | tinyint(1) | não | — | — |
| frequencia_registrada_em | datetime | sim | — | — |

### aula_aluno  (classe AulaAluno)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| aula_id | int | não | PK, FK | → aula.id |
| aluno_id | int | não | PK, FK | → alunos.id |
| presente | tinyint(1) | sim | — | — |
| motivo_nao_registro | varchar(30) | sim | — | — |
| vinculo_cobranca_id | int | sim | FK | → vinculo_cobranca.id |
| reposicao | tinyint(1) | não | — | — |

### categoria_despesa  (classe CategoriaDespesa)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| nome | varchar(80) | não | UK | uq_categoria_despesa_nome(nome) |
| ativo | tinyint(1) | não | — | — |

### categoria_receita  (classe CategoriaReceita)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| nome | varchar(80) | não | UK | uq_categoria_receita_nome(nome) |
| ativo | tinyint(1) | não | — | — |

### conta_pagar  (classe ContaPagar)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| descricao | varchar(255) | não | — | — |
| categoria_despesa_id | int | não | FK | → categoria_despesa.id |
| favorecido | varchar(150) | sim | — | — |
| valor | decimal(10,2) | não | — | — |
| competencia | date | sim | — | — |
| data_vencimento | date | não | — | — |
| data_pagamento | date | sim | — | — |
| forma_pagamento_id | int | sim | FK | → forma_pagamento.id |
| status | varchar(20) | não | — | — |
| observacoes | text | sim | — | — |
| arquivo_conteudo | mediumblob | sim | — | — |
| arquivo_nome_original | varchar(255) | sim | — | — |
| arquivo_tipo_mime | varchar(100) | sim | — | — |
| arquivo_tamanho_bytes | int unsigned | sim | — | — |
| arquivo_data_upload | datetime | sim | — | — |

### envio_lembrete_pagamento  (classe EnvioLembretePagamento)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| aluno_id | int | não | FK, UK | → alunos.id; uq_enviolembretepagamento_aluno_dia(aluno_id,data_envio) |
| data_envio | date | não | UK | uq_enviolembretepagamento_aluno_dia(aluno_id,data_envio) |
| tentado_em | datetime | não | — | — |
| destinatarios | varchar(500) | não | — | — |
| resultado | varchar(20) | não | — | — |
| tentativas | int | não | — | — |
| detalhe | varchar(500) | sim | — | — |

### exclusao_professor_token  (classe ExclusaoProfessorToken)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | bigint | não | PK | — |
| admin_id | int | não | FK | → admin.id |
| professor_id | int | não | FK | → professor.id |
| token_hash | varchar(255) | não | UK | uq_exclusao_professor_token_hash(token_hash) |
| criado_em | datetime | não | — | — |
| expira_em | datetime | não | — | — |
| usado | tinyint(1) | não | — | — |

### forma_pagamento  (classe FormaPagamento)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| forma | varchar(50) | não | UK | uq_forma_pagamento_forma(forma) |
| descricao | varchar(255) | sim | — | — |
| ativo | tinyint(1) | não | — | — |

### lembrete  (classe Lembrete)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| turma_id | int | não | FK | → turma.id |
| status | varchar(20) | não | — | — |
| hora_programada | datetime | não | — | — |
| destinatarios | varchar(255) | não | — | — |
| canal | varchar(20) | não | — | — |
| antecedencia_hora | int | não | — | — |
| ativo | tinyint(1) | não | — | — |
| destinatarios_tentados | text | sim | — | — |
| envios_com_sucesso | int | não | — | — |

### materias  (classe Materia)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| nome | varchar(100) | não | UK | uq_materias_nome(nome) |
| descricao | varchar(255) | sim | — | — |
| nivel | varchar(100) | sim | — | — |
| ativo | tinyint(1) | não | — | — |

### notificacao  (classe Notificacao)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| professor_id | int | não | FK, UK | → professor.id; uq_notificacao_tipo_professor_aluno(tipo,professor_id,aluno_id) |
| tipo | varchar(40) | não | UK, UK | uq_notificacao_tipo_aula(tipo,aula_id); uq_notificacao_tipo_professor_aluno(tipo,professor_id,aluno_id) |
| aula_id | int | sim | FK, UK | → aula.id; uq_notificacao_tipo_aula(tipo,aula_id) |
| aluno_id | int | sim | FK, UK | → alunos.id; uq_notificacao_tipo_professor_aluno(tipo,professor_id,aluno_id) |
| criada_em | datetime | não | — | — |
| lida_em | datetime | sim | — | — |
| resolvida_em | datetime | sim | — | — |

### pagamento  (classe Pagamento)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| aluno_id | int | não | FK | → alunos.id |
| descricao | varchar(255) | sim | — | — |
| forma_pagamento_id | int | sim | FK | → forma_pagamento.id |
| categoria_receita_id | int | sim | FK | → categoria_receita.id |
| data_vencimento | date | não | — | — |
| data_pagamento | date | sim | — | — |
| competencia | date | sim | UK | uq_pagamento_vinculo_competencia(vinculo_cobranca_id,competencia) |
| valor_final | decimal(10,2) | não | — | — |
| status | varchar(20) | não | — | — |
| observacoes | text | sim | — | — |
| arquivo_conteudo | mediumblob | sim | — | — |
| arquivo_nome_original | varchar(255) | sim | — | — |
| arquivo_tipo_mime | varchar(100) | sim | — | — |
| arquivo_tamanho_bytes | int unsigned | sim | — | — |
| arquivo_data_upload | datetime | sim | — | — |
| vinculo_cobranca_id | int | sim | FK, UK | → vinculo_cobranca.id; uq_pagamento_vinculo_competencia(vinculo_cobranca_id,competencia) |
| lembrete_vencimento_enviado | tinyint(1) | não | — | — |

### pagamento_aula  (classe PagamentoAula)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| pagamento_id | int | não | PK, FK | → pagamento.id |
| aula_id | int | não | PK, FK | → aula.id |

### professor  (classe Professor)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| nome | varchar(150) | não | — | — |
| cpf | varchar(14) | não | UK | uq_professor_cpf(cpf) |
| email | varchar(150) | não | UK | uq_professor_email(email) |
| senha | varchar(255) | não | — | — |
| telefone | varchar(20) | sim | — | — |
| ativo | tinyint(1) | não | — | — |

### ra_controle  (classe RaControle)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| ano | int | não | PK | — |
| semestre | tinyint | não | PK | — |
| ultimo_sequencial | int | não | — | — |

### refresh_token  (classe RefreshToken)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | bigint | não | PK | — |
| usuario_id | int | não | — | — |
| perfil | varchar(20) | não | — | — |
| token_hash | varchar(255) | não | UK | uq_refresh_token_hash(token_hash) |
| criado_em | datetime | não | — | — |
| expira_em | datetime | não | — | — |
| revogado_em | datetime | sim | — | — |
| substituido_por_token_hash | varchar(255) | sim | — | — |
| ip_criacao | varchar(45) | sim | — | — |
| user_agent | varchar(255) | sim | — | — |

### regra_lembrete_pagamento  (classe RegraLembretePagamento)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| ativo | tinyint(1) | não | — | — |
| dia_semana | tinyint | não | — | — |
| hora | time | não | — | — |

### senha_reset_token  (classe SenhaResetToken)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | bigint | não | PK | — |
| professor_id | int | não | FK | → professor.id |
| token_hash | varchar(255) | não | UK | uq_senha_reset_token_hash(token_hash) |
| criado_em | datetime | não | — | — |
| expira_em | datetime | não | — | — |
| usado | tinyint(1) | não | — | — |

### turma  (classe Turma)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| professor_id | int | não | FK | → professor.id |
| nome | varchar(100) | não | — | — |
| materia_id | int | sim | FK | → materias.id |
| tipo | varchar(20) | não | — | — |
| data_inicio | date | sim | — | — |
| data_fim | date | sim | — | — |
| ativo | tinyint(1) | não | — | — |

### vinculo_cobranca  (classe VinculoCobranca)

| Coluna | Tipo | Nulo | Chave | Referência / Único |
|---|---|---|---|---|
| id | int | não | PK | — |
| aluno_id | int | não | FK | → alunos.id |
| turma_id | int | sim | FK | → turma.id |
| modalidade | varchar(20) | não | — | — |
| valor | decimal(10,2) | não | — | — |
| aulas_incluidas | int | sim | — | — |
| saldo_aulas | int | sim | — | — |
| ativo | tinyint(1) | não | — | — |
| saida_registrada_em | datetime | sim | — | — |
| total_aulas_pacote | int | sim | — | — |
| data_inicio | date | sim | — | — |
| data_fim | date | sim | — | — |
| chave_avulsa_ativa | varchar(30) | sim | UK | uq_vinculocobranca_chave_avulsa_ativa(chave_avulsa_ativa) |

## D. Relacionamentos entre tabelas

| # | Tabela de origem (com a FK) | Coluna FK | Tabela de destino | Cardinalidade (origem : destino) | Obrigatória | Exclusão | Restrição |
|---|---|---|---|---|---|---|---|
| 1 | alunos_turma | aluno_id | alunos | N : 1 | sim | NO ACTION | fk_alunosturma_aluno |
| 2 | alunos_turma | turma_id | turma | N : 1 | sim | NO ACTION | fk_alunosturma_turma |
| 3 | aula | materia_id | materias | N : 1 | sim | NO ACTION | fk_aula_materia |
| 4 | aula | professor_id | professor | N : 1 | sim | NO ACTION | fk_aula_professor |
| 5 | aula | turma_id | turma | N : 0..1 | não | NO ACTION | fk_aula_turma |
| 6 | aula_aluno | aluno_id | alunos | N : 1 | sim | NO ACTION | fk_aulaaluno_aluno |
| 7 | aula_aluno | aula_id | aula | N : 1 | sim | NO ACTION | fk_aulaaluno_aula |
| 8 | aula_aluno | vinculo_cobranca_id | vinculo_cobranca | N : 0..1 | não | NO ACTION | fk_aulaaluno_vinculo_cobranca |
| 9 | conta_pagar | categoria_despesa_id | categoria_despesa | N : 1 | sim | NO ACTION | fk_contapagar_categoria |
| 10 | conta_pagar | forma_pagamento_id | forma_pagamento | N : 0..1 | não | NO ACTION | fk_contapagar_forma |
| 11 | envio_lembrete_pagamento | aluno_id | alunos | N : 1 | sim | NO ACTION | fk_enviolembretepagamento_aluno |
| 12 | exclusao_professor_token | admin_id | admin | N : 1 | sim | NO ACTION | fk_exclusao_professor_token_admin |
| 13 | exclusao_professor_token | professor_id | professor | N : 1 | sim | NO ACTION | fk_exclusao_professor_token_professor |
| 14 | lembrete | turma_id | turma | N : 1 | sim | NO ACTION | fk_lembrete_turma |
| 15 | notificacao | aluno_id | alunos | N : 0..1 | não | NO ACTION | fk_notificacao_aluno |
| 16 | notificacao | aula_id | aula | N : 0..1 | não | NO ACTION | fk_notificacao_aula |
| 17 | notificacao | professor_id | professor | N : 1 | sim | NO ACTION | fk_notificacao_professor |
| 18 | pagamento | aluno_id | alunos | N : 1 | sim | NO ACTION | fk_pagamento_aluno |
| 19 | pagamento | categoria_receita_id | categoria_receita | N : 0..1 | não | NO ACTION | fk_pagamento_categoria_receita |
| 20 | pagamento | forma_pagamento_id | forma_pagamento | N : 0..1 | não | NO ACTION | fk_pagamento_forma |
| 21 | pagamento | vinculo_cobranca_id | vinculo_cobranca | N : 0..1 | não | NO ACTION | fk_pagamento_vinculo_cobranca |
| 22 | pagamento_aula | aula_id | aula | N : 1 | sim | NO ACTION | fk_pagamentoaula_aula |
| 23 | pagamento_aula | pagamento_id | pagamento | N : 1 | sim | NO ACTION | fk_pagamentoaula_pagamento |
| 24 | senha_reset_token | professor_id | professor | N : 1 | sim | NO ACTION | fk_senha_reset_token_professor |
| 25 | turma | materia_id | materias | N : 0..1 | não | NO ACTION | fk_turma_materia |
| 26 | turma | professor_id | professor | N : 1 | sim | NO ACTION | fk_turma_professor |
| 27 | vinculo_cobranca | aluno_id | alunos | N : 1 | sim | NO ACTION | fk_vinculocobranca_aluno |
| 28 | vinculo_cobranca | turma_id | turma | N : 0..1 | não | NO ACTION | fk_vinculocobranca_turma |

Tabelas de associação com chave primária composta: `alunos_turma` (aluno_id, turma_id), `aula_aluno` (aula_id, aluno_id), `pagamento_aula` (pagamento_id, aula_id). Cada uma vira um relacionamento N:N entre as duas tabelas ligadas.

## E. Diagramas de contexto por estória

Para cada estória: classes e tabelas que devem aparecer nos diagramas de contexto (os mesmos nomes constam, em uma linha, nos blocos da ERS), com o motivo em poucas palavras.

### Estória 1: Gerenciar Professor

**Classes:**

- Professor — entidade principal da estória

**Tabelas:**

- professor — entidade principal da estória

### Estória 2: Gerenciar Alunos

**Classes:**

- Aluno — entidade principal da estória
- AlunoTurma — AlunoTurma aponta para Aluno
- Turma — AlunoTurma liga Turma ao contexto
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- alunos — entidade principal da estória
- alunos_turma — AlunoTurma aponta para Aluno
- turma — AlunoTurma liga Turma ao contexto

### Estória 3: Gerenciar Matéria

**Classes:**

- Materia — entidade principal da estória
- Aula — Aula aponta para Materia

**Tabelas:**

- materias — entidade principal da estória
- aula — Aula aponta para Materia

### Estória 4: Gerenciar Aula

**Classes:**

- Aula — entidade principal da estória
- Materia — Aula aponta para Materia
- Turma — Aula aponta para Turma
- Professor — Aula aponta para Professor
- AulaAluno — AulaAluno aponta para Aula
- Aluno — AulaAluno liga Aluno ao contexto
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- aula — entidade principal da estória
- materias — Aula aponta para Materia
- turma — Aula aponta para Turma
- professor — Aula aponta para Professor
- aula_aluno — AulaAluno aponta para Aula
- alunos — AulaAluno liga Aluno ao contexto

### Estória 5: Gerenciar Lembretes dos Alunos

**Classes:**

- Lembrete — entidade principal da estória
- Turma — Lembrete aponta para Turma
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- lembrete — entidade principal da estória
- turma — Lembrete aponta para Turma

### Estória 6: Gerenciar Turma

**Classes:**

- Turma — entidade principal da estória
- Professor — Turma aponta para Professor
- AlunoTurma — AlunoTurma aponta para Turma
- Aluno — AlunoTurma liga Aluno ao contexto
- Materia — Turma aponta para Materia
- Aula — Aula aponta para Turma
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- turma — entidade principal da estória
- professor — Turma aponta para Professor
- alunos_turma — AlunoTurma aponta para Turma
- alunos — AlunoTurma liga Aluno ao contexto
- materias — Turma aponta para Materia
- aula — Aula aponta para Turma

### Estória 7: Autenticar Usuário

**Classes:**

- Admin — entidade principal da estória
- Professor — entidade principal da estória
- Aluno — entidade principal da estória
- RefreshToken — entidade principal da estória
- PerfilUsuario — enumeração usada por RefreshToken

**Tabelas:**

- admin — entidade principal da estória
- professor — entidade principal da estória
- alunos — entidade principal da estória
- refresh_token — entidade principal da estória

### Estória 8: Registrar Sessão de Aula

**Classes:**

- Aula — entidade principal da estória
- AulaAluno — entidade principal da estória
- Aluno — AulaAluno aponta para Aluno
- Turma — Aula aponta para Turma
- VinculoCobranca — AulaAluno aponta para VinculoCobranca
- ModalidadeCobranca — enumeração usada por VinculoCobranca
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- aula — entidade principal da estória
- aula_aluno — entidade principal da estória
- alunos — AulaAluno aponta para Aluno
- turma — Aula aponta para Turma
- vinculo_cobranca — AulaAluno aponta para VinculoCobranca

### Estória 9: Registrar Pagamento

**Classes:**

- Pagamento — entidade principal da estória
- PagamentoAula — PagamentoAula aponta para Pagamento
- Aula — PagamentoAula liga Aula ao contexto
- Aluno — Pagamento aponta para Aluno
- FormaPagamento — Pagamento aponta para FormaPagamento
- CategoriaReceita — Pagamento aponta para CategoriaReceita

**Tabelas:**

- pagamento — entidade principal da estória
- pagamento_aula — PagamentoAula aponta para Pagamento
- aula — PagamentoAula liga Aula ao contexto
- alunos — Pagamento aponta para Aluno
- forma_pagamento — Pagamento aponta para FormaPagamento
- categoria_receita — Pagamento aponta para CategoriaReceita

### Estória 10: Agendamento

**Classes:**

- Aula — entidade principal da estória
- Turma — Aula aponta para Turma
- Materia — Aula aponta para Materia
- Professor — Aula aponta para Professor
- Aluno — AulaAluno liga Aluno ao contexto
- AlunoTurma — compartilha Turma com a entidade principal
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- aula — entidade principal da estória
- turma — Aula aponta para Turma
- materias — Aula aponta para Materia
- professor — Aula aponta para Professor
- alunos — AulaAluno liga Aluno ao contexto
- alunos_turma — compartilha Turma com a entidade principal

### Estória 11: Exibição de Dashboard de Alunos

**Classes:**

- Aula — entidade principal da estória
- Aluno — Pagamento aponta para Aluno
- Pagamento — entidade principal da estória
- Turma — Aula aponta para Turma
- VinculoCobranca — Pagamento aponta para VinculoCobranca
- ModalidadeCobranca — enumeração usada por VinculoCobranca
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- aula — entidade principal da estória
- alunos — Pagamento aponta para Aluno
- pagamento — entidade principal da estória
- turma — Aula aponta para Turma
- vinculo_cobranca — Pagamento aponta para VinculoCobranca

### Estória 12: Relatório de Agenda

**Classes:**

- Aula — entidade principal da estória
- Turma — Aula aponta para Turma
- Materia — Aula aponta para Materia
- AulaAluno — AulaAluno aponta para Aula
- Aluno — AulaAluno liga Aluno ao contexto
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- aula — entidade principal da estória
- turma — Aula aponta para Turma
- materias — Aula aponta para Materia
- aula_aluno — AulaAluno aponta para Aula
- alunos — AulaAluno liga Aluno ao contexto

### Estória 13: Relatório de Histórico do Aluno

**Classes:**

- Aluno — entidade principal da estória
- AulaAluno — AulaAluno aponta para Aluno
- Aula — AulaAluno liga Aula ao contexto
- Turma — AlunoTurma liga Turma ao contexto
- Materia — matéria das aulas do histórico
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- alunos — entidade principal da estória
- aula_aluno — AulaAluno aponta para Aluno
- aula — AulaAluno liga Aula ao contexto
- turma — AlunoTurma liga Turma ao contexto
- materias — matéria das aulas do histórico

### Estória 14: Relatório de Pagamentos

**Classes:**

- Pagamento — entidade principal da estória
- PagamentoAula — PagamentoAula aponta para Pagamento
- Aula — PagamentoAula liga Aula ao contexto
- Aluno — Pagamento aponta para Aluno
- FormaPagamento — Pagamento aponta para FormaPagamento

**Tabelas:**

- pagamento — entidade principal da estória
- pagamento_aula — PagamentoAula aponta para Pagamento
- aula — PagamentoAula liga Aula ao contexto
- alunos — Pagamento aponta para Aluno
- forma_pagamento — Pagamento aponta para FormaPagamento

### Estória 15: Relatório Financeiro

**Classes:**

- Pagamento — entidade principal da estória
- FormaPagamento — ContaPagar aponta para FormaPagamento
- Aluno — Pagamento aponta para Aluno
- ContaPagar — entidade principal da estória
- CategoriaReceita — Pagamento aponta para CategoriaReceita
- CategoriaDespesa — ContaPagar aponta para CategoriaDespesa

**Tabelas:**

- pagamento — entidade principal da estória
- forma_pagamento — ContaPagar aponta para FormaPagamento
- alunos — Pagamento aponta para Aluno
- conta_pagar — entidade principal da estória
- categoria_receita — Pagamento aponta para CategoriaReceita
- categoria_despesa — ContaPagar aponta para CategoriaDespesa

### Estória 16: Relatório do Período da Agenda

**Classes:**

- Aula — entidade principal da estória
- Turma — Aula aponta para Turma
- Materia — Aula aponta para Materia
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- aula — entidade principal da estória
- turma — Aula aponta para Turma
- materias — Aula aponta para Materia

### Estória 17: Relatório de Alunos

**Classes:**

- Aluno — entidade principal da estória
- AlunoTurma — AlunoTurma aponta para Aluno
- Turma — AlunoTurma liga Turma ao contexto
- Pagamento — Pagamento aponta para Aluno
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- alunos — entidade principal da estória
- alunos_turma — AlunoTurma aponta para Aluno
- turma — AlunoTurma liga Turma ao contexto
- pagamento — Pagamento aponta para Aluno

### Estória 18: Relatório de Matérias

**Classes:**

- Materia — entidade principal da estória
- Aula — Aula aponta para Materia
- AulaAluno — liga alunos às aulas da matéria
- Aluno — alunos atendidos na matéria

**Tabelas:**

- materias — entidade principal da estória
- aula — Aula aponta para Materia
- aula_aluno — liga alunos às aulas da matéria
- alunos — alunos atendidos na matéria

### Estória 19: Gerar Lembrete aos Clientes

**Classes:**

- Lembrete — entidade principal da estória
- Turma — Lembrete aponta para Turma
- AlunoTurma — compartilha Turma com a entidade principal
- Aluno — destinatário do lembrete, via Turma
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- lembrete — entidade principal da estória
- turma — Lembrete aponta para Turma
- alunos_turma — compartilha Turma com a entidade principal
- alunos — destinatário do lembrete, via Turma

### Estória 20: Administrar o Acesso da Professora

**Classes:**

- Admin — entidade principal da estória
- Professor — entidade principal da estória
- ExclusaoProfessorToken — entidade principal da estória

**Tabelas:**

- admin — entidade principal da estória
- professor — entidade principal da estória
- exclusao_professor_token — entidade principal da estória

### Estória 21: Recuperar Senha e Manter a Sessão

**Classes:**

- SenhaResetToken — entidade principal da estória
- RefreshToken — entidade principal da estória
- Professor — SenhaResetToken aponta para Professor
- PerfilUsuario — enumeração usada por RefreshToken

**Tabelas:**

- senha_reset_token — entidade principal da estória
- refresh_token — entidade principal da estória
- professor — SenhaResetToken aponta para Professor

### Estória 22: Gerenciar Vínculo de Cobrança do Aluno

**Classes:**

- VinculoCobranca — entidade principal da estória
- Aluno — VinculoCobranca aponta para Aluno
- Turma — VinculoCobranca aponta para Turma
- Pagamento — Pagamento aponta para VinculoCobranca
- ModalidadeCobranca — enumeração usada por VinculoCobranca
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- vinculo_cobranca — entidade principal da estória
- alunos — VinculoCobranca aponta para Aluno
- turma — VinculoCobranca aponta para Turma
- pagamento — Pagamento aponta para VinculoCobranca

### Estória 23: Gerar Cobranças Automáticas

**Classes:**

- AulaAluno — AulaAluno aponta para VinculoCobranca
- VinculoCobranca — entidade principal da estória
- Pagamento — entidade principal da estória
- Aula — compartilha Turma com a entidade principal
- Aluno — Pagamento aponta para Aluno
- ModalidadeCobranca — enumeração usada por VinculoCobranca

**Tabelas:**

- aula_aluno — AulaAluno aponta para VinculoCobranca
- vinculo_cobranca — entidade principal da estória
- pagamento — entidade principal da estória
- aula — compartilha Turma com a entidade principal
- alunos — Pagamento aponta para Aluno

### Estória 24: Gerenciar Pacote de Aulas e Turma de Pacote

**Classes:**

- VinculoCobranca — entidade principal da estória
- Turma — entidade principal da estória
- Aluno — VinculoCobranca aponta para Aluno
- AlunoTurma — AlunoTurma aponta para Turma
- Pagamento — Pagamento aponta para VinculoCobranca
- ModalidadeCobranca — enumeração usada por VinculoCobranca
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- vinculo_cobranca — entidade principal da estória
- turma — entidade principal da estória
- alunos — VinculoCobranca aponta para Aluno
- alunos_turma — AlunoTurma aponta para Turma
- pagamento — Pagamento aponta para VinculoCobranca

### Estória 25: Gerenciar Contas a Pagar

**Classes:**

- ContaPagar — entidade principal da estória
- CategoriaDespesa — ContaPagar aponta para CategoriaDespesa
- FormaPagamento — ContaPagar aponta para FormaPagamento

**Tabelas:**

- conta_pagar — entidade principal da estória
- categoria_despesa — ContaPagar aponta para CategoriaDespesa
- forma_pagamento — ContaPagar aponta para FormaPagamento

### Estória 26: Anexar Comprovante e Mudar o Status das Contas

**Classes:**

- Pagamento — entidade principal da estória
- ContaPagar — entidade principal da estória
- CategoriaReceita — Pagamento aponta para CategoriaReceita
- CategoriaDespesa — ContaPagar aponta para CategoriaDespesa
- FormaPagamento — ContaPagar aponta para FormaPagamento

**Tabelas:**

- pagamento — entidade principal da estória
- conta_pagar — entidade principal da estória
- categoria_receita — Pagamento aponta para CategoriaReceita
- categoria_despesa — ContaPagar aponta para CategoriaDespesa
- forma_pagamento — ContaPagar aponta para FormaPagamento

### Estória 27: Acompanhar a Visão Geral e os Indicadores Financeiros

**Classes:**

- Pagamento — entidade principal da estória
- ContaPagar — entidade principal da estória
- CategoriaReceita — Pagamento aponta para CategoriaReceita
- CategoriaDespesa — ContaPagar aponta para CategoriaDespesa
- FormaPagamento — ContaPagar aponta para FormaPagamento
- Aluno — Pagamento aponta para Aluno

**Tabelas:**

- pagamento — entidade principal da estória
- conta_pagar — entidade principal da estória
- categoria_receita — Pagamento aponta para CategoriaReceita
- categoria_despesa — ContaPagar aponta para CategoriaDespesa
- forma_pagamento — ContaPagar aponta para FormaPagamento
- alunos — Pagamento aponta para Aluno

### Estória 28: Receber Notificações e Enviar Lembretes de Pagamento

**Classes:**

- Notificacao — entidade principal da estória
- RegraLembretePagamento — entidade principal da estória
- EnvioLembretePagamento — entidade principal da estória
- Aula — Notificacao aponta para Aula
- Aluno — EnvioLembretePagamento aponta para Aluno
- Professor — Notificacao aponta para Professor
- TipoNotificacao — enumeração usada por Notificacao

**Tabelas:**

- notificacao — entidade principal da estória
- regra_lembrete_pagamento — entidade principal da estória
- envio_lembrete_pagamento — entidade principal da estória
- aula — Notificacao aponta para Aula
- alunos — EnvioLembretePagamento aponta para Aluno
- professor — Notificacao aponta para Professor

### Estória 29: Repetir Aulas e Repor Aula de Aluno

**Classes:**

- Aula — entidade principal da estória
- AulaAluno — entidade principal da estória
- Aluno — AulaAluno aponta para Aluno
- Turma — Aula aponta para Turma
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- aula — entidade principal da estória
- aula_aluno — entidade principal da estória
- alunos — AulaAluno aponta para Aluno
- turma — Aula aponta para Turma

### Estória 30: Registrar Endereço do Aluno e Reativar Registros Excluídos

**Classes:**

- Aluno — entidade principal da estória
- Turma — entidade principal da estória
- Materia — entidade principal da estória
- TipoTurma — enumeração usada por Turma

**Tabelas:**

- alunos — entidade principal da estória
- turma — entidade principal da estória
- materias — entidade principal da estória

### Estória 31: Configurar a Aparência do Sistema

Sem classes nem tabelas: as preferências de aparência ficam no navegador (nada é gravado no servidor).
