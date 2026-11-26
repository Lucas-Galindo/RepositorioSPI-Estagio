using System.Linq;
using SPI.Application.Alunos.Dtos;
using SPI.Application.Alunos.Validators;
using Xunit;

namespace SPI.Application.Tests.Alunos
{
    // specs/081: entradas invalidas viram erro de validacao (400), nunca excecao/500 nem gravacao.
    public class AlunoValidatorsTests
    {
        private static CadastrarAlunoRequest Cad(Action<CadastrarAlunoRequest>? ajuste = null)
        {
            var r = new CadastrarAlunoRequest { Nome = "Aluna", ValorAula = 80, Cep = "01001000", Rua = "Rua A", Numero = "1" };
            ajuste?.Invoke(r);
            return r;
        }

        private static AtualizarAlunoRequest Atu(Action<AtualizarAlunoRequest>? ajuste = null)
        {
            var r = new AtualizarAlunoRequest { Nome = "Aluna", ValorAula = 80 };
            ajuste?.Invoke(r);
            return r;
        }

        private static IEnumerable<string> Erros(CadastrarAlunoRequest r) =>
            new CadastrarAlunoRequestValidator().Validate(r).Errors.Select(e => e.ErrorMessage);

        private static IEnumerable<string> Erros(AtualizarAlunoRequest r) =>
            new AtualizarAlunoRequestValidator().Validate(r).Errors.Select(e => e.ErrorMessage);

        [Fact]
        public void Cadastro_valido_passa() => Assert.Empty(Erros(Cad()));

        [Fact]
        public void Email_invalido_e_erro_de_validacao_e_nao_excecao() =>
            Assert.Contains(Erros(Cad(r => r.Email = "nao-e-email")), m => m.Contains("e-mail"));

        [Fact]
        public void Email_valido_sem_senha_pede_a_senha() =>
            Assert.Contains(Erros(Cad(r => r.Email = "a@x.com")), m => m.Contains("Senha"));

        [Fact]
        public void Senha_sem_email_pede_o_email() =>
            Assert.Contains(Erros(Cad(r => r.Senha = "Senha1234")), m => m.Contains("Email"));

        [Fact]
        public void Cep_vazio_e_recusado_no_cadastro_e_na_edicao()
        {
            Assert.Contains(Erros(Cad(r => r.Cep = "")), m => m.Contains("CEP"));
            Assert.Contains(Erros(Atu(r => { r.Cep = ""; r.Rua = "A"; r.Numero = "1"; })), m => m.Contains("CEP"));
        }

        [Fact]
        public void Aluno_antigo_sem_endereco_continua_editavel() => Assert.Empty(Erros(Atu()));

        [Theory]
        [InlineData("numero", 10)]
        [InlineData("complemento", 100)]
        [InlineData("bairro", 100)]
        [InlineData("cidade", 100)]
        [InlineData("rua", 150)]
        public void Texto_no_limite_passa_e_acima_do_limite_falha(string campo, int limite)
        {
            void Define(CadastrarAlunoRequest r, string v)
            {
                switch (campo)
                {
                    case "numero": r.Numero = v; break;
                    case "complemento": r.Complemento = v; break;
                    case "bairro": r.Bairro = v; break;
                    case "cidade": r.Cidade = v; break;
                    default: r.Rua = v; break;
                }
            }

            Assert.Empty(Erros(Cad(r => Define(r, new string('a', limite)))));
            Assert.NotEmpty(Erros(Cad(r => Define(r, new string('a', limite + 1)))));
        }

        [Fact]
        public void Mesmos_limites_no_endereco_do_responsavel() =>
            Assert.NotEmpty(Erros(Cad(r => r.ResponsavelBairro = new string('a', 101))));

        [Theory]
        [InlineData("telefone-abc", false)]
        [InlineData("(11) 99999-0000", true)]
        [InlineData("+55 11 99999 0000", true)]
        [InlineData("111111111111111111111", false)]
        public void Telefone_do_aluno_e_do_responsavel(string valor, bool valido)
        {
            Assert.Equal(valido, !Erros(Cad(r => r.TelefoneAluno = valor)).Any());
            Assert.Equal(valido, !Erros(Cad(r => r.TelefoneResponsavel = valor)).Any());
            Assert.Equal(valido, !Erros(Atu(r => r.TelefoneAluno = valor)).Any());
        }

        [Theory]
        [InlineData("SP", true)]
        [InlineData("sp", true)]
        [InlineData("", true)]
        [InlineData(null, true)]
        [InlineData("Sao Paulo", false)]
        [InlineData("111", false)]
        [InlineData("S", false)]
        public void Estado_so_com_2_letras(string? valor, bool valido) =>
            Assert.Equal(valido, !Erros(Cad(r => r.Estado = valor)).Any());

        // FR-001: e-mail do responsavel invalido e recusado no cadastro e na edicao, de menor ou nao.
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Email_do_responsavel_invalido_e_recusado(bool menor)
        {
            const string mensagem = "O campo Email do Responsavel deve conter um e-mail valido.";
            Assert.Equal(1, Erros(Cad(r => { r.EhMenorDeIdade = menor; r.EmailResponsavel = "nao-e-email"; })).Count(m => m == mensagem));
            Assert.Equal(1, Erros(Atu(r => { r.EhMenorDeIdade = menor; r.EmailResponsavel = "nao-e-email"; })).Count(m => m == mensagem));
            Assert.DoesNotContain(mensagem, Erros(Atu(r => { r.EhMenorDeIdade = menor; r.EmailResponsavel = "resp@x.com"; })));
        }

        // Spec 003, US2: menor de idade sem e-mail do responsavel e recusado (um .When no fim da cadeia anulava a regra).
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Menor_sem_email_do_responsavel_e_recusado(string? email)
        {
            const string mensagem = "Email do Responsavel e obrigatorio para aluno menor de idade.";
            Assert.Contains(mensagem, Erros(Cad(r => { r.EhMenorDeIdade = true; r.EmailResponsavel = email; })));
            Assert.Contains(mensagem, Erros(Atu(r => { r.EhMenorDeIdade = true; r.EmailResponsavel = email; })));
        }

        [Fact]
        public void Email_acima_de_150_e_recusado() =>
            Assert.NotEmpty(Erros(Atu(r => r.Email = new string('a', 145) + "@x.com")));
    }
}
