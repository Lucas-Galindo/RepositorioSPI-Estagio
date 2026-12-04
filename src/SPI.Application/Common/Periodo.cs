namespace SPI.Application.Common
{
    // specs/083: periodo com a data final antes da inicial devolvia zeros que pareciam "nao houve nada".
    public static class Periodo
    {
        public const string MensagemInvertido = "A data final do periodo nao pode ser anterior a data inicial.";

        // specs/097: o intervalo de horario da lista de aulas segue a mesma regra do periodo.
        public const string MensagemHorarioInvertido = "O horario final nao pode ser anterior ao horario inicial.";

        public static bool HorarioInvertido(TimeOnly? de, TimeOnly? ate) => de.HasValue && ate.HasValue && ate.Value < de.Value;

        // So e invertido quando as DUAS datas vem; com uma so, cada consulta mantem o seu padrao.
        public static bool Invertido(DateOnly? inicio, DateOnly? fim) => inicio.HasValue && fim.HasValue && fim.Value < inicio.Value;
    }
}
