using SPI.Domain.Exceptions;

namespace SPI.Application.Common
{
    // specs/088 e 089: conta paga ou cancelada (a receber ou a pagar) nao muda de valor, vencimento, forma de pagamento nem
    // competencia; para corrigir, volta para Pendente. O formulario reenvia todos os campos, entao so e recusado o que
    // mudaria de fato.
    public static class ContaEncerrada
    {
        public const string Mensagem =
            "Conta paga ou cancelada: volte a conta para Pendente antes de mudar valor, vencimento, forma de pagamento ou competencia.";

        public static void GarantirSemMudanca(
            string status,
            decimal? novoValor, decimal valorAtual,
            DateOnly? novoVencimento, DateOnly vencimentoAtual,
            int? novaForma, int? formaAtual,
            DateOnly? novaCompetencia, DateOnly? competenciaAtual)
        {
            if (status is not ("Pago" or "Cancelado"))
            {
                return;
            }

            var mudaCompetencia = novaCompetencia is { } c && (competenciaAtual?.Year != c.Year || competenciaAtual?.Month != c.Month);
            if ((novoValor is { } valor && valor != valorAtual)
                || (novoVencimento is { } vencimento && vencimento != vencimentoAtual)
                || (novaForma is { } forma && forma != formaAtual)
                || mudaCompetencia)
            {
                throw new ConflitoException(Mensagem);
            }
        }
    }
}
