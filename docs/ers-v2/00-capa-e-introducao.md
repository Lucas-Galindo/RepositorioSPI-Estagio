# Capa e Introdução

<!-- ERS v1.4, p. 1 a 8 (capa, sumário, capítulos 1 e 2.1/2.2). Fase 2, Resto: reescrita com base nas specs e no código. A folha de assinaturas eletrônicas (p. 54) não é copiada (decisão 12). -->

## Capa

FACULDADE DE INFORMÁTICA DE PRESIDENTE PRUDENTE (FIPP)

ESPECIFICAÇÃO DE REQUISITOS DE SOFTWARE (ERS)

Versão 2.0 <!-- decisão 11 em decisoes.md; a v1.4 trazia "MANUAL DO SISTEMA" -->

PROGRAMA DE ESTÁGIO SUPERVISIONADO

LUCAS MARÇON TEIXEIRA GALINDO

57.511.898 ELAINE MELLO MARCON GALINDO

João Antonio Tafarello Guelfi

12/2026

## Sumário

[Índice da ERS v1.4: 1. INTRODUÇÃO (1.1 Objetivo, 1.2 Escopo, 1.3 Definições, Siglas e Abreviações, 1.4 Referências, 1.5 Informações Adicionais [1.5.1 Dados da Instituição, 1.5.2 Dados da Empresa], 1.6 Visão Geral); 2. REQUISITOS DE SOFTWARE (2.1 Lista de Funções/Estórias de Usuários, 2.2 Modelo Conceitual de Classes, 2.3 Especificação das Estórias de Usuário); 3. PROJETO DE SOFTWARE (3.1 Diagrama de Classes Final, 3.2 Diagrama Entidade-Relacionamento Final); 4. PROCEDIMENTOS DE INSTALAÇÃO; 5. REFERÊNCIAS. O sumário da v2.0 será gerado no .docx e deve incluir o capítulo 2.3 com as estórias novas.]

# 1. INTRODUÇÃO

## 1.1 Objetivo

Este documento visa definir de maneira clara os requisitos funcionais e não funcionais que o SPI – Sistema para Professoras Independentes deverá atender, servindo como um acordo entre cliente e desenvolvedores. O público-alvo deste documento são os autores do projeto, a professora responsável pelo negócio e o orientador do trabalho. Este documento visa especificar e compartilhar o funcionamento do sistema, propondo transparência e confiabilidade quanto às funcionalidades a serem desenvolvidas. Ele será continuamente revisado ao longo do desenvolvimento, permitindo a adaptação às necessidades emergentes conforme o projeto avança. Esta é a versão 2.0, que revisa a versão 1.4 com base nas especificações e no código do sistema; a tabela de revisões está no início do documento. <!-- decisoes.md -->

## 1.2 Escopo

O sistema proposto, SPI – Sistema para Professoras Independentes, é uma solução para a organização da rotina de professoras particulares independentes, eliminando o uso de planilhas e aplicativos de mensagens como principal ferramenta de controle. O SPI consiste em múltiplos módulos que auxiliam a professora na gestão de seus alunos, matérias, turmas e aulas, além do controle financeiro e da comunicação com os clientes.

O sistema tem cadastro próprio de acesso, autenticado por login e senha, para a professora e para o Administrador. Os alunos também têm e-mail e senha cadastrados, mas o **acesso do aluno ao sistema ainda não está disponível** (requisito adiado). <!-- spec 087 FR-007; decisão 4 -->  A professora poderá cadastrar suas matérias e níveis de ensino livremente, de acordo com sua área de atuação, já que o sistema não se limita a um único tipo de conteúdo pedagógico. O cadastro e gerenciamento de alunos também é contemplado, permitindo reunir em um só lugar as informações de cada aluno, o endereço dele e do responsável, e seu histórico de aulas.

O SPI conta com o módulo de gerenciamento de turmas e aulas, possibilitando organizar os alunos em grupos ou atendimentos individuais, a repetição semanal de aulas, a reposição de aula e o registro de cada sessão de aula ministrada (chamada feita nos detalhes da aula, depois do início), criando assim um histórico contínuo do progresso e da frequência de cada aluno. <!-- specs 056, 064, 077 -->

Há também o módulo de agendamento, responsável por organizar a agenda mensal de compromissos da professora, evitando conflitos de horário e facilitando o planejamento da rotina. Junto a ele, o sistema conta com o gerenciamento de lembretes, que enviam **e-mails** automáticos aos alunos e responsáveis, reduzindo faltas e esquecimentos; o envio por WhatsApp e SMS foi descontinuado. <!-- spec 001 -->

Para o controle financeiro, o sistema disponibiliza os módulos de contas a receber (registro de pagamentos, com anexo de comprovante), contas a pagar (despesas) e a visão geral financeira, além do vínculo de cobrança de cada aluno (por aula, mensalidade, pacote, semestralidade ou anuidade) com geração automática de cobranças, permitindo à professora manter o controle de valores recebidos e pendências sem depender de anotações manuais ou planilhas separadas. Um centro de notificações avisa sobre pendências, como aula sem frequência registrada. <!-- specs 023, 037, 038, 039, 062, 060, 064, 089 -->

O SPI também fornece um dashboard (Home) e relatórios para o acompanhamento do negócio. Com tela, estão os dashboards de Pagamentos, Financeiro, Alunos e Turmas; os relatórios de agenda, de histórico do aluno, do período da agenda e de matérias existem apenas na API (sem tela), e **nenhum relatório pode ser exportado em PDF, CSV ou Excel** (requisito não implementado). <!-- decisões 2 e 3 -->

O sistema, neste primeiro momento, **não** contempla o uso simultâneo por múltiplas professoras na mesma plataforma (o cadastro é de uma única professora), não realiza integração automática com meios de pagamento (como gateways de cartão ou PIX) e não conta com aplicativo mobile nativo, sendo estas funcionalidades passíveis de tratamento como requisitos adiados em versões futuras. <!-- spec 002 FR-001 -->

A realização do projeto oferece vantagens para a rotina da professora, unificando em um único sistema o controle pedagógico e o controle financeiro de sua atividade, hoje realizados de forma manual e fragmentada em planilhas e conversas de WhatsApp. O SPI é destinado ao uso individual de uma professora com CNPJ próprio, com a possibilidade de escalar futuramente para atender múltiplas professoras independentes na mesma plataforma.

## 1.3 Definições, Siglas e Abreviações

ERS – Documento de Especificação de Requisitos de Software

SPI – Sistema para Professoras Independentes

SGBD – Sistema Gerenciador de Banco de Dados

CNPJ – Cadastro Nacional da Pessoa Jurídica

CRUD – Create, Read, Update, Delete (Criar, Ler, Atualizar, Excluir)

Dashboard – Painel de indicadores e informações resumidas do sistema

Navegador – Chrome, Edge, Firefox

Desktop – Computador

Android – Sistema operacional móvel

iOS – Sistema operacional móvel

RA – Registro do Aluno, código único gerado automaticamente no cadastro <!-- spec 080 -->

2FA – Confirmação em duas etapas: código de uso único enviado por e-mail para confirmar a exclusão da professora <!-- spec 044 -->

JWT – Token de acesso assinado, com validade de 15 minutos, usado na autenticação <!-- spec 087 -->

Vínculo de cobrança – regra que define como cada aluno é cobrado: Avulsa (por aula), Mensalidade, Pacote, Semestral ou Anual <!-- spec 037, 062 -->

Pacote – conjunto de aulas pago antecipadamente, com saldo de aulas consumido a cada presença <!-- spec 041, 058 -->

Turma de pacote – turma fechada, com data de início e de fim <!-- spec 063 -->

Reposição – aula em que um aluno de fora da turma participa de uma aula da turma <!-- spec 056 -->

Exclusão lógica – o registro é marcado como inativo, sem ser apagado <!-- Constituição do projeto; specs 003, 004, 005, 006 -->

SMTP – protocolo de envio de e-mail (Gmail) <!-- spec 049 -->

## 1.4 Referências

| Nº | Título | Data Aquisição | Responsável pelo Fornecimento |
|---|---|---|---|
| 1 | Entrevista com a professora responsável | 10/08/2026 | Elaine Mello |
| 2 | | | |

## 1.5 Informações Adicionais

### 1.5.1 Dados da Instituição

Universidade do Oeste Paulista (Unoeste)

Faculdade de Informática de Presidente Prudente (FIPP)

José Bongiovani, 700 - Cidade Universitária - Bloco H - 1º andar

Telefone: (18) 3229-1060

Email: fipp@unoeste.br

### 1.5.2 Dados da Empresa

**Nome da Empresa:** 57.511.898 Elaine Mello Marçon Galindo

**CNPJ**: 57.511.898/0001-80

**Logradouro:** Rua/Avenida José Divino Lima, nº 61, Bairro Residencial Valência, Pirapozinho - SP, CEP 19202-520

Telefone: (18) 99641-9850

A empresa é uma prestação de serviços individual, de titularidade de Elaine Mello Marçon Galindo, professora particular independente sediada no município de Pirapozinho. A atuação está voltada ao ensino particular, atendendo alunos de forma individualizada ou em pequenos grupos, conforme a matéria e o nível de ensino contratado por cada aluno.

Atualmente, a gestão de alunos, agenda de aulas e controle financeiro é realizada de forma manual por aplicativos de mensagens (WhatsApp), sem uma ferramenta unificada de apoio à rotina do negócio.

A titular busca, com o desenvolvimento do sistema, modernizar sua forma de trabalho, reduzindo a dependência de controles manuais e fragmentados, mantendo maior organização sobre seus alunos, aulas e recebimentos

## 1.6 Visão Geral

Este documento está organizado de forma clara e objetiva, dividido em capítulos, tópicos e subtópicos. O Capítulo 1 apresenta uma visão geral sobre o sistema, contendo o objetivo, o escopo, as definições, siglas e abreviações, as referências coletadas e as informações adicionais sobre a instituição e a empresa envolvidas no projeto.

O Capítulo 2 apresenta os requisitos do sistema na forma de Estórias de Usuários, classificadas em Funções Básicas, Fundamentais e de Saída, com a situação de cada uma, incluindo o modelo conceitual de classes e a especificação detalhada de cada estória. As Estórias 1 a 19 são as da versão 1.4, revisadas; a partir da Estória 20 estão as estórias novas, que descrevem funcionalidades implementadas depois da versão 1.4.

O Capítulo 3 contém os artefatos de software produzidos ao longo das diversas etapas do desenvolvimento, apresentando o Diagrama de Classes Final e o Diagrama Entidade-Relacionamento Final do sistema, extraídos do sistema implementado.

O Capítulo 4 descreve os procedimentos de instalação do sistema, orientando passo a passo sobre como disponibilizá-lo para uso.

Por fim, o Capítulo 5 apresenta as referências coletadas, que foram essenciais para o entendimento do sistema e relevantes para o levantamento dos requisitos.

# 2. REQUISITOS DE SOFTWARE

## 2.1 Lista de Funções/Estórias de Usuários

As estórias de usuário estão classificadas e priorizadas de acordo com a complexidade e impacto no negócio. Cada estória representa um pequeno incremento de valor que pode ser entregue ao cliente, alinhando-se com a abordagem ágil de desenvolvimento. Esta seção tem por objetivo descrever os requisitos do sistema como Estórias de Usuários classificando-as em:

- **Funções Básicas:** referem-se às operações CRUD (create, read, update, delete) necessárias para a execução das funções fundamentais.
- **Funções Fundamentais:** referem-se às transações de negócio (movimentações);
- **Funções de Saída:** referem-se às funções que geram informações de saída relevantes para atender às necessidades do cliente (consultas/relatórios/dashboards com cruzamento de informações). Nesse caso, devem ser descritos não só os itens de entrada (filtros), mas também os itens de saída (informação) pertinentes.

Além da classificação, é necessário indicar a complexidade envolvida na implementação da estória em código, utilizando as categorias: MUITO BAIXA, BAIXA, MÉDIA, ALTA e MUITO ALTA. Também é importante especificar a situação atual da estória, informando se já foi implementada ou se ainda está pendente (Implementada, Parcial, API implementada sem tela ou não implementada). Por fim, o professor orientador deve fornecer um parecer conciso sobre a estória, destacando pontos de melhoria ou correção, partes que permanecem incompletas, ou quaisquer outras informações relevantes relacionadas a possíveis pendências.

| Id | Sobre a Estória de Usuário | Situação | Parecer do Orientador |
|---|---|---|---|
| 1 | **Título:** Gerenciar Professor<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA | Implementada | |
| 2 | **Título:** Gerenciar Alunos<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA | Parcial: matéria principal e busca por matéria não implementadas; login do aluno adiado | |
| 3 | **Título:** Gerenciar Matéria<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA | Implementada (busca por nível só na API) | |
| 4 | **Título:** Gerenciar Aula<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA | Implementada (filtro por aluno só na API) | |
| 5 | **Título:** Gerenciar Lembretes dos Alunos<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA | Implementada (só canal E-mail) | |
| 6 | **Título:** Gerenciar Turma<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA | Implementada | |
| 7 | **Título:** Autenticar Usuário<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** MÉDIA | Parcial: login do aluno adiado | |
| 8 | **Título:** Registrar Sessão de Aula<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** MÉDIA | Implementada | |
| 9 | **Título:** Registrar Pagamento<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** BAIXA | Implementada | |
| 10 | **Título:** Agendamento<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** MÉDIA | Parcial: visão diária/semanal e filtros na Agenda não implementados | |
| 11 | **Título:** Exibição de Dashboard de Alunos<br>**Classificação:** Saída<br>**Complexidade de Implementação:** MÉDIA | Parcial: a Home mostra parte dos indicadores; os demais só na API | |
| 12 | **Título:** Relatório de Agenda<br>**Classificação:** Saída<br>**Complexidade de Implementação:** BAIXA | API implementada, sem tela; exportação não implementada | |
| 13 | **Título:** Relatório de Histórico do Aluno<br>**Classificação:** Saída<br>**Complexidade de Implementação:** BAIXA | API implementada, sem tela; exportação não implementada | |
| 14 | **Título:** Relatório de Pagamentos<br>**Classificação:** Saída<br>**Complexidade de Implementação:** BAIXA | Parcial: dashboard implementado; exportação não implementada | |
| 15 | **Título:** Relatório Financeiro<br>**Classificação:** Saída<br>**Complexidade de Implementação:** BAIXA | Parcial: dashboard implementado; exportação não implementada | |
| 16 | **Título:** Relatório do Período da Agenda<br>**Classificação:** Saída<br>**Complexidade de Implementação:** MÉDIA | API implementada, sem tela; exportação não implementada | |
| 17 | **Título:** Relatório de Alunos<br>**Classificação:** Saída<br>**Complexidade de Implementação:** BAIXA | Parcial: dashboard implementado; lista de contato só na API; exportação não implementada | |
| 18 | **Título:** Relatório de Matérias<br>**Classificação:** Saída<br>**Complexidade de Implementação:** BAIXA | API implementada, sem tela; exportação não implementada | |
| 19 | **Título:** Gerar Lembrete aos Clientes<br>**Classificação:** Saída<br>**Complexidade de Implementação:** MÉDIA | Implementada (só canal E-mail) | |

| 20 | **Título:** Administrar o Acesso da Professora<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 21 | **Título:** Recuperar Senha e Manter a Sessão<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada (a professora recupera a senha; o aluno não entra no sistema) | |
| 22 | **Título:** Gerenciar Vínculo de Cobrança do Aluno<br>**Classificação:** Básica<br>**Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 23 | **Título:** Gerar Cobranças Automáticas<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** ALTA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 24 | **Título:** Gerenciar Pacote de Aulas e Turma de Pacote<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** ALTA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 25 | **Título:** Gerenciar Contas a Pagar<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 26 | **Título:** Anexar Comprovante e Mudar o Status das Contas<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 27 | **Título:** Acompanhar a Visão Geral e os Indicadores Financeiros<br>**Classificação:** Saída<br>**Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada (visão geral e indicadores em tela; sem exportação) | |
| 28 | **Título:** Receber Notificações e Enviar Lembretes de Pagamento<br>**Classificação:** Saída<br>**Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 29 | **Título:** Repetir Aulas e Repor Aula de Aluno<br>**Classificação:** Fundamental<br>**Complexidade de Implementação:** MÉDIA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 30 | **Título:** Registrar Endereço do Aluno e Reativar Registros Excluídos<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |
| 31 | **Título:** Configurar a Aparência do Sistema<br>**Classificação:** Básica<br>**Complexidade de Implementação:** BAIXA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] | Implementada | |

As estórias 20 a 31 foram acrescentadas na versão 2.0 (ver `decisoes.md`, decisão 13). A coluna "Parecer do Orientador" fica em branco, por ser do orientador. <!-- decisão 10 em decisoes.md; títulos do corpo da seção 2.3 (decisão 9): a v1.4 trazia na lista "Gerenciar Matérias", "Relatório de Pendências financeiras" e "Relatório Faturamento" -->

## 2.2 Modelo Conceitual de Classes

A seguir é apresentado o modelo conceitual que fornece uma visão clara e compreensível do domínio do sistema, ajudando a entender o que precisa ser implementado.

<!-- ERS v1.4, p. 8: o original é uma imagem (diagrama UML, só com os nomes das classes). Revisado com base no código (src/SPI.Domain/Entities). O diagrama completo será gerado na Fase 4 (diagramas/classes.md). -->

```text
Classes (entidades do sistema):
  Professor, Admin, Alunos, Materia, Turma, Aula, Lembrete, FormaPagamento, Pagamento,
  AlunoTurma (associação Alunos–Turma), AulaAluno (associação Aula–Alunos), PagamentoAula (associação Pagamento–Aula),
  VinculoCobranca, ContaPagar, CategoriaReceita, CategoriaDespesa, Notificacao,
  RegraLembretePagamento, EnvioLembretePagamento
  Apoio à autenticação: RefreshToken, SenhaResetToken, ExclusaoProfessorToken; controle do RA: RaControle
Relações verificadas nas chaves das entidades:
  Materia 1 → 0..* Aula
  Professor 1 → 0..* Aula
  Professor 1 → 0..* Turma
  Turma 0..* → 0..1 Materia                       (spec 075)
  Aula 0..* → 0..1 Turma
  Turma 1 → 0..* Lembrete
  Alunos 0..* — 0..* Turma    (AlunoTurma)
  Aula 0..* — 0..* Alunos     (AulaAluno, com o vínculo de cobrança aplicado e a marca de reposição)
  Pagamento 0..* — 0..* Aula  (PagamentoAula)
  Alunos 1 → 0..* Pagamento
  FormaPagamento 0..1 → 0..* Pagamento
  FormaPagamento 0..1 → 0..* ContaPagar
  CategoriaReceita 0..1 → 0..* Pagamento
  CategoriaDespesa 1 → 0..* ContaPagar
  Alunos 1 → 0..* VinculoCobranca (cada vínculo pode ter uma Turma, no caso do pacote)
  VinculoCobranca 0..1 → 0..* Pagamento
  Notificacao → Professor, Aula e Alunos
Removido em relação à v1.4: PessoaInfo (nunca existiu no código; spec 019) e as generalizações Professor → PessoaInfo e Alunos → PessoaInfo.
```

## 2.3 Especificação das Estórias de Usuário

As estórias 1 a 19 estão nos arquivos `estoria-01-...md` a `estoria-19-...md`; as estórias novas, na pasta `estorias-novas/` (Fase 3).
