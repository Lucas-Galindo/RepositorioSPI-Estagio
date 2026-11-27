using System.Reflection;
using Microsoft.Extensions.Logging.Abstractions;
using SPI.Application.Auth.Dtos;
using SPI.Application.Auth.Services;
using SPI.Application.Common;
using SPI.Domain.Entities;
using SPI.Domain.Enums;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;
using Xunit;

namespace SPI.Application.Tests.Auth
{
    // specs/087: token de renovacao de uso unico, acesso do aluno indisponivel e codigos de recuperacao invalidados.
    public class AutenticacaoERecuperacaoTests
    {
        public class Falso<T> : DispatchProxy
        {
            public Dictionary<string, Func<object?[], object?>> Respostas { get; } = new();
            public List<string> Chamadas { get; } = new();

            protected override object? Invoke(MethodInfo? metodo, object?[]? args)
            {
                Chamadas.Add(metodo!.Name);
                return Respostas.TryGetValue(metodo.Name, out var resposta) ? resposta(args!) : throw new NotImplementedException(metodo.Name);
            }

            public static (T Objeto, Falso<T> Controle) Criar()
            {
                var objeto = DispatchProxy.Create<T, Falso<T>>();
                return (objeto, (Falso<T>)(object)objeto!);
            }
        }

        private static (AutenticacaoService Servico, Falso<IRefreshTokenRepository> Tokens) Autenticacao(
            Aluno? aluno = null, bool senhaCerta = true, RefreshToken? token = null, bool ganhaARevogacao = true)
        {
            var (professores, p) = Falso<IProfessorRepository>.Criar();
            p.Respostas["ObterPorEmailAsync"] = _ => Task.FromResult<Professor?>(null);
            p.Respostas["ObterPorIdAtivoAsync"] = _ => Task.FromResult<Professor?>(new Professor { Id = 1, Nome = "Prof", Email = "p@x.com" });
            var (alunos, a) = Falso<IAlunoRepository>.Criar();
            a.Respostas["ObterPorEmailAsync"] = _ => Task.FromResult(aluno);
            var (admins, _) = Falso<IAdminRepository>.Criar();
            var (tokens, t) = Falso<IRefreshTokenRepository>.Criar();
            t.Respostas["ObterPorTokenHashAsync"] = _ => Task.FromResult(token);
            t.Respostas["TentarRevogarAsync"] = _ => Task.FromResult(ganhaARevogacao);
            t.Respostas["AdicionarAsync"] = _ => Task.CompletedTask;
            t.Respostas["SalvarAlteracoesAsync"] = _ => Task.CompletedTask;
            var (senhas, s) = Falso<IPasswordHasher>.Criar();
            s.Respostas["Verificar"] = _ => senhaCerta;
            var (jwt, j) = Falso<ITokenService>.Criar();
            j.Respostas["HashRefreshToken"] = args => "hash-" + args[0];
            j.Respostas["GerarAccessToken"] = _ => ("access", DateTime.UtcNow.AddMinutes(15));
            j.Respostas["GerarRefreshToken"] = _ => ("novo", "hash-novo", DateTime.UtcNow.AddDays(7));
            return (new AutenticacaoService(professores, alunos, admins, tokens, senhas, jwt), t);
        }

        private static Aluno AlunoAtivo() => new() { Id = 3, Nome = "Ana", Email = "ana@x.com", Senha = "hash", Ativo = true };

        private static RefreshToken Token(PerfilUsuario perfil) =>
            new() { Id = 9, UsuarioId = 1, Perfil = perfil, TokenHash = "hash-x", ExpiraEm = DateTime.UtcNow.AddDays(1) };

        [Fact]
        public async Task Aluno_com_senha_certa_e_recusado_sem_criar_sessao()
        {
            var (servico, tokens) = Autenticacao(AlunoAtivo());
            await Assert.ThrowsAsync<AcessoIndisponivelException>(() => servico.LoginAsync(new LoginRequest { Login = "ana@x.com", Senha = "s" }, null, null));
            Assert.DoesNotContain("AdicionarAsync", tokens.Chamadas);
        }

        [Fact]
        public async Task Aluno_com_senha_errada_recebe_a_recusa_comum()
        {
            var (servico, _) = Autenticacao(AlunoAtivo(), senhaCerta: false);
            await Assert.ThrowsAsync<CredenciaisInvalidasException>(() => servico.LoginAsync(new LoginRequest { Login = "ana@x.com", Senha = "s" }, null, null));
        }

        [Fact]
        public async Task Sessao_de_aluno_nao_e_renovada()
        {
            var (servico, tokens) = Autenticacao(token: Token(PerfilUsuario.Aluno));
            await Assert.ThrowsAsync<RefreshTokenInvalidoException>(() => servico.RefreshAsync(new RefreshRequest { RefreshToken = "x" }, null, null));
            Assert.DoesNotContain("AdicionarAsync", tokens.Chamadas);
        }

        [Fact]
        public async Task Quem_perde_a_revogacao_nao_recebe_sessao()
        {
            var (servico, tokens) = Autenticacao(token: Token(PerfilUsuario.Professor), ganhaARevogacao: false);
            await Assert.ThrowsAsync<RefreshTokenInvalidoException>(() => servico.RefreshAsync(new RefreshRequest { RefreshToken = "x" }, null, null));
            Assert.DoesNotContain("AdicionarAsync", tokens.Chamadas);
        }

        [Fact]
        public async Task Pedir_codigo_invalida_os_anteriores_antes_de_criar_o_novo()
        {
            var (professores, p) = Falso<IProfessorRepository>.Criar();
            p.Respostas["ObterPorEmailAsync"] = _ => Task.FromResult<Professor?>(new Professor { Id = 1, Nome = "Prof", Email = "p@x.com", Ativo = true });
            var (codigos, c) = Falso<ISenhaResetTokenRepository>.Criar();
            c.Respostas["InvalidarPendentesAsync"] = _ => Task.CompletedTask;
            c.Respostas["AdicionarAsync"] = _ => Task.CompletedTask;
            c.Respostas["SalvarAlteracoesAsync"] = _ => Task.CompletedTask;
            var (tokens, _) = Falso<IRefreshTokenRepository>.Criar();
            var (senhas, _) = Falso<IPasswordHasher>.Criar();
            var (jwt, j) = Falso<ITokenService>.Criar();
            j.Respostas["GerarTokenSeguro"] = _ => ("codigo", "hash");
            var (email, e) = Falso<IEmailSender>.Criar();
            e.Respostas["EnviarAsync"] = _ => Task.CompletedTask;
            var servico = new RecuperacaoSenhaService(professores, codigos, tokens, senhas, jwt, email, NullLogger<RecuperacaoSenhaService>.Instance);

            await servico.EsqueciSenhaAsync(new EsqueciSenhaRequest { Email = "p@x.com" });

            Assert.Equal("InvalidarPendentesAsync", c.Chamadas[0]);
            Assert.Contains("AdicionarAsync", c.Chamadas);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Redefinir_invalida_os_demais_codigos_so_quando_o_codigo_vale(bool valido)
        {
            var (professores, p) = Falso<IProfessorRepository>.Criar();
            p.Respostas["ObterPorIdAtivoAsync"] = _ => Task.FromResult<Professor?>(new Professor { Id = 1 });
            p.Respostas["SalvarAlteracoesAsync"] = _ => Task.CompletedTask;
            var (codigos, c) = Falso<ISenhaResetTokenRepository>.Criar();
            c.Respostas["ObterPorTokenHashAsync"] = _ => Task.FromResult<SenhaResetToken?>(
                new SenhaResetToken { ProfessorId = 1, Usado = !valido, ExpiraEm = DateTime.UtcNow.AddMinutes(10) });
            c.Respostas["InvalidarPendentesAsync"] = _ => Task.CompletedTask;
            var (tokens, t) = Falso<IRefreshTokenRepository>.Criar();
            t.Respostas["RevogarTodosDoUsuarioAsync"] = _ => Task.CompletedTask;
            t.Respostas["SalvarAlteracoesAsync"] = _ => Task.CompletedTask;
            var (senhas, s) = Falso<IPasswordHasher>.Criar();
            s.Respostas["Hash"] = _ => "novo-hash";
            var (jwt, j) = Falso<ITokenService>.Criar();
            j.Respostas["CalcularHash"] = _ => "hash";
            var (email, _) = Falso<IEmailSender>.Criar();
            var servico = new RecuperacaoSenhaService(professores, codigos, tokens, senhas, jwt, email, NullLogger<RecuperacaoSenhaService>.Instance);

            var pedido = new RedefinirSenhaRequest { Token = "codigo", NovaSenha = "Senha1234" };
            if (valido)
            {
                await servico.RedefinirSenhaAsync(pedido);
                Assert.Contains("InvalidarPendentesAsync", c.Chamadas);
                Assert.Contains("RevogarTodosDoUsuarioAsync", t.Chamadas);
            }
            else
            {
                await Assert.ThrowsAsync<ConflitoException>(() => servico.RedefinirSenhaAsync(pedido));
                Assert.DoesNotContain("InvalidarPendentesAsync", c.Chamadas);
            }
        }
    }
}
