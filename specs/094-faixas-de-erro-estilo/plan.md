# Implementation Plan: Faixas de erro visíveis nas telas internas

**Spec**: [spec.md](spec.md) | **Date**: 2026-12-03

## Causa
`.err-banner` só é estilizada em `styles/login.css`, sob `.spi-login`. As telas internas (dentro de `.app`) usam a mesma classe e ficam sem estilo.

## Design
Uma regra em `styles/dashboard.css`, escopada em `.app .err-banner.show`, com os mesmos valores da do login e os tokens `--c-danger-tint` / `--c-danger-text`; ícone sem encolher e texto que quebra linha. O escopo `.app` não alcança o login. As cores definidas no próprio elemento (aviso de comprovante) continuam vencendo.

Todas as faixas internas ficam dentro de `.app`; o único portal para fora dele (calendário) não usa a classe.

**Constitution Check**: só apresentação; sem regra de negócio, banco ou dado. Sem violações.

**Pesquisa**: rejeitado mover a regra do login para um arquivo comum (mexeria na tela que já está certa) e trocar o markup por um componente novo (23 usos, sem ganho para a correção).
