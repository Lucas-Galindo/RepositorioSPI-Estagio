using SPI.Application.Dashboard.Services;
using SPI.Application.Financeiro.Dtos;
using SPI.Domain.Repositories;

namespace SPI.Application.Financeiro.Services
{
    // Visao Geral Financeira (evolucao do Financeiro, Sprint 7): consolida
    // Contas a Receber e Contas a Pagar numa unica leitura. Nao duplica os
    // indicadores do Dashboard (Estoria 11) -- reaproveita as mesmas consultas
    // agregadas do IRelatorioRepository, so que combinando receita e despesa.
    public class FinanceiroService : IFinanceiroService
    {
        private const int DiasProximosVencimentos = 7;

        private readonly IRelatorioRepository _relatorioRepository;

        public FinanceiroService(IRelatorioRepository relatorioRepository)
        {
            _relatorioRepository = relatorioRepository;
        }

        public async Task<VisaoGeralFinanceiraResponse> ObterVisaoGeralAsync(
            DateOnly? periodoInicio,
            DateOnly? periodoFim,
            CancellationToken cancellationToken = default,
            string? turmaNome = null,
            string? materiaNome = null,
            string? alunoBusca = null)
        {
            // Mesma resolucao de periodo do Dashboard (Estoria 11): sem datas, o mes corrente; so com o "ate",
            // do dia 1 do mes dele (specs/096 -- antes o "ate" antigo formava um periodo vazio).
            var hoje = DateOnly.FromDateTime(DateTime.Now);
            var (inicio, fim) = DashboardService.ResolverPeriodo(periodoInicio, periodoFim, hoje);

            // Os filtros de turma/materia/aluno valem so para a receita; despesa (contas a pagar)
            // nao tem ligacao com aluno, turma ou materia e nunca e filtrada.
            var recebidoNoPeriodo = await _relatorioRepository.ObterValorFaturadoNoPeriodoAsync(
                inicio, fim, cancellationToken, turmaNome: turmaNome, materiaNome: materiaNome, alunoBusca: alunoBusca);
            var pagoNoPeriodo = await _relatorioRepository.ObterValorPagoNoPeriodoAsync(inicio, fim, cancellationToken);
            var (aReceber, receitaAtrasada) = await _relatorioRepository.ObterReceitasPendentesSegregadasAsync(
                cancellationToken, turmaNome: turmaNome, materiaNome: materiaNome, alunoBusca: alunoBusca);
            var (aPagar, despesaAtrasada) = await _relatorioRepository.ObterDespesasPendentesSegregadasAsync(cancellationToken);

            var proximasReceber = await _relatorioRepository.ObterProximasContasAReceberAsync(
                DiasProximosVencimentos, cancellationToken, turmaNome, materiaNome, alunoBusca);
            var proximasPagar = await _relatorioRepository.ObterProximasContasAPagarAsync(DiasProximosVencimentos, cancellationToken);

            // Uma lista so, com o que vence a receber e a pagar, da data mais proxima para a mais distante.
            var proximosVencimentos = proximasReceber
                .Select(p => new ProximoVencimentoItem
                {
                    Tipo = "Receber",
                    Descricao = p.Descricao ?? p.Aluno.Nome,
                    DataVencimento = p.DataVencimento,
                    Valor = p.ValorFinal
                })
                .Concat(proximasPagar.Select(c => new ProximoVencimentoItem
                {
                    Tipo = "Pagar",
                    Descricao = c.Descricao,
                    DataVencimento = c.DataVencimento,
                    Valor = c.Valor
                }))
                .OrderBy(i => i.DataVencimento)
                .ToList();

            return new VisaoGeralFinanceiraResponse
            {
                Receitas = new ReceitasResumo
                {
                    Recebido = recebidoNoPeriodo,
                    AReceber = aReceber,
                    Atrasado = receitaAtrasada
                },
                Despesas = new DespesasResumo
                {
                    Pago = pagoNoPeriodo,
                    APagar = aPagar,
                    Atrasado = despesaAtrasada
                },
                Resultado = new ResultadoResumo
                {
                    SaldoRealizado = recebidoNoPeriodo - pagoNoPeriodo,
                    SaldoPrevisto = (recebidoNoPeriodo + aReceber + receitaAtrasada) - (pagoNoPeriodo + aPagar + despesaAtrasada)
                },
                ProximosVencimentos = proximosVencimentos
            };
        }
    }
}
