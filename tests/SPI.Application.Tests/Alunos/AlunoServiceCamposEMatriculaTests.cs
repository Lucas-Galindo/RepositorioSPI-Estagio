using System.Reflection;
using SPI.Application.Alunos.Dtos;
using SPI.Application.Alunos.Services;
using SPI.Application.Common;
using SPI.Domain.Entities;
using SPI.Domain.Enums;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;
using Xunit;

namespace SPI.Application.Tests.Alunos
{
    // specs/086: apagar/manter na edicao, CPF so com digitos e as regras de matricula no cadastro.
    public class AlunoServiceCamposEMatriculaTests
    {
        // Substituto generico: cada metodo usado e respondido por nome; os demais falham o teste.
        public class Falso<T> : DispatchProxy
        {
            public Dictionary<string, Func<object?[], object?>> Respostas { get; } = new();

            protected override object? Invoke(MethodInfo? metodo, object?[]? args) =>
                Respostas.TryGetValue(metodo!.Name, out var resposta) ? resposta(args!) : throw new NotImplementedException(metodo.Name);

            public static (T Objeto, Falso<T> Controle) Criar()
            {
                var objeto = DispatchProxy.Create<T, Falso<T>>();
                return (objeto, (Falso<T>)(object)objeto!);
            }
        }

        private static Aluno AlunoCompleto() => new()
        {
            Id = 1, Ra = "R1", Nome = "Ana", Ativo = true, Email = "ana@x.com", Cpf = "529.982.247-25", TelefoneAluno = "11999990000",
            Cep = "01001000", Rua = "Rua A", Numero = "1", Complemento = "ap 1", Bairro = "Centro", Cidade = "Sao Paulo", Estado = "SP",
        };

        private static AlunoService Servico(Aluno aluno, Turma? turma = null, Action<string>? cpfConsultado = null)
        {
            var (alunos, a) = Falso<IAlunoRepository>.Criar();
            a.Respostas["ObterPorIdAsync"] = _ => Task.FromResult<Aluno?>(aluno);
            a.Respostas["SalvarAlteracoesAsync"] = _ => Task.CompletedTask;
            a.Respostas["ContarPresencasValidasAsync"] = _ => Task.FromResult(new Dictionary<int, int>());
            a.Respostas["ExisteCpfAsync"] = args => { cpfConsultado?.Invoke((string)args[0]!); return Task.FromResult(false); };
            var (turmas, t) = Falso<ITurmaRepository>.Criar();
            t.Respostas["ObterPorIdAsync"] = _ => Task.FromResult(turma);
            var (senhas, _) = Falso<IPasswordHasher>.Criar();
            return new AlunoService(alunos, turmas, senhas);
        }

        private static AtualizarAlunoRequest Edicao() => new() { Nome = "Ana", ValorAula = 80, Email = "ana@x.com" };

        [Fact]
        public async Task Campo_nao_enviado_e_mantido()
        {
            var aluno = AlunoCompleto();
            await Servico(aluno).AtualizarAsync(1, Edicao());
            Assert.Equal("11999990000", aluno.TelefoneAluno);
            Assert.Equal("ap 1", aluno.Complemento);
            Assert.Equal("529.982.247-25", aluno.Cpf);
        }

        [Fact]
        public async Task Campo_enviado_vazio_e_apagado()
        {
            var aluno = AlunoCompleto();
            var pedido = Edicao();
            pedido.Cpf = ""; pedido.TelefoneAluno = ""; pedido.Complemento = ""; pedido.Bairro = "  "; pedido.Cidade = ""; pedido.Estado = "";

            await Servico(aluno).AtualizarAsync(1, pedido);

            Assert.Null(aluno.Cpf);
            Assert.Null(aluno.TelefoneAluno);
            Assert.Null(aluno.Complemento);
            Assert.Null(aluno.Bairro);
            Assert.Null(aluno.Cidade);
            Assert.Null(aluno.Estado);
            Assert.Equal("Rua A", aluno.Rua);
        }

        [Fact]
        public async Task Cpf_pontuado_e_conferido_e_gravado_so_com_digitos()
        {
            var aluno = AlunoCompleto();
            string? consultado = null;
            var pedido = Edicao();
            pedido.Cpf = " 111.444.777-35 ";

            await Servico(aluno, cpfConsultado: c => consultado = c).AtualizarAsync(1, pedido);

            Assert.Equal("11144477735", consultado);
            Assert.Equal("11144477735", aluno.Cpf);
        }

        [Theory]
        [InlineData(TipoTurma.Pacote, true, "Turma de pacote")]
        [InlineData(TipoTurma.Mensalidade, false, "excluida")]
        public async Task Cadastro_recusa_turma_de_pacote_e_turma_excluida_antes_de_gravar(TipoTurma tipo, bool ativa, string mensagem)
        {
            var servico = Servico(AlunoCompleto(), new Turma { Id = 4, Nome = "T", Tipo = tipo, Ativo = ativa });

            // O repositorio falso nao responde CadastrarAsync: chegar ate la daria outro erro.
            var erro = await Assert.ThrowsAsync<ConflitoException>(() =>
                servico.CadastrarAsync(new CadastrarAlunoRequest { Nome = "Novo", Email = "n@x.com", TurmaId = 4 }));

            Assert.Contains(mensagem, erro.Message);
        }
    }
}
