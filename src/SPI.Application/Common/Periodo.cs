namespace SPI.Application.Common
{
    // specs/083: periodo com a data final antes da inicial devolvia zeros que pareciam "nao houve nada".
    public static class Periodo
    {
        public const string MensagemInvertido = "A data final do periodo nao pode ser anterior a data inicial.";

        // So e invertido quando as DUAS datas vem; com uma so, cada consulta mantem o seu padrao.
        public static bool Invertido(DateOnly? inicio, DateOnly? fim) => inicio.HasValue && fim.HasValue && fim.Value < inicio.Value;
    }
}
