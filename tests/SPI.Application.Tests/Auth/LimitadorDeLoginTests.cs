using SPI.Application.Auth.Services;
using Xunit;

namespace SPI.Application.Tests.Auth
{
    public class LimitadorDeLoginTests
    {
        private sealed class Relogio : TimeProvider
        {
            public DateTimeOffset Agora = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
            public override DateTimeOffset GetUtcNow() => Agora;
        }

        private readonly Relogio _relogio = new();

        private LimitadorDeLogin Criar(int porLogin = 5, int porIp = 30) => new(porLogin, porIp, TimeSpan.FromMinutes(15), _relogio);

        private static bool Tentar(LimitadorDeLogin l, string login = "a@x.com", string ip = "1") => l.TentarIniciar(login, ip, out _);

        private static void Errar(LimitadorDeLogin l, int vezes, string login = "a@x.com", string ip = "1")
        {
            for (var i = 0; i < vezes; i++)
            {
                Assert.True(Tentar(l, login, ip));
            }
        }

        [Fact]
        public void Bloqueia_depois_de_5_falhas_e_informa_a_espera()
        {
            var l = Criar();
            Errar(l, 5);
            Assert.False(l.TentarIniciar("a@x.com", "1", out var espera));
            Assert.Equal(TimeSpan.FromMinutes(15), espera);
        }

        [Fact]
        public void Bloqueio_expira_sozinho_mesmo_com_novas_tentativas_no_meio()
        {
            var l = Criar();
            Errar(l, 5);
            _relogio.Agora += TimeSpan.FromMinutes(10);
            Assert.False(Tentar(l));
            _relogio.Agora += TimeSpan.FromMinutes(5);
            Assert.True(Tentar(l));
        }

        [Fact]
        public void Sucesso_zera_o_contador_do_login()
        {
            var l = Criar();
            Errar(l, 4);
            Assert.True(Tentar(l));
            l.RegistrarSucesso("a@x.com", "1");
            Errar(l, 5);
        }

        [Fact]
        public void Outro_IP_nao_e_afetado()
        {
            var l = Criar();
            Errar(l, 5);
            Assert.True(Tentar(l, ip: "2"));
        }

        [Theory]
        [InlineData("A@X.COM")]
        [InlineData("  a@x.com ")]
        [InlineData("á@x.com")]
        public void Variacoes_do_mesmo_login_contam_juntas(string variacao)
        {
            var l = Criar();
            Errar(l, 5);
            Assert.False(Tentar(l, variacao));
        }

        [Fact]
        public void Muitos_logins_diferentes_do_mesmo_IP_tambem_sao_freados()
        {
            var l = Criar(porIp: 10);
            for (var i = 0; i < 10; i++)
            {
                Assert.True(Tentar(l, $"u{i}@x.com"));
            }

            Assert.False(Tentar(l, "novo@x.com"));
        }

        [Fact]
        public void Logins_certos_nao_gastam_o_limite_do_IP()
        {
            var l = Criar(porIp: 3);
            for (var i = 0; i < 20; i++)
            {
                Assert.True(Tentar(l));
                l.RegistrarSucesso("a@x.com", "1");
            }
        }

        [Fact]
        public void Pedidos_em_paralelo_nao_passam_do_limite()
        {
            var l = Criar();
            var liberados = 0;
            Parallel.For(0, 200, _ =>
            {
                if (Tentar(l))
                {
                    Interlocked.Increment(ref liberados);
                }
            });
            Assert.Equal(5, liberados);
        }
    }
}
