using FluentValidation;
using SPI.Application.Common;
using SPI.Application.ContasPagar.Dtos;

namespace SPI.Application.ContasPagar.Validators
{
    public class AtualizarContaPagarRequestValidator : AbstractValidator<AtualizarContaPagarRequest>
    {
        public AtualizarContaPagarRequestValidator()
        {
            RuleFor(x => x.Descricao)
                .NotEmpty()
                .When(x => x.Descricao is not null)
                .WithMessage("A Descricao, quando informada, nao pode ser vazia.");
            RuleFor(x => x.Descricao).TamanhoMaximo(255, "Descricao");
            RuleFor(x => x.Favorecido).TamanhoMaximo(150, "Favorecido");
            // specs/089: DECIMAL(10,2) no banco.
            RuleFor(x => x.Valor).LessThanOrEqualTo(99_999_999.99m).WithMessage("O Valor deve ser no maximo 99999999,99.");
            RuleFor(x => x.Observacoes).TamanhoMaximo(ValidationExtensions.LimiteObservacoes, "Observacoes");

            RuleFor(x => x.CategoriaDespesaId)
                .GreaterThan(0)
                .When(x => x.CategoriaDespesaId.HasValue)
                .WithMessage("CategoriaDespesaId, quando informado, deve ser maior que zero.");

            RuleFor(x => x.FormaPagamentoId)
                .GreaterThan(0)
                .When(x => x.FormaPagamentoId.HasValue)
                .WithMessage("FormaPagamentoId, quando informado, deve ser maior que zero.");

            RuleFor(x => x.Valor)
                .GreaterThan(0)
                .When(x => x.Valor.HasValue)
                .WithMessage("O Valor, quando informado, deve ser maior que zero.");
        }
    }
}
