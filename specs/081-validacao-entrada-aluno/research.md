# Research: spec 081

| # | Decisão | Motivo | Alternativas |
|---|---|---|---|
| R1 | `Cascade(Stop)` nas regras de senha e e-mail do validador do aluno | a causa do 500 foi o `Must` rodando com `null` após `NotEmpty` falhar | checar null em cada `Must` (repetitivo) |
| R2 | `.When(...)` com `ApplyConditionTo.CurrentValidator` no `Matches` do CEP | `When` ao fim da cadeia condiciona também o `NotEmpty`; por isso "" passava | separar em duas regras |
| R3 | Telefone: dígitos, espaço, `+ - ( )`, sem mínimo de dígitos | o frontend é texto livre; formato exato quebraria cadastros reais | exigir 10/11 dígitos (rejeitado: decisão de negócio e risco de recusar números válidos) |
| R4 | Estado: 2 letras | o campo do frontend já limita a 2 e o ViaCEP devolve UF | lista de UFs (excessivo) |
| R5 | Limites = colunas do banco | o 500 vem da coluna menor | limites arbitrários |
| R6 | Sem mudança de banco/frontend | o backend é a fonte da verdade (Princípio) | maxLength no frontend (cosmético, fora de escopo) |
