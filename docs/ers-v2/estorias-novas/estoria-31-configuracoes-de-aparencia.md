# Estória 31: Configurar a Aparência do Sistema

<!-- Estória nova (não existia na ERS v1.4). Fase 3: escrita com base nas specs e no código. Fonte principal: specs 051, 057, 069, 070, 092; configuracoes/page.tsx; DateInput.tsx -->

**Classificação:** Básica · **Complexidade de Implementação:** BAIXA [A CONFIRMAR: complexidade proposta pelo redator; a definir pelos autores] · **Situação:** implementada

COMO usuária do sistema, quero escolher o tema claro ou escuro, um modo de cores para daltonismo e uma cor de destaque, e preencher datas com um calendário próprio, para usar o sistema com conforto e boa legibilidade.

## Especificação do Requisito

1. Na tela Configurações, a usuária escolhe o **Tema** (claro ou escuro), o **Modo de cores** (padrão ou os modos para diferentes tipos de daltonismo) e a **Cor de destaque**. A preferência fica guardada no navegador e vale entre sessões. <!-- código: configuracoes/page.tsx; specs 051, 057 -->
2. A cor de destaque é escolhida só entre amostras nomeadas da paleta oficial; enquanto um modo de daltonismo está ativo, a escolha fica desabilitada. Não há seletor de cor livre nem o modo "Personalizado" (que a spec 051 criou e a spec 057 retirou); uma preferência antiga fora da paleta é migrada para a amostra mais próxima. <!-- spec 057 FR-005 a FR-010; substitui a spec 051 -->
3. Toda cor de texto vem de um token do tema, e todo par texto e fundo tem contraste mínimo de 4,5:1 em todas as combinações de modo; a paleta oficial fica num único lugar. <!-- spec 057 FR-001 a FR-004 -->
4. Os campos de data do sistema usam o calendário próprio do sistema, com o mesmo comportamento em todas as telas, e recusam datas inexistentes. <!-- specs 069, 070, 092; código: DateInput.tsx, Calendario.tsx -->
5. As preferências são locais da interface: não são gravadas no servidor. <!-- spec 051 FR-008 -->

## Diagrama de Classe do Contexto

<!-- Atributos das entidades do código (src/SPI.Domain/Entities). Será substituído pelo diagrama real na Fase 4 (diagramas/classes.md). -->

```text
(Sem classes de domínio: as preferências ficam no navegador.)

Preferências: tema (claro ou escuro), modo de cores, cor de destaque
```

## Diagrama de ER do Contexto

<!-- Transcrição dos atributos das entidades; o ER real, extraído do MySQL, vem na Fase 4 (diagramas/er.md). -->

```text
(Sem tabelas: nada é gravado no banco.)
```

## Detalhamento com protótipo (se Interface de Usuário)

[SUBSTITUIR POR PRINT ATUAL: Configurações (tema, modo de cores e cor de destaque)]

[SUBSTITUIR POR PRINT ATUAL: Campo de data com o calendário do sistema]
