using SPI.Application.Alunos.Services;
using SPI.Application.Financeiro.Services;
using SPI.Application.Relatorios.Services;
using SPI.Domain.Entities;
using SPI.Domain.Repositories;
using Xunit;
using Falso = SPI.Application.Tests.Alunos.AlunoServiceCamposEMatriculaTests;

namespace SPI.Application.Tests.Relatorios
{
    // specs/096: revisao de Home, Financeiro e Relatorios.
    public class RevisaoRelatoriosTests
    {
        private static Aluno Ana() => new() { Id = 1, Ra = "R1", Nome = "Ana", Ativo = true, Frequencia = 18 };

        private static IAlunoRepository Repositorio(Aluno aluno, int presencasValidas)
        {
            var (alunos, a) = Falso.Falso<IAlunoRepository>.Criar();
            a.Respostas["ListarAsync"] = _ => Task.FromResult(new List<Aluno> { aluno });
            a.Respostas["ObterPorIdAsync"] = _ => Task.FromResult<Aluno?>(aluno);
            a.Respostas["ContarPresencasValidasAsync"] = _ => Task.FromResult(new Dictionary<int, int> { [aluno.Id] = presencasValidas });
            return alunos;
        }

        [Fact]
        public async Task Ficha_e_lista_mostram_as_presencas_validas_e_nao_o_contador_gravado()
        {
            var aluno = Ana();
            var (turmas, _) = Falso.Falso<ITurmaRepository>.Criar();
            var (senhas, _) = Falso.Falso<SPI.Application.Common.IPasswordHasher>.Criar();
            var servico = new AlunoService(Repositorio(aluno, 7), turmas, senhas);

            Assert.Equal(7, (await servico.ObterPorIdAsync(1)).Frequencia);
            Assert.Equal(7, (await servico.ListarAsync(null, null, null, null)).Single().Frequencia);
            Assert.Equal(18, aluno.Frequencia); // o dado gravado nao e alterado
        }

        [Fact]
        public async Task Relatorio_de_alunos_usa_as_presencas_validas()
        {
            var servico = new RelatorioService(null!, Repositorio(Ana(), 7), null!, null!, null!);

            Assert.Equal(7, (await servico.ObterAlunosAsync(null, null, null)).Single().Frequencia);
        }

        private static async Task<List<(DateOnly Inicio, DateOnly Fim)>> PeriodosDaVisaoGeralAsync(DateOnly? inicio, DateOnly? fim)
        {
            var vistos = new List<(DateOnly, DateOnly)>();
            var (relatorio, r) = Falso.Falso<IRelatorioRepository>.Criar();
            r.Respostas["ObterValorFaturadoNoPeriodoAsync"] = args => { vistos.Add(((DateOnly)args[0]!, (DateOnly)args[1]!)); return Task.FromResult(0m); };
            r.Respostas["ObterValorPagoNoPeriodoAsync"] = args => { vistos.Add(((DateOnly)args[0]!, (DateOnly)args[1]!)); return Task.FromResult(0m); };
            r.Respostas["ObterReceitasPendentesSegregadasAsync"] = _ => Task.FromResult((0m, 0m));
            r.Respostas["ObterDespesasPendentesSegregadasAsync"] = _ => Task.FromResult((0m, 0m));
            r.Respostas["ObterProximasContasAReceberAsync"] = _ => Task.FromResult(new List<Pagamento>());
            r.Respostas["ObterProximasContasAPagarAsync"] = _ => Task.FromResult(new List<ContaPagar>());

            await new FinanceiroService(relatorio).ObterVisaoGeralAsync(inicio, fim);
            return vistos;
        }

        [Fact]
        public async Task Visao_geral_so_com_o_ate_comeca_no_dia_1_do_mes_dele()
        {
            var vistos = await PeriodosDaVisaoGeralAsync(null, new DateOnly(2003, 3, 20));

            Assert.All(vistos, p => Assert.Equal((new DateOnly(2003, 3, 1), new DateOnly(2003, 3, 20)), p));
        }

        [Fact]
        public async Task Visao_geral_com_as_duas_datas_nao_muda()
        {
            var vistos = await PeriodosDaVisaoGeralAsync(new DateOnly(2003, 1, 5), new DateOnly(2003, 3, 20));

            Assert.All(vistos, p => Assert.Equal((new DateOnly(2003, 1, 5), new DateOnly(2003, 3, 20)), p));
        }
    }
}
