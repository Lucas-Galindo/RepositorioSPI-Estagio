using FluentValidation;
using SPI.Application.Alunos.Dtos;
using SPI.Application.Common;

namespace SPI.Application.Alunos.Validators
{
    public class CadastrarAlunoRequestValidator : AbstractValidator<CadastrarAlunoRequest>
    {
        public CadastrarAlunoRequestValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O campo Nome e obrigatorio.")
                .MaximumLength(150);

            When(x => !string.IsNullOrWhiteSpace(x.Cpf), () =>
            {
                RuleFor(x => x.Cpf!).CpfDeAluno();
            });


            // specs/081: tamanho das colunas e formatos (400 em vez de 500 do banco).
            RuleFor(x => x.Numero).TamanhoMaximo(10, "Numero");
            RuleFor(x => x.Complemento).TamanhoMaximo(100, "Complemento");
            RuleFor(x => x.Bairro).TamanhoMaximo(100, "Bairro");
            RuleFor(x => x.Cidade).TamanhoMaximo(100, "Cidade");
            RuleFor(x => x.Rua).TamanhoMaximo(150, "Rua");
            When(x => !string.IsNullOrEmpty(x.Estado), () => RuleFor(x => x.Estado!).EstadoValido("Estado"));
            // specs/081: tamanho das colunas e formatos (400 em vez de 500 do banco).
            RuleFor(x => x.ResponsavelNumero).TamanhoMaximo(10, "Numero do responsavel");
            RuleFor(x => x.ResponsavelComplemento).TamanhoMaximo(100, "Complemento do responsavel");
            RuleFor(x => x.ResponsavelBairro).TamanhoMaximo(100, "Bairro do responsavel");
            RuleFor(x => x.ResponsavelCidade).TamanhoMaximo(100, "Cidade do responsavel");
            RuleFor(x => x.ResponsavelRua).TamanhoMaximo(150, "Rua do responsavel");
            When(x => !string.IsNullOrEmpty(x.ResponsavelEstado), () => RuleFor(x => x.ResponsavelEstado!).EstadoValido("Estado do responsavel"));
            When(x => !string.IsNullOrEmpty(x.TelefoneAluno), () => RuleFor(x => x.TelefoneAluno!).TelefoneValido("Telefone do aluno"));
            When(x => !string.IsNullOrEmpty(x.TelefoneResponsavel), () => RuleFor(x => x.TelefoneResponsavel!).TelefoneValido("Telefone do Responsavel"));
            RuleFor(x => x.Email).TamanhoMaximo(150, "Email");
            RuleFor(x => x.EmailResponsavel).TamanhoMaximo(150, "Email do Responsavel");
            // Formato conferido sempre que vier preenchido (menor ou nao); o "obrigatorio para menor" fica no bloco do menor.
            When(x => !string.IsNullOrWhiteSpace(x.EmailResponsavel), () =>
                RuleFor(x => x.EmailResponsavel!).EmailAddress().WithMessage("O campo Email do Responsavel deve conter um e-mail valido."));

            RuleFor(x => x.ValorAula)
                .GreaterThanOrEqualTo(0).WithMessage("O Valor da aula nao pode ser negativo.")
                .LessThanOrEqualTo(99_999_999.99m).WithMessage("O Valor da aula deve ser no maximo 99999999,99.");

            RuleFor(x => x.Cep)
                .NotEmpty().WithMessage("O campo CEP e obrigatorio.")
                .Matches(@"^\d{8}$").WithMessage("O CEP deve conter exatamente 8 digitos numericos.")
                    .When(x => !string.IsNullOrWhiteSpace(x.Cep), ApplyConditionTo.CurrentValidator);

            RuleFor(x => x.Rua)
                .NotEmpty().WithMessage("O campo Rua e obrigatorio.");

            RuleFor(x => x.Numero)
                .NotEmpty().WithMessage("O campo Numero e obrigatorio.");

            // specs/086: todo aluno novo tem acesso proprio (e-mail de login e senha).
            RuleFor(x => x.Email!)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("O campo Email e obrigatorio.")
                .EmailAddress().WithMessage("O campo Email deve conter um e-mail valido.");

            RuleFor(x => x.Senha!).Cascade(CascadeMode.Stop).SenhaForte();

            // Estoria 2, fluxo alternativo: aluno menor de idade exige
            // Telefone e Email do Responsavel (schema nao tem data de
            // nascimento; a professora informa a condicao no cadastro).
            When(x => x.EhMenorDeIdade, () =>
            {
                RuleFor(x => x.TelefoneResponsavel)
                    .NotEmpty().WithMessage("Telefone do Responsavel e obrigatorio para aluno menor de idade.");

                RuleFor(x => x.EmailResponsavel)
                    .NotEmpty().WithMessage("Email do Responsavel e obrigatorio para aluno menor de idade.");
            });

            // Endereco do responsavel so e exigido quando o aluno e menor de idade
            // E o endereco do responsavel nao e o mesmo do aluno (checkbox desmarcado).
            When(x => x.EhMenorDeIdade && !x.ResponsavelMesmoEndereco, () =>
            {
                RuleFor(x => x.ResponsavelCep)
                    .NotEmpty().WithMessage("O campo CEP do responsavel e obrigatorio.")
                    .Matches(@"^\d{8}$").WithMessage("O CEP do responsavel deve conter exatamente 8 digitos numericos.")
                        .When(x => !string.IsNullOrWhiteSpace(x.ResponsavelCep), ApplyConditionTo.CurrentValidator);

                RuleFor(x => x.ResponsavelRua)
                    .NotEmpty().WithMessage("O campo Rua do responsavel e obrigatorio.");

                RuleFor(x => x.ResponsavelNumero)
                    .NotEmpty().WithMessage("O campo Numero do responsavel e obrigatorio.");
            });
        }
    }
}
