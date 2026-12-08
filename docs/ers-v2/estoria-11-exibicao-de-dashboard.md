# Estória 11: Exibição de Dashboard de Alunos


**Classificação:** Saída · **Complexidade de Implementação:** MÉDIA · **Situação:** parcial (a Home mostra parte dos indicadores; os demais só existem na API)

COMO professora, quero visualizar um dashboard com indicadores resumidos do meu negócio, para acompanhar rapidamente minha rotina pedagógica e financeira.

## Especificação do Requisito

**Fluxo básico:**

1. Professora se autentica e é redirecionada ao Dashboard (Home). <!-- código: dashboard/page.tsx; Estória 7 -->
2. O sistema consulta e consolida, em tempo real, para um período (padrão: mês corrente) e, opcionalmente, para um aluno: total de aulas agendadas, total de alunos ativos, alunos atendidos, total de turmas ativas, valor pendente de recebimento, valor recebido no período, próximas aulas e lembretes pendentes. Os valores são calculados no servidor. <!-- spec 011 FR-001, FR-004; spec 071 FR-003, FR-004 -->
   - "Alunos atendidos" conta os alunos com presença em aula realizada no período. <!-- spec 071 FR-002; spec 096 -->
   - Se só a data final for informada, o período começa no 1º dia do mês dela; se só a inicial, termina um mês depois, menos um dia. <!-- spec 071 FR-005 -->
3. A Home exibe: "Próxima aula", "Alunos atendidos" (com presença em aula no período), "Recebidos no período" (contas a receber pagas no período), a "Agenda da semana" (clicar numa aula abre um pop-up de detalhes, sem editar) e a seção "Pacotes de aulas" (indicadores e lista de renovação; aulas dadas, restantes e estado de cada pacote), com filtro por aluno e por período. Os demais indicadores do passo 2 só existem na API. <!-- spec 011 FR-002, FR-003; specs 058, 061, 071; código: dashboard/page.tsx -->

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aula, Aluno, Pagamento, Turma, VinculoCobranca, ModalidadeCobranca, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula, alunos, pagamento, turma, vinculo_cobranca.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Home (Dashboard)]

[SUBSTITUIR POR PRINT ATUAL: Home, seção "Pacotes de aulas"]
