using SPI.Domain.Entities;

namespace SPI.Domain.Repositories
{
    public interface IAlunoRepository
    {
        Task<Aluno?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);

        Task<Aluno?> ObterPorRaAsync(string ra, CancellationToken cancellationToken = default);

        Task<Aluno?> ObterPorIdAtivoAsync(int id, CancellationToken cancellationToken = default);

        Task<Aluno?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

        Task<List<Aluno>> ListarAsync(string? nome, string? ra, int? turmaId, bool? ativo, CancellationToken cancellationToken = default);

        Task<bool> ExisteCpfAsync(string cpf, int? ignorarId = null, CancellationToken cancellationToken = default);

        // Chama sp_cadastrar_aluno (29_email_login_unico_cadastro_atomico.sql): gera o RA (lock em ra_controle) e grava o aluno
        // COM o endereco e a matricula na turma numa unica transacao, com ROLLBACK em qualquer erro (specs/080). Nunca
        // reimplementar essa geracao em C#. Lanca ConflitoException quando o CPF ou o e-mail ja existem (indices unicos).
        Task<(int Id, string Ra)> CadastrarAsync(NovoAluno aluno, CancellationToken cancellationToken = default);

        Task VincularTurmaAsync(int alunoId, int turmaId, CancellationToken cancellationToken = default);

        // specs/096: frequencia = presencas confirmadas em aulas realizadas e nao excluidas (alunoId -> total).
        // Aluno sem nenhuma nao aparece.
        Task<Dictionary<int, int>> ContarPresencasValidasAsync(IReadOnlyCollection<int> alunoIds, CancellationToken cancellationToken = default);

        Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
    }
}
