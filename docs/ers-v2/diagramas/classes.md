# Diagrama de Classes (extraído do código)

<!-- Gerado em 2026-12-08 a partir das entidades de src/SPI.Domain/Entities e dos enumeradores de src/SPI.Domain/Enums. Fase 5: o diagrama único com todos os atributos foi dividido em uma visão geral (só classes e relações) e um diagrama por módulo, os mesmos módulos do ER, para ficar legível na página. -->

O domínio tem **23 classes** e 4 enumeradores (ModalidadeCobranca, PerfilUsuario, TipoNotificacao e TipoTurma). As classes não têm regras de negócio: as regras ficam nos serviços da aplicação (por exemplo, `RegraCobrancaPresenca` e `RegraChamada`). Os enumeradores aparecem nos diagramas por módulo, junto das classes que os usam. A relação Notificação → Professor existe no banco (chave estrangeira), mas a entidade não tem propriedade de navegação para Professor; por isso não aparece nos diagramas de classes.

## Visão geral (classes e relações)

```mermaid
classDiagram
    direction LR
    class Lembrete
    class RaControle
    class Admin
    class CategoriaReceita
    class Professor
    class CategoriaDespesa
    class Materia
    class PagamentoAula
    class EnvioLembretePagamento
    class Turma
    class Pagamento
    class RegraLembretePagamento
    class AlunoTurma
    class ExclusaoProfessorToken
    class SenhaResetToken
    class AulaAluno
    class Notificacao
    class Aluno
    class FormaPagamento
    class RefreshToken
    class ContaPagar
    class Aula
    class VinculoCobranca
    Aluno "1" --> "0..*" AlunoTurma
    Aluno "1" --> "0..*" Pagamento
    Aluno "1" --> "0..*" AulaAluno
    Aluno "1" --> "0..*" VinculoCobranca
    Turma "1" --> "0..*" AlunoTurma
    Materia "1" --> "0..*" Aula
    Professor "1" --> "0..*" Aula
    Turma "0..1" --> "0..*" Aula
    Aula "1" --> "0..*" PagamentoAula
    Aula "1" --> "0..*" AulaAluno
    VinculoCobranca "0..1" --> "0..*" AulaAluno
    CategoriaDespesa "1" --> "0..*" ContaPagar
    CategoriaReceita "0..1" --> "0..*" Pagamento
    FormaPagamento "0..1" --> "0..*" ContaPagar
    Aluno "1" --> "0..*" EnvioLembretePagamento
    Admin "1" --> "0..*" ExclusaoProfessorToken
    Professor "1" --> "0..*" ExclusaoProfessorToken
    FormaPagamento "0..1" --> "0..*" Pagamento
    Turma "1" --> "0..*" Lembrete
    Aula "0..1" --> "0..*" Notificacao
    Aluno "0..1" --> "0..*" Notificacao
    VinculoCobranca "0..1" --> "0..*" Pagamento
    Pagamento "1" --> "0..*" PagamentoAula
    Professor "1" --> "0..*" Turma
    Professor "1" --> "0..*" SenhaResetToken
    Materia "0..1" --> "0..*" Turma
    Turma "0..1" --> "0..*" VinculoCobranca
```

## Acesso e segurança

```mermaid
classDiagram
    class Admin {
        +int Id
        +string Nome
        +string Email
        +string Senha
        +bool Ativo
    }
    class Professor {
        +int Id
        +string Nome
        +string Cpf
        +string Email
        +string Senha
        +string? Telefone
        +bool Ativo
    }
    class ExclusaoProfessorToken {
        +long Id
        +int AdminId
        +int ProfessorId
        +string TokenHash
        +DateTime CriadoEm
        +DateTime ExpiraEm
        +bool Usado
    }
    class SenhaResetToken {
        +long Id
        +int ProfessorId
        +string TokenHash
        +DateTime CriadoEm
        +DateTime ExpiraEm
        +bool Usado
    }
    class RefreshToken {
        +long Id
        +int UsuarioId
        +PerfilUsuario Perfil
        +string TokenHash
        +DateTime CriadoEm
        +DateTime ExpiraEm
        +DateTime? RevogadoEm
        +string? SubstituidoPorTokenHash
        +string? IpCriacao
        +string? UserAgent
    }
    class PerfilUsuario {
        <<enumeration>>
        Professor
        Aluno
        Admin
    }
    Admin "1" --> "0..*" ExclusaoProfessorToken
    Professor "1" --> "0..*" ExclusaoProfessorToken
    Professor "1" --> "0..*" SenhaResetToken
```

## Cadastros e aulas

```mermaid
classDiagram
    class Professor {
        +int Id
        +string Nome
        +string Cpf
        +string Email
        +string Senha
        +string? Telefone
        +bool Ativo
    }
    class Aluno {
        +int Id
        +string Ra
        +string Nome
        +string? Cpf
        +string? TelefoneAluno
        +string? TelefoneResponsavel
        +string? Email
        +string? Senha
        +string? EmailResponsavel
        +decimal ValorAula
        +int Frequencia
        +bool Ativo
        +string? Cep
        +string? Rua
        +string? Numero
        +string? Complemento
        +string? Bairro
        +string? Cidade
        +string? Estado
        +bool ResponsavelMesmoEndereco
        +string? ResponsavelCep
        +string? ResponsavelRua
        +string? ResponsavelNumero
        +string? ResponsavelComplemento
        +string? ResponsavelBairro
        +string? ResponsavelCidade
        +string? ResponsavelEstado
    }
    class Materia {
        +int Id
        +string Nome
        +string? Descricao
        +string? Nivel
        +bool Ativo
    }
    class Turma {
        +int Id
        +int ProfessorId
        +string Nome
        +bool Ativo
        +TipoTurma Tipo
        +DateOnly? DataInicio
        +DateOnly? DataFim
        +int? MateriaId
    }
    class AlunoTurma {
        +int AlunoId
        +int TurmaId
    }
    class Aula {
        +int Id
        +string? Descricao
        +int MateriaId
        +int ProfessorId
        +int? TurmaId
        +DateOnly DataInicio
        +TimeOnly HoraInicio
        +TimeOnly HoraFim
        +string Status
        +bool Ativo
        +DateTime? FrequenciaRegistradaEm
    }
    class AulaAluno {
        +int AulaId
        +int AlunoId
        +bool? Presente
        +string? MotivoNaoRegistro
        +int? VinculoCobrancaId
        +bool Reposicao
    }
    class Lembrete {
        +int Id
        +int TurmaId
        +string Status
        +DateTime HoraProgramada
        +string Destinatarios
        +string Canal
        +int AntecedenciaHora
        +bool Ativo
        +string? DestinatariosTentados
        +int EnviosComSucesso
    }
    class RaControle {
        +int Ano
        +byte Semestre
        +int UltimoSequencial
    }
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" AlunoTurma
    Aluno "1" --> "0..*" AulaAluno
    Turma "1" --> "0..*" AlunoTurma
    Materia "1" --> "0..*" Aula
    Professor "1" --> "0..*" Aula
    Turma "0..1" --> "0..*" Aula
    Aula "1" --> "0..*" AulaAluno
    Turma "1" --> "0..*" Lembrete
    Professor "1" --> "0..*" Turma
    Materia "0..1" --> "0..*" Turma
```

## Financeiro e cobrança

```mermaid
classDiagram
    class Aluno {
        +int Id
        +string Ra
        +string Nome
        +string? Cpf
        +string? TelefoneAluno
        +string? TelefoneResponsavel
        +string? Email
        +string? Senha
        +string? EmailResponsavel
        +decimal ValorAula
        +int Frequencia
        +bool Ativo
        +string? Cep
        +string? Rua
        +string? Numero
        +string? Complemento
        +string? Bairro
        +string? Cidade
        +string? Estado
        +bool ResponsavelMesmoEndereco
        +string? ResponsavelCep
        +string? ResponsavelRua
        +string? ResponsavelNumero
        +string? ResponsavelComplemento
        +string? ResponsavelBairro
        +string? ResponsavelCidade
        +string? ResponsavelEstado
    }
    class Aula {
        +int Id
        +string? Descricao
        +int MateriaId
        +int ProfessorId
        +int? TurmaId
        +DateOnly DataInicio
        +TimeOnly HoraInicio
        +TimeOnly HoraFim
        +string Status
        +bool Ativo
        +DateTime? FrequenciaRegistradaEm
    }
    class VinculoCobranca {
        +int Id
        +int AlunoId
        +int? TurmaId
        +ModalidadeCobranca Modalidade
        +decimal Valor
        +int? AulasIncluidas
        +int? SaldoAulas
        +int? TotalAulasPacote
        +DateOnly? DataInicio
        +DateOnly? DataFim
        +bool Ativo
        +DateTime? SaidaRegistradaEm
    }
    class Turma {
        +int Id
        +int ProfessorId
        +string Nome
        +bool Ativo
        +TipoTurma Tipo
        +DateOnly? DataInicio
        +DateOnly? DataFim
        +int? MateriaId
    }
    class AulaAluno {
        +int AulaId
        +int AlunoId
        +bool? Presente
        +string? MotivoNaoRegistro
        +int? VinculoCobrancaId
        +bool Reposicao
    }
    class Pagamento {
        +int Id
        +int AlunoId
        +string? Descricao
        +int? FormaPagamentoId
        +int? CategoriaReceitaId
        +DateOnly DataVencimento
        +DateOnly? DataPagamento
        +DateOnly? Competencia
        +decimal ValorFinal
        +string Status
        +string? Observacoes
        +byte[]? ArquivoConteudo
        +string? ArquivoNomeOriginal
        +string? ArquivoTipoMime
        +int? ArquivoTamanhoBytes
        +DateTime? ArquivoDataUpload
        +int? VinculoCobrancaId
        +bool LembreteVencimentoEnviado
    }
    class PagamentoAula {
        +int PagamentoId
        +int AulaId
    }
    class FormaPagamento {
        +int Id
        +string Forma
        +string? Descricao
        +bool Ativo
    }
    class CategoriaReceita {
        +int Id
        +string Nome
        +bool Ativo
    }
    class ContaPagar {
        +int Id
        +string Descricao
        +int CategoriaDespesaId
        +string? Favorecido
        +decimal Valor
        +DateOnly? Competencia
        +DateOnly DataVencimento
        +DateOnly? DataPagamento
        +int? FormaPagamentoId
        +string Status
        +string? Observacoes
        +byte[]? ArquivoConteudo
        +string? ArquivoNomeOriginal
        +string? ArquivoTipoMime
        +int? ArquivoTamanhoBytes
        +DateTime? ArquivoDataUpload
    }
    class CategoriaDespesa {
        +int Id
        +string Nome
        +bool Ativo
    }
    class ModalidadeCobranca {
        <<enumeration>>
        Avulsa
        Mensalidade
        Pacote
        Semestral
        Anual
    }
    class TipoTurma {
        <<enumeration>>
        Mensalidade
        Pacote
    }
    Aluno "1" --> "0..*" Pagamento
    Aluno "1" --> "0..*" AulaAluno
    Aluno "1" --> "0..*" VinculoCobranca
    Turma "0..1" --> "0..*" Aula
    Aula "1" --> "0..*" PagamentoAula
    Aula "1" --> "0..*" AulaAluno
    VinculoCobranca "0..1" --> "0..*" AulaAluno
    CategoriaDespesa "1" --> "0..*" ContaPagar
    CategoriaReceita "0..1" --> "0..*" Pagamento
    FormaPagamento "0..1" --> "0..*" ContaPagar
    FormaPagamento "0..1" --> "0..*" Pagamento
    VinculoCobranca "0..1" --> "0..*" Pagamento
    Pagamento "1" --> "0..*" PagamentoAula
    Turma "0..1" --> "0..*" VinculoCobranca
```

## Notificações e lembretes de pagamento

```mermaid
classDiagram
    class Professor {
        +int Id
        +string Nome
        +string Cpf
        +string Email
        +string Senha
        +string? Telefone
        +bool Ativo
    }
    class Aluno {
        +int Id
        +string Ra
        +string Nome
        +string? Cpf
        +string? TelefoneAluno
        +string? TelefoneResponsavel
        +string? Email
        +string? Senha
        +string? EmailResponsavel
        +decimal ValorAula
        +int Frequencia
        +bool Ativo
        +string? Cep
        +string? Rua
        +string? Numero
        +string? Complemento
        +string? Bairro
        +string? Cidade
        +string? Estado
        +bool ResponsavelMesmoEndereco
        +string? ResponsavelCep
        +string? ResponsavelRua
        +string? ResponsavelNumero
        +string? ResponsavelComplemento
        +string? ResponsavelBairro
        +string? ResponsavelCidade
        +string? ResponsavelEstado
    }
    class Aula {
        +int Id
        +string? Descricao
        +int MateriaId
        +int ProfessorId
        +int? TurmaId
        +DateOnly DataInicio
        +TimeOnly HoraInicio
        +TimeOnly HoraFim
        +string Status
        +bool Ativo
        +DateTime? FrequenciaRegistradaEm
    }
    class Notificacao {
        +int Id
        +int ProfessorId
        +TipoNotificacao Tipo
        +int? AulaId
        +int? AlunoId
        +DateTime CriadaEm
        +DateTime? LidaEm
        +DateTime? ResolvidaEm
    }
    class RegraLembretePagamento {
        +int Id
        +bool Ativo
        +int DiaSemana
        +TimeOnly Hora
    }
    class EnvioLembretePagamento {
        +int Id
        +int AlunoId
        +DateOnly DataEnvio
        +DateTime TentadoEm
        +string Destinatarios
        +string Resultado
        +int Tentativas
        +string? Detalhe
    }
    class TipoNotificacao {
        <<enumeration>>
        AulaPendente
        AulaFutura
        PagamentoPendente
        RenovacaoPlano
    }
    Professor "1" --> "0..*" Aula
    Aluno "1" --> "0..*" EnvioLembretePagamento
    Aula "0..1" --> "0..*" Notificacao
    Aluno "0..1" --> "0..*" Notificacao
```
