namespace SPI.Domain.Repositories
{
    // specs/080: tudo o que o cadastro de aluno grava, numa unica chamada atomica (sp_cadastrar_aluno): dados basicos, endereco
    // (do aluno e do responsavel) e a matricula na turma. Sem entidade do EF: so dados.
    public record NovoAluno(
        string Nome,
        string? Cpf,
        string? TelefoneAluno,
        string? TelefoneResponsavel,
        string? Email,
        string? SenhaHash,
        string? EmailResponsavel,
        decimal ValorAula,
        string? Cep,
        string? Rua,
        string? Numero,
        string? Complemento,
        string? Bairro,
        string? Cidade,
        string? Estado,
        bool ResponsavelMesmoEndereco,
        string? ResponsavelCep,
        string? ResponsavelRua,
        string? ResponsavelNumero,
        string? ResponsavelComplemento,
        string? ResponsavelBairro,
        string? ResponsavelCidade,
        string? ResponsavelEstado,
        int? TurmaId);
}
