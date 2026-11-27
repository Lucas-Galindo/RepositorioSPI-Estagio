using System.Text.RegularExpressions;
using FluentValidation;

namespace SPI.Application.Common
{
    // Regra compartilhada (Estoria 1): senha com no minimo 8 caracteres e alfanumerica.
    public static class ValidationExtensions
    {
        private static readonly Regex Alfanumerica = new(@"^[a-zA-Z0-9]+$", RegexOptions.Compiled);

        public static IRuleBuilderOptions<T, string> SenhaForte<T>(this IRuleBuilder<T, string> ruleBuilder) =>
            ruleBuilder
                .NotEmpty().WithMessage("O campo Senha e obrigatorio.")
                .MinimumLength(8).WithMessage("A senha deve ter no minimo 8 caracteres.")
                .Must(senha => Alfanumerica.IsMatch(senha)).WithMessage("A senha deve ser alfanumerica.");

        private static readonly Regex TelefoneRegex = new(@"^[0-9 +()-]+$", RegexOptions.Compiled);
        private static readonly Regex EstadoRegex = new(@"^[A-Za-z]{2}$", RegexOptions.Compiled);

        // specs/081: telefone em texto livre, mas so com digitos, espaco, + - ( ). Quem chama so aplica quando o campo veio preenchido.
        public static IRuleBuilderOptions<T, string> TelefoneValido<T>(this IRuleBuilder<T, string> ruleBuilder, string campo) =>
            ruleBuilder
                .Matches(TelefoneRegex).WithMessage($"O campo {campo} deve conter apenas numeros, espacos e os simbolos + - ( ).")
                .MaximumLength(20).WithMessage($"O campo {campo} deve ter no maximo 20 caracteres.");

        public static IRuleBuilderOptions<T, string> EstadoValido<T>(this IRuleBuilder<T, string> ruleBuilder, string campo) =>
            ruleBuilder.Matches(EstadoRegex).WithMessage($"O campo {campo} deve ser a sigla do estado com 2 letras.");

        // specs/082: observacoes sao TEXT no banco; este limite e da aplicacao.
        public const int LimiteObservacoes = 2000;

        // Limite = tamanho da coluna no banco (o erro do banco virava 500).
        public static IRuleBuilderOptions<T, string?> TamanhoMaximo<T>(this IRuleBuilder<T, string?> ruleBuilder, int limite, string campo) =>
            ruleBuilder.MaximumLength(limite).WithMessage($"O campo {campo} deve ter no maximo {limite} caracteres.");

        private static readonly Regex FormatoCpf = new(@"^(\d{11}|\d{3}\.\d{3}\.\d{3}-\d{2})$", RegexOptions.Compiled);

        // specs/086: so digitos ou o formato 000.000.000-00. Antes, letras e simbolos eram ignorados na conferencia e gravados.
        public static IRuleBuilderOptions<T, string> CpfDeAluno<T>(this IRuleBuilder<T, string> ruleBuilder) =>
            ruleBuilder
                .Must(cpf => FormatoCpf.IsMatch(cpf.Trim()) && CpfValidator.EhValido(cpf)).WithMessage("O CPF informado e invalido.");

        public static IRuleBuilderOptions<T, string> CpfValido<T>(this IRuleBuilder<T, string> ruleBuilder) =>
            ruleBuilder
                .NotEmpty().WithMessage("O campo CPF e obrigatorio.")
                .Must(CpfValidator.EhValido).WithMessage("O CPF informado e invalido.");
    }
}
