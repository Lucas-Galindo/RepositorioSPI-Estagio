using System.Linq;
using FluentValidation;
using SPI.Application.ContasPagar.Dtos;
using SPI.Application.ContasPagar.Validators;
using SPI.Application.Pagamentos.Dtos;
using SPI.Application.Pagamentos.Validators;
using Xunit;

namespace SPI.Application.Tests.Financeiro
{
    // specs/082: texto longo demais vira erro de validacao (400) citando o campo, nunca 500 do banco.
    public class LimitesDeTextoValidatorsTests
    {
        private static string[] Erros<T>(IValidator<T> validador, T pedido, string campo) =>
            validador.Validate(pedido).Errors.Where(e => e.PropertyName == campo).Select(e => e.ErrorMessage).ToArray();

        private static void Confere<T>(IValidator<T> validador, Func<string?, T> pedido, string campo, int limite)
        {
            Assert.DoesNotContain(Erros(validador, pedido(null), campo), m => m.Contains("maximo"));
            Assert.Empty(Erros(validador, pedido(new string('a', limite)), campo));
            Assert.Contains(Erros(validador, pedido(new string('a', limite + 1)), campo),
                m => m == $"O campo {campo} deve ter no maximo {limite} caracteres.");
        }

        [Theory]
        [InlineData("Descricao", 255)]
        [InlineData("Observacoes", 2000)]
        public void Conta_a_receber(string campo, int limite)
        {
            Confere(new RegistrarPagamentoRequestValidator(),
                v => campo == "Descricao" ? new RegistrarPagamentoRequest { Descricao = v } : new RegistrarPagamentoRequest { Observacoes = v }, campo, limite);
            Confere(new AtualizarPagamentoRequestValidator(),
                v => campo == "Descricao" ? new AtualizarPagamentoRequest { Descricao = v } : new AtualizarPagamentoRequest { Observacoes = v }, campo, limite);
        }

        [Theory]
        [InlineData("Descricao", 255)]
        [InlineData("Favorecido", 150)]
        [InlineData("Observacoes", 2000)]
        public void Conta_a_pagar(string campo, int limite)
        {
            Confere(new RegistrarContaPagarRequestValidator(), v => campo switch
            {
                "Descricao" => new RegistrarContaPagarRequest { Descricao = v ?? "Internet" },
                "Favorecido" => new RegistrarContaPagarRequest { Favorecido = v },
                _ => new RegistrarContaPagarRequest { Observacoes = v },
            }, campo, limite);
            Confere(new AtualizarContaPagarRequestValidator(), v => campo switch
            {
                "Descricao" => new AtualizarContaPagarRequest { Descricao = v },
                "Favorecido" => new AtualizarContaPagarRequest { Favorecido = v },
                _ => new AtualizarContaPagarRequest { Observacoes = v },
            }, campo, limite);
        }

        [Fact]
        public void Descricao_vazia_continua_com_a_mensagem_de_obrigatoria()
        {
            Assert.Contains("A Descricao e obrigatoria.",
                Erros(new RegistrarContaPagarRequestValidator(), new RegistrarContaPagarRequest { Descricao = "" }, "Descricao"));
            Assert.Contains("A Descricao, quando informada, nao pode ser vazia.",
                Erros(new AtualizarContaPagarRequestValidator(), new AtualizarContaPagarRequest { Descricao = "" }, "Descricao"));
        }
    }
}
