namespace SPI.Domain.Exceptions
{
    // specs/087: as credenciais estao certas, mas o perfil ainda nao tem area no sistema (aluno).
    public class AcessoIndisponivelException : Exception
    {
        public AcessoIndisponivelException() : base("O acesso do aluno ainda nao esta disponivel.")
        {
        }
    }
}
