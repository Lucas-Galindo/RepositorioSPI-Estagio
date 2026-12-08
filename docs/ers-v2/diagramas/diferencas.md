# Diferenças entre os diagramas do PDF v1.4 e os diagramas reais (ERS v2.0)

<!-- Fase 4. Fonte: PDF v1.4 (cap. 3, p. 49-50, transcrito em 90-projeto-de-software.md da Fase 1) comparado com o esquema MySQL `spi_db` (information_schema, somente leitura) e com as entidades em src/SPI.Domain/Entities. -->

Os diagramas do PDF v1.4 tinham **10 tabelas** (11 classes, contando `PessoaInfo`). O banco real tem **23 tabelas** e 28 chaves estrangeiras. Os diagramas novos estão em [er.md](er.md) e [classes.md](classes.md); esta lista registra o que mudou.

## 1. Tabelas e classes novas (13)

| Tabela / classe | Para que existe | Estória |
|---|---|---|
| `admin` / `Admin` | Perfil administrador (acesso e exclusão de professora) | 7, 20 |
| `exclusao_professor_token` / `ExclusaoProfessorToken` | Token de confirmação da exclusão de professora | 20 |
| `senha_reset_token` / `SenhaResetToken` | Token de recuperação de senha | 21 |
| `refresh_token` / `RefreshToken` | Renovação de sessão (JWT) | 7, 21 |
| `ra_controle` / `RaControle` | Controle de geração do RA do aluno | 2 |
| `aula_aluno` / `AulaAluno` | Frequência (presença/falta), reposição e vínculo de cobrança por aluno em cada aula | 4, 8, 29 |
| `vinculo_cobranca` / `VinculoCobranca` | Modalidade de cobrança do aluno (avulsa, mensalidade, pacote etc.) | 22, 23, 24 |
| `categoria_receita` / `CategoriaReceita` | Categoria das receitas (Pagamento) | 15, 26 |
| `categoria_despesa` / `CategoriaDespesa` | Categoria das despesas (Contas a pagar) | 25 |
| `conta_pagar` / `ContaPagar` | Contas a pagar | 25, 26, 27 |
| `regra_lembrete_pagamento` / `RegraLembretePagamento` | Regras dos lembretes de pagamento | 28 |
| `envio_lembrete_pagamento` / `EnvioLembretePagamento` | Registro dos envios dos lembretes de pagamento | 28 |
| `notificacao` / `Notificacao` | Notificações da professora | 28 |

Também são novos os enums `ModalidadeCobranca`, `PerfilUsuario`, `TipoNotificacao` e `TipoTurma`.

## 2. Classe/tabela que deixou de existir

| No PDF v1.4 | No sistema atual |
|---|---|
| `PessoaInfo` (Nome, Telefone, Email, Senha, CPF), usada por Alunos e Professor | Não existe. Os campos ficam direto em `professor` e `alunos`. |

## 3. Diferenças em tabelas que já existiam

### professor
- Novos: `telefone` (opcional), `ativo`.
- `email` e `cpf` são únicos (UK); `senha` guarda 255 caracteres (o PDF previa VARCHAR(45)).

### alunos
- `ra` agora é único (UK); `ativo` (`TINYINT(1)`) substitui `STATUS_ATIVIDADE CHAR`. Novos: endereço do aluno e do responsável (`cep`, `rua`, `numero`, `complemento`, `bairro`, `cidade`, `estado`, `responsavel_*`, `responsavel_mesmo_endereco`) — estória 30.
- Renomeados: `TELEFONE_RESPO` → `telefone_responsavel`; `EMAIL_RESP` → `email_responsavel`.
- Tipo alterado: `VALOR_AULA FLOAT` → `valor_aula DECIMAL(10,2)`.
- `email`, `cpf` e `senha` são opcionais no banco; `email` e `cpf` são únicos.
- `frequencia` continua existindo (INT).

### turma
- Removido: `Aula_ID` (a ligação agora é na outra direção: `aula.turma_id`, opcional — aula pode ser individual, sem turma).
- Removido: `STATUS VARCHAR(45)`; entrou `ativo`.
- Novos: `tipo` (enum `TipoTurma`), `materia_id` (opcional), `data_inicio` e `data_fim` (opcionais).

### aula
- Novos: `turma_id` (opcional), `ativo`, `frequencia_registrada_em` (opcional).
- `status` agora é `VARCHAR(20)`; o diagrama de classes do PDF o tratava como `boolean` e o ER como `VARCHAR(45)` (inconsistência do próprio PDF).

### materias
- Novos: `ativo`; `nome` é único.

### lembrete
- `HORA_PROGRAMADA` passou de `TIME` para `DATETIME` (`hora_programada`).
- `DESTINATARIOS` passou de `VARCHAR(45)` para `VARCHAR(255)`.
- `ANTECEDENCIA_HORA` é `INT` (o diagrama de classes do PDF dizia `Time`; o ER dizia `INT` — o banco confirma `INT`).
- Novos: `ativo`, `destinatarios_tentados` (opcional), `envios_com_sucesso`.

### pagamento
- `DATA_PAGAMENTO VARCHAR(45)` → `data_pagamento DATE` (opcional).
- `VALOR FINAL DOUBLE` → `valor_final DECIMAL(10,2)`.
- `STATUS`: o diagrama de classes do PDF dizia `boolean`; no banco é `VARCHAR(20)`.
- `forma_pagamento_id` passou a ser opcional.
- Novos: `descricao`, `categoria_receita_id`, `competencia`, `observacoes`, `vinculo_cobranca_id`, `lembrete_vencimento_enviado` e os cinco campos do comprovante anexado (`arquivo_*`).

### pagamento_aula
- Removido o identificador próprio `PAGAMENTO_AULA_ID`; a chave primária é composta (`pagamento_id`, `aula_id`).

### forma_pagamento
- `forma` é única; novo `ativo`.

### alunos_turma
- Sem mudança estrutural (chave composta `aluno_id`, `turma_id`).

## 4. Diferenças no diagrama de classes (além das tabelas)

- O diagrama do PDF mostrava `+ get(); set();() : void` em `Materias`. As entidades do código não declaram métodos; só atributos e propriedades de navegação. O diagrama novo mostra só atributos.
- Os atributos de navegação (coleções e referências) foram representados como relações, não como atributos.
- Existe uma chave estrangeira sem propriedade de navegação no código: `notificacao.professor_id` → `professor`. No diagrama de classes ela não aparece como relação; no ER, aparece.

## 5. Como os diagramas novos foram feitos

- ER: gerado a partir do `information_schema` do banco local (`spi_db`), consulta somente de leitura, sem imprimir credenciais. Tipos com vírgula ou sublinhado foram ajustados para a sintaxe do Mermaid (por exemplo `DECIMAL(10,2)` aparece como `decimal(10_2)`).
- Classes: gerado a partir das entidades em `src/SPI.Domain/Entities`.
- Todos os blocos Mermaid foram validados com `mermaid-cli`.
- Diagramas de contexto de cada estória (1 a 31): subconjuntos dos diagramas completos, com as tabelas e classes relacionadas à estória.

## 6. Itens a confirmar

- [A CONFIRMAR: o banco local reflete o de produção? Os diagramas foram extraídos do banco local; as migrações 21 a 29 constam como "só local" nas anotações do projeto.]
