using SPI.Application.Common;
using SPI.Application.ContasPagar.Dtos;
using SPI.Application.ContasPagar.Validators;
using SPI.Domain.Exceptions;
using Xunit;

namespace SPI.Application.Tests.Financeiro
{
    // specs/089
    public class ContasAPagarRegrasTests
    {
        private static void Conferir(string status, decimal? valor = null, DateOnly? vencimento = null, int? forma = null, DateOnly? competencia = null) =>
            ContaEncerrada.GarantirSemMudanca(status, valor, 10m, vencimento, new DateOnly(2026, 5, 10), forma, null, competencia, null);

        [Theory]
        [InlineData("Pago")]
        [InlineData("Cancelado")]
        public void Conta_encerrada_recusa_mudanca_e_aceita_o_mesmo_valor(string status)
        {
            Conferir(status, valor: 10m, vencimento: new DateOnly(2026, 5, 10));
            Assert.Throws<ConflitoException>(() => Conferir(status, valor: 11m));
            Assert.Throws<ConflitoException>(() => Conferir(status, vencimento: new DateOnly(2026, 6, 10)));
            Assert.Throws<ConflitoException>(() => Conferir(status, forma: 1));
            Assert.Throws<ConflitoException>(() => Conferir(status, competencia: new DateOnly(2026, 5, 1)));
        }

        [Fact]
        public void Conta_pendente_muda_a_vontade() => Conferir("Pendente", valor: 99m, forma: 2);

        [Theory]
        [InlineData("Pago", true)]
        [InlineData("Atrasado", false)]
        public void Atrasado_nao_pode_ser_escolhido(string status, bool valido) =>
            Assert.Equal(valido, new AtualizarStatusContaPagarRequestValidator().Validate(new AtualizarStatusContaPagarRequest { Status = status }).IsValid);

        [Fact]
        public void Valor_tem_teto()
        {
            Assert.False(new AtualizarContaPagarRequestValidator().Validate(new AtualizarContaPagarRequest { Valor = 100_000_000m }).IsValid);
            Assert.True(new AtualizarContaPagarRequestValidator().Validate(new AtualizarContaPagarRequest { Valor = 99_999_999.99m }).IsValid);
        }
    }
}
