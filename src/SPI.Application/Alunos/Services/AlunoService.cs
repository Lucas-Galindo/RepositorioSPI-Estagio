using SPI.Application.Alunos.Dtos;
using SPI.Application.Common;
using SPI.Application.Common.Dtos;
using SPI.Application.Turmas;
using SPI.Application.VinculosCobranca.Services;
using SPI.Domain.Entities;
using SPI.Domain.Enums;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;

namespace SPI.Application.Alunos.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _alunoRepository;
        private readonly ITurmaRepository _turmaRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IResumoCobrancaService? _cobranca;
        private readonly IEmailLoginUnico? _emailLogin;

        public AlunoService(IAlunoRepository alunoRepository, ITurmaRepository turmaRepository, IPasswordHasher passwordHasher, IResumoCobrancaService? cobranca = null, IEmailLoginUnico? emailLogin = null)
        {
            _cobranca = cobranca;
            _emailLogin = emailLogin;
            _alunoRepository = alunoRepository;
            _turmaRepository = turmaRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<AlunoResponse>> ListarAsync(string? nome, string? ra, int? turmaId, bool? ativo, CancellationToken cancellationToken = default, bool incluirCobranca = false)
        {
            var alunos = await _alunoRepository.ListarAsync(nome, ra, turmaId, ativo, cancellationToken);
            var presencas = await _alunoRepository.ContarPresencasValidasAsync(alunos.Select(a => a.Id).ToList(), cancellationToken);
            var respostas = alunos.Select(a => Mapear(a, presencas.GetValueOrDefault(a.Id))).ToList();

            // specs/068: o resumo de cobranca so e calculado quando a tela pede (a lista de alunos e usada por
            // varias telas apenas para escolher um aluno). Uma chamada em lote para a lista toda.
            if (incluirCobranca && _cobranca is not null)
            {
                var selos = await _cobranca.ResumirParaListaAsync(alunos.ToList(), cancellationToken);
                foreach (var resposta in respostas)
                {
                    resposta.Cobranca = selos.GetValueOrDefault(resposta.Id);
                }
            }

            return respostas;
        }

        public async Task<AlunoResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var aluno = await _alunoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Aluno nao encontrado.");

            return await ResponderAsync(aluno, cancellationToken);
        }

        public async Task<AlunoResponse> CadastrarAsync(CadastrarAlunoRequest request, CancellationToken cancellationToken = default)
        {
            var cpf = SoDigitos(request.Cpf);
            if (cpf is not null && await _alunoRepository.ExisteCpfAsync(cpf, cancellationToken: cancellationToken))
            {
                throw new ConflitoException("Ja existe um aluno com este CPF.");
            }

            // specs/080: o e-mail e o login; nenhum pode se repetir entre aluno, Professora e Admin. Recusa ANTES de gravar.
            var email = TextoOpcional.Limpar(request.Email);
            if (_emailLogin is not null)
            {
                await _emailLogin.GarantirLivreAsync(email, cancellationToken: cancellationToken);
            }

            if (request.TurmaId.HasValue)
            {
                // specs/086: o cadastro com turma segue as regras da matricula (antes bastava a turma existir).
                var turma = await _turmaRepository.ObterPorIdAsync(request.TurmaId.Value, cancellationToken)
                    ?? throw new NaoEncontradoException("Turma nao encontrada.");
                RegrasDeMatricula.GarantirTurmaAtiva(turma);
                if (turma.Tipo == TipoTurma.Pacote)
                {
                    throw new ConflitoException(RegrasDeMatricula.TurmaDePacoteSemPacote);
                }
            }

            var senhaHash = string.IsNullOrWhiteSpace(request.Senha) ? null : _passwordHasher.Hash(request.Senha);

            // specs/080: UMA chamada atomica. A procedure gera o RA (ano + semestre + sequencial, sem repetir mesmo com
            // cadastros simultaneos) e grava dados basicos, endereco e matricula na turma numa transacao so: se qualquer parte
            // falhar, nada fica gravado e o contador do RA nao avanca. Se o endereco do responsavel e o mesmo do aluno, os
            // campos dele ficam vazios.
            var mesmoEndereco = request.ResponsavelMesmoEndereco;
            var (id, _) = await _alunoRepository.CadastrarAsync(
                new NovoAluno(
                    request.Nome,
                    cpf,
                    TextoOpcional.Limpar(request.TelefoneAluno),
                    TextoOpcional.Limpar(request.TelefoneResponsavel),
                    email,
                    senhaHash,
                    TextoOpcional.Limpar(request.EmailResponsavel),
                    request.ValorAula,
                    request.Cep,
                    request.Rua,
                    request.Numero,
                    TextoOpcional.Limpar(request.Complemento),
                    TextoOpcional.Limpar(request.Bairro),
                    TextoOpcional.Limpar(request.Cidade),
                    TextoOpcional.Limpar(request.Estado),
                    mesmoEndereco,
                    mesmoEndereco ? null : request.ResponsavelCep,
                    mesmoEndereco ? null : request.ResponsavelRua,
                    mesmoEndereco ? null : request.ResponsavelNumero,
                    mesmoEndereco ? null : TextoOpcional.Limpar(request.ResponsavelComplemento),
                    mesmoEndereco ? null : TextoOpcional.Limpar(request.ResponsavelBairro),
                    mesmoEndereco ? null : TextoOpcional.Limpar(request.ResponsavelCidade),
                    mesmoEndereco ? null : TextoOpcional.Limpar(request.ResponsavelEstado),
                    request.TurmaId),
                cancellationToken);

            var aluno = await _alunoRepository.ObterPorIdAsync(id, cancellationToken);

            return await ResponderAsync(aluno!, cancellationToken);
        }

        // specs/086: o CPF e gravado e comparado so pelos digitos.
        private static string? SoDigitos(string? cpf) => TextoOpcional.Limpar(cpf)?.Replace(".", string.Empty).Replace("-", string.Empty);

        public async Task<AlunoResponse> AtualizarAsync(int id, AtualizarAlunoRequest request, CancellationToken cancellationToken = default)
        {
            var aluno = await _alunoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Aluno nao encontrado.");

            var cpfNovo = SoDigitos(request.Cpf);
            if (cpfNovo is not null && await _alunoRepository.ExisteCpfAsync(cpfNovo, id, cancellationToken))
            {
                throw new ConflitoException("Ja existe um aluno com este CPF.");
            }

            // Campos opcionais: null no request significa "nao informado nesta chamada" (quem so manda o que esta editando
            // nao limpa o resto); texto vazio significa que a professora apagou o campo (specs/086).
            aluno.Nome = request.Nome;
            aluno.Cpf = request.Cpf is null ? aluno.Cpf : cpfNovo;
            aluno.TelefoneAluno = TextoOpcional.Aplicar(request.TelefoneAluno, aluno.TelefoneAluno);
            aluno.TelefoneResponsavel = TextoOpcional.Aplicar(request.TelefoneResponsavel, aluno.TelefoneResponsavel);
            var emailNovo = TextoOpcional.Limpar(request.Email);
            if (_emailLogin is not null && emailNovo is not null && !string.Equals(emailNovo, aluno.Email, StringComparison.OrdinalIgnoreCase))
            {
                await _emailLogin.GarantirLivreAsync(emailNovo, ignorarAlunoId: id, cancellationToken: cancellationToken);
            }

            aluno.Email = emailNovo ?? aluno.Email;
            aluno.EmailResponsavel = TextoOpcional.Aplicar(request.EmailResponsavel, aluno.EmailResponsavel);
            aluno.ValorAula = request.ValorAula;
            aluno.Cep = TextoOpcional.Aplicar(request.Cep, aluno.Cep);
            aluno.Rua = TextoOpcional.Aplicar(request.Rua, aluno.Rua);
            aluno.Numero = TextoOpcional.Aplicar(request.Numero, aluno.Numero);
            aluno.Complemento = TextoOpcional.Aplicar(request.Complemento, aluno.Complemento);
            aluno.Bairro = TextoOpcional.Aplicar(request.Bairro, aluno.Bairro);
            aluno.Cidade = TextoOpcional.Aplicar(request.Cidade, aluno.Cidade);
            aluno.Estado = TextoOpcional.Aplicar(request.Estado, aluno.Estado);
            aluno.ResponsavelMesmoEndereco = request.ResponsavelMesmoEndereco;
            aluno.ResponsavelCep = request.ResponsavelMesmoEndereco ? null : TextoOpcional.Aplicar(request.ResponsavelCep, aluno.ResponsavelCep);
            aluno.ResponsavelRua = request.ResponsavelMesmoEndereco ? null : TextoOpcional.Aplicar(request.ResponsavelRua, aluno.ResponsavelRua);
            aluno.ResponsavelNumero = request.ResponsavelMesmoEndereco ? null : TextoOpcional.Aplicar(request.ResponsavelNumero, aluno.ResponsavelNumero);
            aluno.ResponsavelComplemento = request.ResponsavelMesmoEndereco ? null : TextoOpcional.Aplicar(request.ResponsavelComplemento, aluno.ResponsavelComplemento);
            aluno.ResponsavelBairro = request.ResponsavelMesmoEndereco ? null : TextoOpcional.Aplicar(request.ResponsavelBairro, aluno.ResponsavelBairro);
            aluno.ResponsavelCidade = request.ResponsavelMesmoEndereco ? null : TextoOpcional.Aplicar(request.ResponsavelCidade, aluno.ResponsavelCidade);
            aluno.ResponsavelEstado = request.ResponsavelMesmoEndereco ? null : TextoOpcional.Aplicar(request.ResponsavelEstado, aluno.ResponsavelEstado);

            await _alunoRepository.SalvarAlteracoesAsync(cancellationToken);

            return await ResponderAsync(aluno, cancellationToken);
        }

        public async Task ExcluirAsync(int id, CancellationToken cancellationToken = default)
        {
            var aluno = await _alunoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Aluno nao encontrado.");

            aluno.Ativo = false;
            await _alunoRepository.SalvarAlteracoesAsync(cancellationToken);
        }

        public async Task<AlunoResponse> ReativarAsync(int id, CancellationToken cancellationToken = default)
        {
            var aluno = await _alunoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Aluno nao encontrado.");

            aluno.Ativo = true;
            await _alunoRepository.SalvarAlteracoesAsync(cancellationToken);

            return await ResponderAsync(aluno, cancellationToken);
        }

        // specs/096: a frequencia vem das aulas, nao do contador gravado em alunos.frequencia.
        private async Task<AlunoResponse> ResponderAsync(Aluno aluno, CancellationToken cancellationToken)
        {
            var presencas = await _alunoRepository.ContarPresencasValidasAsync(new[] { aluno.Id }, cancellationToken);
            return Mapear(aluno, presencas.GetValueOrDefault(aluno.Id));
        }

        private static AlunoResponse Mapear(Aluno aluno, int frequencia) => new()
        {
            Id = aluno.Id,
            Ra = aluno.Ra,
            Nome = aluno.Nome,
            Cpf = aluno.Cpf,
            TelefoneAluno = aluno.TelefoneAluno,
            TelefoneResponsavel = aluno.TelefoneResponsavel,
            Email = aluno.Email,
            EmailResponsavel = aluno.EmailResponsavel,
            ValorAula = aluno.ValorAula,
            Frequencia = frequencia,
            Ativo = aluno.Ativo,
            Turmas = aluno.AlunosTurma.Select(at => new TurmaResumoResponse
            {
                Id = at.Turma.Id,
                Nome = at.Turma.Nome,
                Ativo = at.Turma.Ativo
            }).ToList(),
            Cep = aluno.Cep,
            Rua = aluno.Rua,
            Numero = aluno.Numero,
            Complemento = aluno.Complemento,
            Bairro = aluno.Bairro,
            Cidade = aluno.Cidade,
            Estado = aluno.Estado,
            ResponsavelMesmoEndereco = aluno.ResponsavelMesmoEndereco,
            // Quando o endereco do responsavel e "o mesmo do aluno", o espelho e
            // calculado aqui na leitura -- as colunas responsavel_* no banco ficam
            // sem uso nesse estado, entao nunca ficam desatualizadas em relacao ao
            // endereco do aluno (ver research.md Decisao 2).
            ResponsavelCep = aluno.ResponsavelMesmoEndereco ? aluno.Cep : aluno.ResponsavelCep,
            ResponsavelRua = aluno.ResponsavelMesmoEndereco ? aluno.Rua : aluno.ResponsavelRua,
            ResponsavelNumero = aluno.ResponsavelMesmoEndereco ? aluno.Numero : aluno.ResponsavelNumero,
            ResponsavelComplemento = aluno.ResponsavelMesmoEndereco ? aluno.Complemento : aluno.ResponsavelComplemento,
            ResponsavelBairro = aluno.ResponsavelMesmoEndereco ? aluno.Bairro : aluno.ResponsavelBairro,
            ResponsavelCidade = aluno.ResponsavelMesmoEndereco ? aluno.Cidade : aluno.ResponsavelCidade,
            ResponsavelEstado = aluno.ResponsavelMesmoEndereco ? aluno.Estado : aluno.ResponsavelEstado
        };
    }
}
