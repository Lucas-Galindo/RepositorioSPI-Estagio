using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;

namespace SPI.Application.Common
{
    // specs/080: o e-mail e o LOGIN do aluno, da Professora e do Admin, e o login descobre o dono procurando na ordem
    // Professora -> Aluno -> Admin. Dois acessos com o mesmo e-mail disputariam o login (um aluno chegou a tomar o login do
    // Admin), entao nenhum e-mail pode se repetir entre os tres. Excluidos (inativos) tambem contam, para a reativacao nunca
    // criar colisao. A comparacao ignora maiusculas (o collation das colunas e utf8mb4_unicode_ci). O e-mail do RESPONSAVEL
    // nao e login e fica de fora.
    public interface IEmailLoginUnico
    {
        Task GarantirLivreAsync(string? email, int? ignorarAlunoId = null, int? ignorarProfessorId = null, CancellationToken cancellationToken = default);
    }

    public class EmailLoginUnico : IEmailLoginUnico
    {
        public const string MensagemEmEUso = "Ja existe um acesso com este e-mail.";

        private readonly IAlunoRepository _alunoRepository;
        private readonly IProfessorRepository _professorRepository;
        private readonly IAdminRepository _adminRepository;

        public EmailLoginUnico(IAlunoRepository alunoRepository, IProfessorRepository professorRepository, IAdminRepository adminRepository)
        {
            _alunoRepository = alunoRepository;
            _professorRepository = professorRepository;
            _adminRepository = adminRepository;
        }

        public async Task GarantirLivreAsync(string? email, int? ignorarAlunoId = null, int? ignorarProfessorId = null, CancellationToken cancellationToken = default)
        {
            var procurado = email?.Trim();
            if (string.IsNullOrEmpty(procurado))
            {
                return;
            }

            var aluno = await _alunoRepository.ObterPorEmailAsync(procurado, cancellationToken);
            var professor = await _professorRepository.ObterPorEmailAsync(procurado, cancellationToken);
            var admin = await _adminRepository.ObterPorEmailAsync(procurado, cancellationToken);

            if ((aluno is not null && aluno.Id != ignorarAlunoId)
                || (professor is not null && professor.Id != ignorarProfessorId)
                || admin is not null)
            {
                throw new ConflitoException(MensagemEmEUso);
            }
        }
    }
}
