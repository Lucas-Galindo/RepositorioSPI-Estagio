using FluentValidation.TestHelper;
using SPI.Application.Aulas.Dtos;
using SPI.Application.Aulas.Validators;
using Xunit;

namespace SPI.Application.Tests.Aulas
{
    // specs/077: formato do pedido de serie.
    public class RecorrenciaAulaRequestValidatorTests
    {
        private readonly RecorrenciaAulaRequestValidator _validator = new();

        private static HorarioSerieRequest Horario(int dia, int inicio = 14, int fim = 15) =>
            new() { DiaSemana = dia, HoraInicio = new TimeOnly(inicio, 0), HoraFim = new TimeOnly(fim, 0) };

        private static RecorrenciaAulaRequest Valido() => new()
        {
            MateriaId = 1, TurmaId = 10, DataInicial = new DateOnly(2026, 11, 9),
            Horarios = { Horario(2) }, QuantidadeAulas = 10,
        };

        [Fact]
        public void Pedido_valido_passa()
        {
            _validator.TestValidate(Valido()).ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Sem_horarios_e_recusado()
        {
            var r = Valido(); r.Horarios.Clear();

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x.Horarios);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(7)]
        public void Dia_da_semana_fora_de_0_a_6_e_recusado(int dia)
        {
            var r = Valido(); r.Horarios[0] = Horario(dia);

            _validator.TestValidate(r).ShouldHaveValidationErrorFor("Horarios[0].DiaSemana");
        }

        [Fact]
        public void Fim_nao_posterior_ao_inicio_e_recusado()
        {
            var r = Valido(); r.Horarios[0] = Horario(2, 15, 15);

            _validator.TestValidate(r).ShouldHaveValidationErrorFor("Horarios[0].HoraFim");
        }

        [Fact]
        public void Horarios_sobrepostos_no_mesmo_dia_sao_recusados()
        {
            var r = Valido(); r.Horarios.Add(Horario(2, 14, 16));

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x.Horarios);
        }

        [Fact]
        public void Horarios_encostados_no_mesmo_dia_sao_aceitos()
        {
            var r = Valido(); r.Horarios.Add(Horario(2, 15, 16));

            _validator.TestValidate(r).ShouldNotHaveValidationErrorFor(x => x.Horarios);
        }

        [Fact]
        public void Mesmo_horario_em_dias_diferentes_e_aceito()
        {
            var r = Valido(); r.Horarios.Add(Horario(4));

            _validator.TestValidate(r).ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Quantidade_e_data_final_juntas_sao_recusadas()
        {
            var r = Valido(); r.DataFinal = new DateOnly(2026, 12, 31);

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x);
        }

        [Fact]
        public void Sem_quantidade_nem_data_final_e_recusado()
        {
            var r = Valido(); r.QuantidadeAulas = null;

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(61)]
        public void Quantidade_fora_de_1_a_60_e_recusada(int quantidade)
        {
            var r = Valido(); r.QuantidadeAulas = quantidade;

            _validator.TestValidate(r).ShouldHaveValidationErrorFor("QuantidadeAulas.Value");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(60)]
        public void Quantidade_nos_limites_e_aceita(int quantidade)
        {
            var r = Valido(); r.QuantidadeAulas = quantidade;

            _validator.TestValidate(r).ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Data_final_antes_da_inicial_e_recusada()
        {
            var r = Valido(); r.QuantidadeAulas = null; r.DataFinal = new DateOnly(2026, 11, 1);

            _validator.TestValidate(r).ShouldHaveValidationErrorFor("DataFinal.Value");
        }

        [Fact]
        public void Turma_e_aluno_juntos_sao_recusados()
        {
            var r = Valido(); r.AlunoId = 3;

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x.AlunoId);
        }

        [Fact]
        public void Sem_turma_o_aluno_e_obrigatorio()
        {
            var r = Valido(); r.TurmaId = null;

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x.AlunoId);
        }

        // specs/093: campo em branco chega como nulo e e recusado em portugues, antes de qualquer calculo.
        private const string LinhaIncompleta = "Preencha o dia da semana, o horario de inicio e o horario de fim de cada linha.";

        [Fact]
        public void Sem_data_inicial_e_recusado()
        {
            var r = Valido(); r.DataInicial = null;

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x.DataInicial)
                .WithErrorMessage("Informe a data do campo \"A partir de\".");
        }

        [Theory]
        [InlineData(null, 14, 15)]
        [InlineData(2, null, 15)]
        [InlineData(2, 14, null)]
        [InlineData(null, null, null)]
        public void Linha_incompleta_e_recusada_com_uma_mensagem(int? dia, int? inicio, int? fim)
        {
            var r = Valido();
            r.Horarios[0] = new HorarioSerieRequest
            {
                DiaSemana = dia,
                HoraInicio = inicio is null ? null : new TimeOnly(inicio.Value, 0),
                HoraFim = fim is null ? null : new TimeOnly(fim.Value, 0),
            };

            var erro = Assert.Single(_validator.TestValidate(r).Errors);

            Assert.Equal(LinhaIncompleta, erro.ErrorMessage);
        }

        [Fact]
        public void Varias_linhas_incompletas_geram_uma_mensagem_so()
        {
            var r = Valido(); r.Horarios.Add(new HorarioSerieRequest()); r.Horarios.Add(new HorarioSerieRequest());

            var erro = Assert.Single(_validator.TestValidate(r).Errors);

            Assert.Equal(LinhaIncompleta, erro.ErrorMessage);
        }

        [Fact]
        public void Domingo_escolhido_e_aceito()
        {
            var r = Valido(); r.Horarios[0] = Horario(0);

            _validator.TestValidate(r).ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Data_final_sem_data_inicial_so_pede_a_inicial()
        {
            var r = Valido(); r.DataInicial = null; r.QuantidadeAulas = null; r.DataFinal = new DateOnly(2026, 12, 31);

            var erro = Assert.Single(_validator.TestValidate(r).Errors);

            Assert.Equal("DataInicial", erro.PropertyName);
        }

        [Fact]
        public void Tudo_em_branco_diz_tudo_o_que_falta_sem_nome_interno()
        {
            var r = new RecorrenciaAulaRequest { Horarios = { new HorarioSerieRequest() } };

            var mensagens = _validator.TestValidate(r).Errors.Select(e => e.ErrorMessage).ToList();

            Assert.Equal(new[]
            {
                "Escolha a materia.",
                "Escolha o aluno (ou uma turma).",
                "Informe a data do campo \"A partir de\".",
                LinhaIncompleta,
                "Informe o numero de aulas ou a data final (apenas um dos dois).",
            }, mensagens);
        }

        [Fact]
        public void Materia_e_obrigatoria()
        {
            var r = Valido(); r.MateriaId = 0;

            _validator.TestValidate(r).ShouldHaveValidationErrorFor(x => x.MateriaId);
        }
    }
}
