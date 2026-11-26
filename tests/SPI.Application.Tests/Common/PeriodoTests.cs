using SPI.Application.Common;
using Xunit;

namespace SPI.Application.Tests.Common
{
    public class PeriodoTests
    {
        [Theory]
        [InlineData("2026-12-31", "2026-01-01", true)]
        [InlineData("2026-01-02", "2026-01-01", true)]
        [InlineData("2026-01-01", "2026-01-01", false)]
        [InlineData("2026-01-01", "2026-01-31", false)]
        [InlineData("2026-01-01", null, false)]
        [InlineData(null, "2026-01-01", false)]
        [InlineData(null, null, false)]
        public void Invertido_so_com_as_duas_datas_e_fim_antes_do_inicio(string? inicio, string? fim, bool esperado) =>
            Assert.Equal(esperado, Periodo.Invertido(Data(inicio), Data(fim)));

        private static DateOnly? Data(string? texto) => texto is null ? null : DateOnly.ParseExact(texto, "yyyy-MM-dd");
    }
}
