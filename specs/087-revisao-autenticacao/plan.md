# Implementation Plan: Correções de sessão e recuperação de senha

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-26

## Constitution Check
- I: nenhum registro é apagado (códigos são marcados como usados; tokens, revogados).
- II: regras no backend; o frontend só renova e exibe.
- IV: continua token de acesso curto + renovação rotativa, agora de uso único de fato; o token de acesso não vai para o armazenamento do navegador.
- V: muda o login do aluno descrito na spec 007 (FR-007 registra).

## Design (ver research.md)
- **Uso único**: `IRefreshTokenRepository.TentarRevogarAsync(id)` revoga só se ainda não revogado (um `UPDATE` condicional); `AutenticacaoService.RefreshAsync` só emite o novo se conseguir revogar.
- **Aluno**: `AcessoIndisponivelException`; `LoginAsync` lança depois de validar a senha; `RefreshAsync` recusa perfil Aluno; o controller responde 403 e devolve a reserva do limitador.
- **Códigos**: `ISenhaResetTokenRepository.InvalidarPendentesAsync(professorId)`, chamado ao pedir código, redefinir e trocar a senha.
- **Esqueci a senha**: limitador particionado pelo endereço, com mensagem e `Retry-After` na recusa.
- **Frontend**: `lib/api/sessaoAtiva.ts` guarda os tokens vigentes fora do estado do React (renovar não recarrega as telas nem apaga o que está sendo digitado); `lib/api/client.ts` renova ao receber 401 e repete uma vez; renovação única (também entre abas, com `navigator.locks`); sem renovação, `AuthContext` encerra e o login avisa.

## Fora de escopo
Expiração por inatividade; portal do aluno; mudar prazos; detecção de reuso com revogação em cascata.
