using System.Reflection;
using SPI.Application.Common;
using SPI.Domain.Entities;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;
using Xunit;

namespace SPI.Application.Tests.Common
{
    // specs/080: o e-mail e o login de aluno, Professora e Admin; nenhum pode se repetir entre os tres.
    public class EmailLoginUnicoTests
    {
        // Repositorio de mentira que so responde ObterPorEmailAsync (o unico metodo que o verificador usa).
        private class PorEmail<TRepo, TEntidade> : DispatchProxy where TEntidade : class
        {
            public TEntidade? Dono { get; set; }
            public string? ConsultouEmail { get; private set; }

            protected override object? Invoke(MethodInfo? metodo, object?[]? args)
            {
                if (metodo!.Name != "ObterPorEmailAsync")
                {
                    throw new NotImplementedException(metodo.Name);
                }

                ConsultouEmail = (string?)args![0];
                return Task.FromResult(Dono);
            }
        }

        private static TRepo Repo<TRepo, TEntidade>(TEntidade? dono) where TEntidade : class
        {
            var proxy = DispatchProxy.Create<TRepo, PorEmail<TRepo, TEntidade>>();
            ((PorEmail<TRepo, TEntidade>)(object)proxy!).Dono = dono;
            return proxy;
        }

        private static EmailLoginUnico Criar(Aluno? aluno = null, Professor? professor = null, Admin? admin = null) =>
            new(Repo<IAlunoRepository, Aluno>(aluno), Repo<IProfessorRepository, Professor>(professor), Repo<IAdminRepository, Admin>(admin));

        [Fact]
        public async Task Email_livre_passa()
        {
            await Criar().GarantirLivreAsync("novo@x.com");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Email_vazio_nao_e_checado(string? email)
        {
            // Mesmo com donos em todos os perfis: sem e-mail nao ha o que repetir.
            await Criar(new Aluno { Id = 1 }, new Professor { Id = 1 }, new Admin { Id = 1 }).GarantirLivreAsync(email);
        }

        [Fact]
        public async Task Email_de_outro_aluno_e_recusado()
        {
            var ex = await Assert.ThrowsAsync<ConflitoException>(() => Criar(aluno: new Aluno { Id = 5 }).GarantirLivreAsync("a@x.com"));
            Assert.Equal(EmailLoginUnico.MensagemEmEUso, ex.Message);
        }

        [Fact]
        public async Task Email_do_proprio_aluno_na_edicao_passa()
        {
            await Criar(aluno: new Aluno { Id = 5 }).GarantirLivreAsync("a@x.com", ignorarAlunoId: 5);
        }

        [Fact]
        public async Task Email_de_aluno_ao_editar_outro_aluno_e_recusado()
        {
            await Assert.ThrowsAsync<ConflitoException>(() => Criar(aluno: new Aluno { Id = 5 }).GarantirLivreAsync("a@x.com", ignorarAlunoId: 6));
        }

        [Fact]
        public async Task Email_do_admin_e_recusado()
        {
            await Assert.ThrowsAsync<ConflitoException>(() => Criar(admin: new Admin { Id = 1 }).GarantirLivreAsync("admin@spi.local"));
        }

        [Fact]
        public async Task Email_da_professora_e_recusado_exceto_para_ela_mesma()
        {
            var sut = Criar(professor: new Professor { Id = 3 });
            await Assert.ThrowsAsync<ConflitoException>(() => sut.GarantirLivreAsync("p@x.com"));
            await sut.GarantirLivreAsync("p@x.com", ignorarProfessorId: 3);
        }

        [Fact]
        public async Task Email_e_consultado_sem_espacos_nas_pontas()
        {
            var aluno = Repo<IAlunoRepository, Aluno>(null);
            var sut = new EmailLoginUnico(aluno, Repo<IProfessorRepository, Professor>(null), Repo<IAdminRepository, Admin>(null));
            await sut.GarantirLivreAsync("  a@x.com  ");
            Assert.Equal("a@x.com", ((PorEmail<IAlunoRepository, Aluno>)(object)aluno).ConsultouEmail);
        }
    }
}
