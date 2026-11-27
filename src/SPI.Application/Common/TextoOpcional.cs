namespace SPI.Application.Common
{
    // specs/086 e 088: campos de texto opcionais.
    public static class TextoOpcional
    {
        // Sem espacos nas pontas; vazio ou so espacos vira nulo.
        public static string? Limpar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

        // Na edicao, nulo = "nao informado, mantenha"; vazio = "apague".
        public static string? Aplicar(string? novo, string? atual) => novo is null ? atual : Limpar(novo);
    }
}
