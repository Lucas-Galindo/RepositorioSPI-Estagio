# Feature Specification: Correções de sessão e recuperação de senha

**Feature Branch**: `087-revisao-autenticacao`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa 007 (autenticação), 080 e 084.
**Input**: Card [IA] Autenticação em revisão; erros A1–A7 em `docs/relatorios/2026-11-26-revisao-autenticacao.md`.

## Clarifications

### Session 2026-11-26
- Q: A sessão deve expirar por falta de uso? → A: Não. Continua conectada enquanto a aba estiver aberta; pede login de novo após 7 dias sem uso, troca de senha ou saída.
- Q: O que o aluno vê ao fazer login? → A: O login é recusado com a mensagem de que o acesso do aluno ainda não está disponível.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Continuar trabalhando sem a sessão morrer (Priority: P1)

A professora usa o sistema por mais de 20 minutos e continua podendo consultar e salvar.

**Independent Test**: com o token de acesso vencido, abrir uma tela e salvar um cadastro sem fazer login de novo.

**Acceptance Scenarios**:
1. **Given** o token de acesso vencido e a sessão ainda renovável, **When** a professora faz qualquer ação, **Then** a ação funciona sem ela perceber.
2. **Given** a sessão que não pode mais ser renovada, **Then** ela volta para o login com o aviso de que a sessão expirou.
3. **Given** "Manter conectada" e duas abas, **Then** as duas continuam conectadas.
4. **Given** a professora parada por horas com a aba aberta, **Then** não há expiração por inatividade.

### User Story 2 - Token de renovação de uso único (Priority: P1)

**Acceptance Scenarios**:
1. **Given** o mesmo token enviado várias vezes ao mesmo tempo, **Then** só um pedido recebe uma sessão nova.

### User Story 3 - Recuperação de senha confiável (Priority: P2)

**Acceptance Scenarios**:
1. **Given** muitos pedidos de um endereço, **Then** só aquele endereço é limitado, com a mensagem de quanto aguardar.
2. **Given** um código novo pedido, **Then** os anteriores deixam de valer.
3. **Given** a senha trocada ou redefinida, **Then** nenhum código pendente continua valendo.

### User Story 4 - Acesso do aluno ainda não disponível (Priority: P2)

**Acceptance Scenarios**:
1. **Given** um aluno com e-mail (ou RA) e senha certos, **When** tenta entrar, **Then** vê "O acesso do aluno ainda nao esta disponivel." e nenhuma sessão é criada.
2. **Given** a senha errada, **Then** vê a mensagem comum de login inválido (não revela que é um aluno).
3. **Given** uma sessão de aluno criada antes, **Then** ela não é renovada.

### Edge Cases

- Várias chamadas vencendo ao mesmo tempo renovam uma vez só.
- Falha de rede na renovação não apaga a sessão salva.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: O sistema MUST renovar o acesso automaticamente quando ele vencer e repetir a ação, uma única vez.
- **FR-002**: Sem renovação possível, MUST levar ao login com aviso.
- **FR-003**: Abas com "Manter conectada" MUST compartilhar o token mais recente; uma recusa MUST NOT apagar um token mais novo gravado por outra aba.
- **FR-004**: Um token de renovação MUST gerar no máximo uma sessão, mesmo com pedidos simultâneos.
- **FR-005**: O limite do "esqueci a senha" MUST ser por endereço e a recusa MUST dizer quanto aguardar.
- **FR-006**: Pedir um código, redefinir ou trocar a senha MUST invalidar os códigos anteriores.
- **FR-007**: Login de aluno com credenciais certas MUST ser recusado com a mensagem de acesso indisponível, sem emitir sessão; sessões de aluno MUST NOT ser renovadas. Altera o comportamento da spec 007; o cadastro continua guardando e-mail e senha.
- **FR-008 (MUST NOT)**: MUST NOT guardar token de acesso no armazenamento do navegador, registrar tokens ou senhas em log, apagar registros de token, mudar prazos de validade nem o limite de tentativas de login.

## Success Criteria *(mandatory)*

### Measurable Outcomes
- **SC-001**: Nenhuma ação falha por token vencido enquanto a sessão for renovável.
- **SC-002**: `AuthRevisaoTests` e as baterias de autenticação passam.

## Assumptions
- Os prazos atuais (15 minutos de acesso, 7 dias de renovação) continuam.
