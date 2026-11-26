# Feature Specification: Limite de tentativas de login

**Feature Branch**: `084-limite-tentativas-login`
**Created**: 2026-11-26
**Status**: Draft
**Specs relacionadas**: complementa spec 007 (autenticação).
**Input**: Card de Backlog "Segurança: limitar tentativas de login com senha errada (hoje ilimitadas)".

## User Scenarios & Testing

### User Story 1 - Adivinhar senha deixa de ser possível à vontade (Priority: P1)

Depois de várias senhas erradas, novas tentativas são recusadas por um tempo, sem revelar se o usuário existe.

**Acceptance Scenarios**:
1. **Given** 5 senhas erradas para o mesmo login a partir do mesmo endereço, **When** tenta de novo (mesmo com a senha certa), **Then** 429 com o tempo de espera.
2. **Given** o bloqueio, **When** passam 15 minutos, **Then** o login volta a funcionar.
3. **Given** menos de 5 erros e depois a senha certa, **Then** entra e o contador zera.
4. **Given** um terceiro errando a senha da professora, **Then** a professora, de outro endereço, continua entrando.

## Requirements
- **FR-001**: MUST recusar com 429 (e cabeçalho de espera) depois de 5 falhas em 15 minutos para o mesmo par login + endereço; o bloqueio dura 15 minutos e expira sozinho.
- **FR-002**: MUST limitar também o endereço (30 falhas em 15 minutos), contra tentativas em muitos logins.
- **FR-003**: Variações do mesmo login (maiúsculas, acentos, espaços) MUST contar juntas; pedidos simultâneos MUST NOT passar do limite.
- **FR-004**: A resposta MUST ser a mesma para usuário existente e inexistente.
- **FR-005**: Os números MUST ser configuráveis.
- **FR-006 (MUST NOT)**: MUST NOT bloquear a conta no banco, mudar refresh, logout, recuperação de senha, a autenticação em si, o banco ou o frontend; um terceiro MUST NOT conseguir travar o acesso de outra pessoa a partir de outro endereço.

## Success Criteria
- **SC-001**: `Muitas_senhas_erradas_seguidas_deveriam_ser_limitadas` passa.
- **SC-002**: As baterias de autenticação passam e `dotnet test` fica verde.

## Assumptions
- Números (5, 30, 15 min) escolhidos nesta spec, como o card pediu; ajustáveis em `Seguranca:Login`.
- Contagem em memória: reiniciar a API zera; vale para uma única instância.
- Atrás de um proxy reverso todos os pedidos chegam com o mesmo endereço: a produção precisa repassar o endereço real (ForwardedHeaders), senão o limite por endereço vale para todos juntos.
- Tentativas distribuídas por muitos endereços ganham 5 por endereço (limitação aceita para não permitir travamento por terceiros).

## Fora de escopo
CAPTCHA, aviso por e-mail, bloqueio permanente, tela própria.
