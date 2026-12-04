using System.Data;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using SPI.Domain.Entities;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;
using SPI.Infrastructure.Persistence;

namespace SPI.Infrastructure.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly SpiDbContext _dbContext;

        public AlunoRepository(SpiDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Aluno?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default) =>
            _dbContext.Alunos.FirstOrDefaultAsync(a => a.Email == email, cancellationToken);

        public Task<Aluno?> ObterPorRaAsync(string ra, CancellationToken cancellationToken = default) =>
            _dbContext.Alunos.FirstOrDefaultAsync(a => a.Ra == ra, cancellationToken);

        public Task<Aluno?> ObterPorIdAtivoAsync(int id, CancellationToken cancellationToken = default) =>
            _dbContext.Alunos.FirstOrDefaultAsync(a => a.Id == id && a.Ativo, cancellationToken);

        public Task<Aluno?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
            _dbContext.Alunos.Include(a => a.AlunosTurma).ThenInclude(at => at.Turma).FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task<List<Aluno>> ListarAsync(string? nome, string? ra, int? turmaId, bool? ativo, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Alunos.Include(a => a.AlunosTurma).ThenInclude(at => at.Turma).AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                query = query.Where(a => a.Nome.Contains(nome));
            }

            if (!string.IsNullOrWhiteSpace(ra))
            {
                query = query.Where(a => a.Ra.Contains(ra));
            }

            if (turmaId.HasValue)
            {
                query = query.Where(a => a.AlunosTurma.Any(at => at.TurmaId == turmaId.Value));
            }

            if (ativo.HasValue)
            {
                query = query.Where(a => a.Ativo == ativo.Value);
            }

            return await query.OrderBy(a => a.Nome).ToListAsync(cancellationToken);
        }

        public Task<bool> ExisteCpfAsync(string cpf, int? ignorarId = null, CancellationToken cancellationToken = default) =>
            // specs/086: recebe so digitos; tira a pontuacao do gravado para reconhecer os cadastros antigos.
            _dbContext.Alunos.AnyAsync(a => a.Cpf != null && a.Cpf.Replace(".", "").Replace("-", "") == cpf && (ignorarId == null || a.Id != ignorarId), cancellationToken);

        // Cadastro pela procedure sp_cadastrar_aluno (database/04_procedures.sql), que gera o RA
        // (ano + semestre + sequencial) numa transacao propria, sem repetir mesmo com chamadas
        // simultaneas -- por isso nao e um simples Add do EF. Usa a conexao do DbContext e so a
        // abre (e fecha) se ela ainda estiver fechada.
        public async Task<(int Id, string Ra)> CadastrarAsync(NovoAluno aluno, CancellationToken cancellationToken = default)
        {
            var connection = (MySqlConnection)_dbContext.Database.GetDbConnection();
            var precisaAbrir = connection.State != ConnectionState.Open;
            if (precisaAbrir)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                await using var command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_cadastrar_aluno";

                object? Valor(object? v) => v ?? DBNull.Value;
                command.Parameters.Add(new MySqlParameter("p_nome", aluno.Nome));
                command.Parameters.Add(new MySqlParameter("p_cpf", Valor(aluno.Cpf)));
                command.Parameters.Add(new MySqlParameter("p_telefone_aluno", Valor(aluno.TelefoneAluno)));
                command.Parameters.Add(new MySqlParameter("p_telefone_responsavel", Valor(aluno.TelefoneResponsavel)));
                command.Parameters.Add(new MySqlParameter("p_email", Valor(aluno.Email)));
                command.Parameters.Add(new MySqlParameter("p_senha", Valor(aluno.SenhaHash)));
                command.Parameters.Add(new MySqlParameter("p_email_responsavel", Valor(aluno.EmailResponsavel)));
                command.Parameters.Add(new MySqlParameter("p_valor_aula", aluno.ValorAula));
                command.Parameters.Add(new MySqlParameter("p_cep", Valor(aluno.Cep)));
                command.Parameters.Add(new MySqlParameter("p_rua", Valor(aluno.Rua)));
                command.Parameters.Add(new MySqlParameter("p_numero", Valor(aluno.Numero)));
                command.Parameters.Add(new MySqlParameter("p_complemento", Valor(aluno.Complemento)));
                command.Parameters.Add(new MySqlParameter("p_bairro", Valor(aluno.Bairro)));
                command.Parameters.Add(new MySqlParameter("p_cidade", Valor(aluno.Cidade)));
                command.Parameters.Add(new MySqlParameter("p_estado", Valor(aluno.Estado)));
                command.Parameters.Add(new MySqlParameter("p_responsavel_mesmo_endereco", aluno.ResponsavelMesmoEndereco));
                command.Parameters.Add(new MySqlParameter("p_responsavel_cep", Valor(aluno.ResponsavelCep)));
                command.Parameters.Add(new MySqlParameter("p_responsavel_rua", Valor(aluno.ResponsavelRua)));
                command.Parameters.Add(new MySqlParameter("p_responsavel_numero", Valor(aluno.ResponsavelNumero)));
                command.Parameters.Add(new MySqlParameter("p_responsavel_complemento", Valor(aluno.ResponsavelComplemento)));
                command.Parameters.Add(new MySqlParameter("p_responsavel_bairro", Valor(aluno.ResponsavelBairro)));
                command.Parameters.Add(new MySqlParameter("p_responsavel_cidade", Valor(aluno.ResponsavelCidade)));
                command.Parameters.Add(new MySqlParameter("p_responsavel_estado", Valor(aluno.ResponsavelEstado)));
                command.Parameters.Add(new MySqlParameter("p_turma_id", Valor(aluno.TurmaId)));

                var idParametro = new MySqlParameter("p_novo_id", MySqlDbType.Int32) { Direction = ParameterDirection.Output };
                var raParametro = new MySqlParameter("p_novo_ra", MySqlDbType.VarChar, 20) { Direction = ParameterDirection.Output };
                command.Parameters.Add(idParametro);
                command.Parameters.Add(raParametro);

                try
                {
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
                catch (MySqlException excecao) when (excecao.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
                {
                    // Corrida entre dois cadastros: a checagem da aplicacao passou nos dois e o indice unico barrou o segundo.
                    throw new ConflitoException(excecao.Message.Contains("uq_alunos_cpf", StringComparison.OrdinalIgnoreCase)
                        ? "Ja existe um aluno com este CPF."
                        : "Ja existe um acesso com este e-mail.");
                }

                return ((int)idParametro.Value!, (string)raParametro.Value!);
            }
            finally
            {
                if (precisaAbrir)
                {
                    await connection.CloseAsync();
                }
            }
        }

        public async Task VincularTurmaAsync(int alunoId, int turmaId, CancellationToken cancellationToken = default) =>
            await _dbContext.AlunosTurma.AddAsync(new AlunoTurma { AlunoId = alunoId, TurmaId = turmaId }, cancellationToken);

        public Task<Dictionary<int, int>> ContarPresencasValidasAsync(IReadOnlyCollection<int> alunoIds, CancellationToken cancellationToken = default) =>
            _dbContext.AulaAlunos
                .Where(aa => alunoIds.Contains(aa.AlunoId) && aa.Presente == true && aa.Aula.Ativo && aa.Aula.Status == "Realizada")
                .GroupBy(aa => aa.AlunoId)
                .Select(g => new { AlunoId = g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.AlunoId, x => x.Total, cancellationToken);

        public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
            _dbContext.SaveChangesAsync(cancellationToken);
    }
}
