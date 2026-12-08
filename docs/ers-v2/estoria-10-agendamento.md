# Estória 10: Agendamento


**Classificação:** Fundamental · **Complexidade de Implementação:** MÉDIA · **Situação:** parcial (visão diária/semanal e filtros na Agenda não implementados)

COMO professora, quero visualizar e organizar minha agenda de compromissos, para evitar conflitos de horário e planejar minha rotina de aulas.

## Especificação do Requisito

**Fluxo básico:**

1. Professora acessa a Agenda e visualiza o calendário mensal, navegável entre meses, exibindo todas as aulas cadastradas, com os indicadores Hoje, Agendadas, Realizadas e Canceladas (o mês navegado; "Hoje" reflete sempre o dia atual) e a lista "Próximas aulas do mês". <!-- spec 010 FR-001, FR-002; código: agenda/page.tsx -->
   - **Visão diária/semanal: não implementado.** A Agenda só tem a visão mensal; a agenda da semana aparece na Home (Estória 11). <!-- decisão 7 em decisoes.md; spec 061 -->
2. **Filtros por Status, Turma ou Aluno na Agenda: não implementado.** A Agenda não tem filtros; os filtros estão na tela Aulas (Estória 4). <!-- decisão 7 em decisoes.md; spec 074; spec 010 FR-005 -->
3. Professora clica em uma data vazia para agendar uma nova aula (janela "Agendar aula neste dia"), ou em uma aula existente para ver seus detalhes e editá-la ou excluí-la na própria janela. <!-- spec 010 FR-003, FR-004; código: agenda/page.tsx -->
   - O agendamento rápido serve só para agendar: não tem seção de presença e o botão é sempre "Agendar aula"; a aula nasce "Agendada", mesmo com data passada. A chamada é feita nos detalhes da aula (Estória 8). <!-- spec 064 FR-001, FR-002 -->
   - O agendamento rápido também oferece "Repetir" (série semanal; Estória 4). <!-- spec 077 FR-001 -->

**Fluxo de Validação de Conflito:**

4. Ao cadastrar ou alterar uma aula — seja pelo formulário completo (Estória 4) ou pelo agendamento rápido feito diretamente ao clicar em uma data do calendário — o sistema verifica, com a mesma validação central, se o novo horário se sobrepõe a outra aula ativa e não cancelada da professora no mesmo dia. <!-- spec 005 FR-004; spec 010 FR-003 -->
5. Havendo sobreposição, o sistema impede a confirmação e avisa a professora sobre o conflito de horário, em qualquer um dos dois pontos de entrada.

## Diagrama de Classe do Contexto

[INSERIR DIAGRAMA DE CLASSE DO CONTEXTO]

Classes: Aula, Turma, Materia, Professor, Aluno, AlunoTurma, TipoTurma.

## Diagrama de ER do Contexto

[INSERIR DIAGRAMA ER DO CONTEXTO]

Tabelas: aula, turma, materias, professor, alunos, alunos_turma.

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Agenda (calendário mensal)]

[SUBSTITUIR POR PRINT ATUAL: Agendar aula (janela sobre o calendário)]
