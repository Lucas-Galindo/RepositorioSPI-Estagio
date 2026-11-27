# Implementation Plan: Editar aluno adulto sem exigir responsável

**Spec**: [spec.md](spec.md) | **Date**: 2026-11-27

Só `frontend/components/alunos/AlunoForm.tsx`, no valor inicial de "é menor de idade": os campos `responsavelCep/Rua/Numero/Complemento/Bairro/Cidade/Estado` só contam quando `responsavelMesmoEndereco` é falso. Telefone e e-mail continuam contando.

**Constitution Check**: II: é dedução de exibição que já existia na tela, não regra de negócio nova. Sem banco. Sem violações.

**Pesquisa**: (a) parar de espelhar o endereço na API: muda o contrato e a tela de detalhes, rejeitada; (b) gravar o indicador no banco: correção definitiva, mas migração e pergunta sobre os alunos antigos, fora desta spec; (c) ajustar a dedução: menor mudança que resolve, escolhida.
