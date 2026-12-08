# Decisões da ERS v2.0

Registro das decisões tomadas sobre o rastreio (`rastreio.md`, seção 6). A coluna **Quem decidiu** separa o que o usuário respondeu explicitamente do que foi adotado por sugestão do redator, a pedido do usuário ("Siga as suas sugestões... com estas respostas").

| # | Assunto | Decisão | Quem decidiu |
|---|---|---|---|
| 1 | Estrutura dos arquivos | Aceitos os 3 arquivos extras: `90-projeto-de-software.md`, `95-procedimentos-de-instalacao.md`, `99-referencias.md`; capítulo 1, lista 2.1 e 2.2 em `00-capa-e-introducao.md`. | Usuário |
| 2 | Estórias 12, 13, 16 e 18 (só API) | Mantidas, com situação **"API implementada, sem tela"**. | Usuário |
| 3 | Exportação PDF/CSV/Excel (Estórias 12 a 18) | Mantida como requisito **"não implementado"**. | Usuário |
| 4 | Login do aluno (Estórias 2 e 7) | Mantido como requisito **adiado** (hoje o login do aluno é recusado, spec 087). | Usuário |
| 5 | Matéria principal do aluno (Estória 2) | Mantida como **"não implementado"** (o campo não existe no código). | Usuário |
| 6 | Busca de alunos por matéria (Estória 2) | O código prevalece: registrada como **"não implementado"**; a divergência da spec 003 (FR-005) fica anotada. | Sugestão adotada |
| 7 | Agenda: visão diária/semanal e filtros (Estória 10) | Mantidos como **"não implementado"**, no mesmo critério da decisão 5. | Sugestão adotada |
| 8 | Expiração por inatividade (Estória 7, passo 6) | **Removida** na v2.0: a spec 087 decidiu não expirar a sessão por inatividade. | Sugestão adotada |
| 9 | Títulos das estórias | Valem os títulos do corpo (seção 2.3); a lista 2.1 é corrigida para coincidir. | Sugestão adotada |
| 10 | Situação e Parecer do Orientador (2.1) | "Situação" preenchida; "Parecer do Orientador" fica em branco. | Sugestão adotada |
| 11 | Capa | Título **"MANUAL DO SISTEMA"**, como na v1.4, com a versão 2.0 e a natureza do documento (ERS) em linha discreta; 12/2026. (Revisto: a sugestão inicial era o título "ESPECIFICAÇÃO DE REQUISITOS DE SOFTWARE (ERS)".) | Usuário (padrão visual da v1.4) |
| 12 | Assinaturas | A folha de assinaturas eletrônicas da v1.4 (página 54) não é copiada. | Sugestão adotada |
| 13 | Estórias novas | Aceitas cerca de 12 estórias novas, numeradas a partir da 20, no agrupamento proposto no rastreio. | Usuário |

## Regras de trabalho

- **OCR:** onde o texto copiado do PDF parecer ter erro de leitura, marcar `[CONFERIR OCR]` em vez de corrigir por palpite.
- **Fatos:** só entra como fato o que está em spec ou no código; o resto vira `[A CONFIRMAR: <dúvida>]`.
- **Protótipos:** trocados por `[SUBSTITUIR POR PRINT ATUAL: <nome da tela>]`.
- **Origem das mudanças:** comentário HTML `<!-- spec NNN -->` ao lado do texto alterado.
- **PDF assinado** (`docs/ers/ERS - PROFESSORAS INDEPENDENTES_v1.4.pdf`): não alterar, mover nem apagar (hash conferido antes e depois).
