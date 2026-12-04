using SPI.Application.Dashboard.Dtos;
using SPI.Application.Dashboard.Services;
using SPI.Application.Pagamentos.Services;
using SPI.Application.Relatorios.Dtos;
using SPI.Domain.Entities;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;

namespace SPI.Application.Relatorios.Services
{
    public class RelatorioService : IRelatorioService
    {
        private readonly IAulaRepository _aulaRepository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly IMateriaRepository _materiaRepository;
        private readonly IRelatorioRepository _relatorioRepository;
        private readonly IPagamentoService _pagamentoService;

        public RelatorioService(
            IAulaRepository aulaRepository,
            IAlunoRepository alunoRepository,
            IMateriaRepository materiaRepository,
            IRelatorioRepository relatorioRepository,
            IPagamentoService pagamentoService)
        {
            _aulaRepository = aulaRepository;
            _alunoRepository = alunoRepository;
            _materiaRepository = materiaRepository;
            _relatorioRepository = relatorioRepository;
            _pagamentoService = pagamentoService;
        }

        public async Task<List<RelatorioAgendaItem>> ObterAgendaAsync(
            DateOnly? inicio, DateOnly? fim, string? status, int? turmaId, int? alunoId, CancellationToken cancellationToken = default)
        {
            var aulas = await _aulaRepository.ListarAsync(status, turmaId, alunoId, inicio, fim, cancellationToken);

            return aulas.Select(MapearAgendaItem).ToList();
        }

        private static RelatorioAgendaItem MapearAgendaItem(Aula a) => new()
        {
            AulaId = a.Id,
            Data = a.DataInicio,
            HoraInicio = a.HoraInicio,
            HoraFim = a.HoraFim,
            Materia = a.Materia.Nome,
            TurmaOuAluno = a.Turma?.Nome ?? $"Individual - {a.AulaAlunos.FirstOrDefault()?.Aluno.Nome ?? "?"}",
            Status = a.Status
        };

        public async Task<RelatorioHistoricoAlunoResponse> ObterHistoricoAlunoAsync(
            int alunoId, DateOnly? inicio, DateOnly? fim, string? status, int? turmaId, CancellationToken cancellationToken = default)
        {
            var aluno = await _alunoRepository.ObterPorIdAsync(alunoId, cancellationToken)
                ?? throw new NaoEncontradoException("Aluno nao encontrado.");

            var aulasBrutas = await _aulaRepository.ListarAsync(status, turmaId, alunoId, inicio, fim, cancellationToken);
            var aulas = aulasBrutas.Select(MapearAgendaItem).ToList();

            // Presencas / aulas realizadas, sempre dentro das mesmas aulas listadas (Estoria 13 e specs/033). Desde a
            // specs/096 o contador gravado no aluno nao entra: ele contava aulas excluidas e passava de 100%.
            var totalRealizadasNoFiltro = aulasBrutas.Count(a => a.Status == "Realizada");
            var presencas = aulasBrutas.Count(a => a.Status == "Realizada" && a.AulaAlunos.Any(aa => aa.AlunoId == alunoId && aa.Presente == true));
            var percentual = totalRealizadasNoFiltro == 0 ? 0m : Math.Round((decimal)presencas / totalRealizadasNoFiltro * 100, 1);

            return new RelatorioHistoricoAlunoResponse
            {
                AlunoId = aluno.Id,
                AlunoNome = aluno.Nome,
                Ra = aluno.Ra,
                PercentualFrequencia = percentual,
                Aulas = aulas
            };
        }

        public async Task<RelatorioPagamentosResponse> ObterPagamentosAsync(
            int? alunoId, DateOnly? inicio, DateOnly? fim, string? status, CancellationToken cancellationToken = default)
        {
            var pagamentos = await _pagamentoService.ListarAsync(alunoId, status, inicio, fim, cancellationToken);

            var itens = pagamentos.Select(p => new RelatorioPagamentoItem
            {
                PagamentoId = p.Id,
                AlunoNome = p.AlunoNome,
                AulaIds = p.AulaIds,
                Valor = p.ValorFinal,
                DataVencimento = p.DataVencimento,
                DataPagamento = p.DataPagamento,
                Status = p.Status
            }).ToList();

            // specs/032: implementacao unica compartilhada com o Dashboard
            // (RelatorioRepository.ObterValorPendenteAsync), em vez de somar
            // em memoria sobre a lista de itens ja mapeada.
            var totalPendente = await _relatorioRepository.ObterValorPendenteAsync(cancellationToken, alunoId, status, inicio, fim);

            return new RelatorioPagamentosResponse
            {
                Itens = itens,
                TotalPendenteConsolidado = totalPendente
            };
        }

        public async Task<RelatorioFinanceiroResponse> ObterFinanceiroAsync(
            DateOnly? inicio, DateOnly? fim, int? formaPagamentoId, int? alunoId, int? turmaId, int? materiaId, CancellationToken cancellationToken = default)
        {
            var pagos = await _relatorioRepository.ListarPagosNoPeriodoAsync(inicio, fim, formaPagamentoId, alunoId, turmaId, materiaId, cancellationToken);
            var totalRecebido = pagos.Sum(p => p.ValorFinal);

            // Sem periodo informado, ListarPagosNoPeriodoAsync nao aplica limite
            // (todo o historico); ObterValorPagoNoPeriodoAsync exige datas, entao
            // usamos o intervalo maximo representavel para manter a mesma semantica.
            var despIni = inicio ?? DateOnly.MinValue;
            var despFim = fim ?? DateOnly.MaxValue;
            var totalPago = await _relatorioRepository.ObterValorPagoNoPeriodoAsync(despIni, despFim, cancellationToken);

            // specs/035: ReceitaPendente respeita os mesmos filtros de alunoId/turmaId/
            // materiaId ja usados acima para TotalRecebido -- DespesaPendente permanece
            // sempre global (Contas a Pagar nao tem vinculo com aluno/turma/materia).
            var (receitaAVencer, receitaAtrasada) = await _relatorioRepository.ObterReceitasPendentesSegregadasAsync(
                cancellationToken, turmaId, materiaId, alunoId);
            var (despesaAVencer, despesaAtrasada) = await _relatorioRepository.ObterDespesasPendentesSegregadasAsync(cancellationToken);
            var receitaPendente = receitaAVencer + receitaAtrasada;
            var despesaPendente = despesaAVencer + despesaAtrasada;

            var saldoRealizado = totalRecebido - totalPago;

            return new RelatorioFinanceiroResponse
            {
                TotalRecebido = totalRecebido,
                TotalPago = totalPago,
                SaldoRealizado = saldoRealizado,
                ReceitaPendente = receitaPendente,
                DespesaPendente = despesaPendente,
                SaldoPrevisto = saldoRealizado + (receitaPendente - despesaPendente),
                PorFormaPagamento = pagos
                    .GroupBy(p => p.FormaPagamento?.Forma ?? "—")
                    .Select(g => new RelatorioFinanceiroItem { Chave = g.Key, Total = g.Sum(p => p.ValorFinal) })
                    .OrderByDescending(i => i.Total)
                    .ToList(),
                PorAluno = AgruparPorAluno(pagos),
                // specs/029: turma da(s) Aula(s) efetivamente cobertas pelo
                // pagamento (via PagamentoAula), nao mais a lista generica de
                // turmas do Aluno -- ver DeterminarGrupoTurma.
                PorTurma = AgruparPorTurma(pagos)
            };
        }

        private static List<RelatorioFinanceiroItem> AgruparPorAluno(IEnumerable<Pagamento> pagos) =>
            Rotular(pagos
                .GroupBy(p => p.AlunoId)
                .Select(g => (g.First().Aluno.Nome, $"RA {g.First().Aluno.Ra}", g.Sum(p => p.ValorFinal))));

        private static List<RelatorioFinanceiroItem> AgruparPorTurma(IEnumerable<Pagamento> pagos) =>
            Rotular(pagos
                .GroupBy(DeterminarGrupoTurma)
                .Select(g => (g.Key.Nome, $"turma {g.Key.TurmaId}", g.Sum(p => p.ValorFinal))));

        // specs/096: o grupo e o registro, nao o nome; quando dois tem o mesmo nome, a marca os distingue.
        private static List<RelatorioFinanceiroItem> Rotular(IEnumerable<(string Nome, string Marca, decimal Total)> grupos)
        {
            var lista = grupos.ToList();
            var repetidos = lista.GroupBy(g => g.Nome).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();

            return lista
                .Select(g => new RelatorioFinanceiroItem { Chave = repetidos.Contains(g.Nome) ? $"{g.Nome} ({g.Marca})" : g.Nome, Total = g.Total })
                .OrderByDescending(i => i.Total)
                .ToList();
        }

        // specs/029: determina o grupo "Por Turma" de um pagamento a partir das
        // turmas das aulas que ele efetivamente cobre (Pagamento -> PagamentoAula
        // -> Aula.TurmaId), nao da lista geral de turmas do aluno. "Sem aula
        // vinculada" quando o pagamento nao cobre aula nenhuma -- mensalidade, plano,
        // pacote, lancamento manual (specs/096); "Atendimento particular" quando as
        // aulas cobertas nao tem turma; "Multiplas turmas" quando pertencem a mais de
        // uma turma distinta, ou combinam turma com aula sem turma.
        private static (int? TurmaId, string Nome) DeterminarGrupoTurma(Pagamento pagamento)
        {
            var aulas = pagamento.PagamentosAula.Select(pa => pa.Aula).ToList();
            if (aulas.Count == 0)
            {
                return (null, "Sem aula vinculada");
            }

            var turmasDistintas = aulas
                .Where(a => a.TurmaId.HasValue)
                .Select(a => a.TurmaId!.Value)
                .Distinct()
                .ToList();
            var temAulaSemTurma = aulas.Any(a => !a.TurmaId.HasValue);

            if (turmasDistintas.Count == 0)
            {
                return (null, "Atendimento particular");
            }

            if (turmasDistintas.Count == 1 && !temAulaSemTurma)
            {
                return (turmasDistintas[0], aulas.First(a => a.TurmaId == turmasDistintas[0]).Turma!.Nome);
            }

            return (null, "Múltiplas turmas");
        }

        // Sprint 3 da evolucao do Financeiro: mesmos indicadores do Dashboard
        // (DashboardService.ObterIndicadoresFinanceirosAsync), so que aceitando
        // turma/materia/aluno -- filtros que so se aplicam ao lado da receita
        // (ver AplicarFiltroReceita em RelatorioRepository). Despesa (Contas a
        // Pagar) nunca e filtrada por esses criterios: nao tem ligacao com
        // aluno/turma/materia no dominio.
        public async Task<IndicadoresFinanceirosFiltradosResponse> ObterIndicadoresFinanceirosAsync(
            DateOnly? inicio, DateOnly? fim, int? turmaId, int? materiaId, int? alunoId, CancellationToken cancellationToken = default)
        {
            var hoje = DateOnly.FromDateTime(DateTime.Now);
            // specs/096: mesma resolucao de periodo da Home (so o "ate" comeca no dia 1 do mes dele).
            var (periodoInicio, periodoFim) = DashboardService.ResolverPeriodo(inicio, fim, hoje);

            var valorFaturado = await _relatorioRepository.ObterValorFaturadoNoPeriodoAsync(
                periodoInicio, periodoFim, cancellationToken, turmaId, materiaId, alunoId);

            // Inadimplencia = valor ainda pendente e ja vencido, em % do total das contas (nao
            // canceladas) com vencimento no periodo; zero quando nao ha conta no periodo.
            var (totalVencido, valorInadimplente) = await _relatorioRepository.ObterInadimplenciaNoPeriodoAsync(
                periodoInicio, periodoFim, cancellationToken, turmaId, materiaId, alunoId);
            var taxaInadimplencia = totalVencido == 0 ? 0m : Math.Round(valorInadimplente / totalVencido * 100, 1);

            // Prazo medio de atraso = media de dias entre o vencimento e o pagamento dos que foram
            // pagos depois de vencer; sem nenhum pago em atraso, fica vazio (nao zero).
            var atrasos = await _relatorioRepository.ObterPagamentosComAtrasoNoPeriodoAsync(
                periodoInicio, periodoFim, cancellationToken, turmaId, materiaId, alunoId);
            decimal? prazoMedioAtraso = atrasos.Count == 0
                ? null
                : Math.Round((decimal)atrasos.Average(a => a.DataPagamento.DayNumber - a.DataVencimento.DayNumber), 1);

            // Despesa nunca e filtrada (ver comentario acima da assinatura).
            var valorPago = await _relatorioRepository.ObterValorPagoNoPeriodoAsync(periodoInicio, periodoFim, cancellationToken);
            var fluxoCaixaOperacional = valorFaturado - valorPago;

            var entradas = await _relatorioRepository.ObterEntradasPorDiaDoMesAsync(
                periodoInicio, periodoFim, cancellationToken, turmaId, materiaId, alunoId);
            var saidas = await _relatorioRepository.ObterSaidasPorDiaDoMesAsync(periodoInicio, periodoFim, cancellationToken);
            var maiorEntrada = entradas.OrderByDescending(x => x.Valor).Cast<(int Dia, decimal Valor)?>().FirstOrDefault();
            var maiorSaida = saidas.OrderByDescending(x => x.Valor).Cast<(int Dia, decimal Valor)?>().FirstOrDefault();

            var indicadores = new IndicadoresFinanceirosResponse
            {
                TaxaInadimplenciaPercentual = taxaInadimplencia,
                PrazoMedioAtrasoDias = prazoMedioAtraso,
                FluxoCaixaOperacional = fluxoCaixaOperacional,
                GargaloCaixa = new GargaloCaixaResponse
                {
                    DiaMaiorEntrada = maiorEntrada?.Dia,
                    ValorMaiorEntrada = maiorEntrada?.Valor ?? 0,
                    DiaMaiorSaida = maiorSaida?.Dia,
                    ValorMaiorSaida = maiorSaida?.Valor ?? 0
                }
            };

            // Serie fixa dos ultimos 6 meses (o mes corrente e os 5 anteriores), do mais antigo para o
            // mais novo; ela nao acompanha o periodo escolhido, so os filtros de receita.
            var fluxoCaixaMensal = new List<FluxoCaixaMensalItem>();
            for (var i = 5; i >= 0; i--)
            {
                var mesInicio = new DateOnly(hoje.Year, hoje.Month, 1).AddMonths(-i);
                var mesFim = mesInicio.AddMonths(1).AddDays(-1);

                var mesEntradas = await _relatorioRepository.ObterValorFaturadoNoPeriodoAsync(
                    mesInicio, mesFim, cancellationToken, turmaId, materiaId, alunoId);
                var mesSaidas = await _relatorioRepository.ObterValorPagoNoPeriodoAsync(mesInicio, mesFim, cancellationToken);

                fluxoCaixaMensal.Add(new FluxoCaixaMensalItem
                {
                    Ano = mesInicio.Year,
                    Mes = mesInicio.Month,
                    Entradas = mesEntradas,
                    Saidas = mesSaidas,
                    Saldo = mesEntradas - mesSaidas
                });
            }

            // specs/022: lancamentos individuais que substituem o card "Gargalo
            // de caixa" na tela -- mesmo periodo/filtros das consultas acima.
            var lancamentosEntrada = await _relatorioRepository.ListarEntradasNoPeriodoAsync(
                periodoInicio, periodoFim, cancellationToken, turmaId, materiaId, alunoId);
            var lancamentosSaida = await _relatorioRepository.ListarSaidasNoPeriodoAsync(periodoInicio, periodoFim, cancellationToken);

            var lancamentos = lancamentosEntrada
                .Select(e => new LancamentoIndicadorItem
                {
                    Id = e.Id,
                    Tipo = "Entrada",
                    Descricao = string.IsNullOrWhiteSpace(e.Descricao) ? e.AlunoNome : e.Descricao,
                    DataVencimento = e.DataVencimento,
                    Valor = e.Valor,
                    Status = e.Status
                })
                .Concat(lancamentosSaida.Select(s => new LancamentoIndicadorItem
                {
                    Id = s.Id,
                    Tipo = "Saida",
                    Descricao = string.IsNullOrWhiteSpace(s.Descricao)
                        ? (string.IsNullOrWhiteSpace(s.Favorecido) ? s.CategoriaNome : s.Favorecido)
                        : s.Descricao,
                    DataVencimento = s.DataVencimento,
                    Valor = s.Valor,
                    Status = s.Status
                }))
                .OrderByDescending(l => l.DataVencimento)
                .ToList();

            return new IndicadoresFinanceirosFiltradosResponse { Indicadores = indicadores, FluxoCaixaMensal = fluxoCaixaMensal, Lancamentos = lancamentos };
        }

        public async Task<RelatorioPeriodoAgendaResponse> ObterPeriodoAgendaAsync(
            DateOnly inicio, DateOnly fim, int? turmaId, int? materiaId, CancellationToken cancellationToken = default)
        {
            var porDia = await _relatorioRepository.ContarAulasPorDiaAsync(inicio, fim, turmaId, materiaId, cancellationToken);
            var (agendadas, realizadas, canceladas) = await _relatorioRepository.ContarAulasPorStatusAsync(inicio, fim, turmaId, materiaId, cancellationToken);

            var total = agendadas + realizadas + canceladas;
            var taxaOcupacao = total == 0 ? 0m : Math.Round((decimal)realizadas / total * 100, 1);

            return new RelatorioPeriodoAgendaResponse
            {
                AulasPorDia = porDia.Select(x => new AulasPorDiaItem { Data = x.Data, Quantidade = x.Quantidade }).ToList(),
                TotalAgendadas = agendadas,
                TotalRealizadas = realizadas,
                TotalCanceladas = canceladas,
                TaxaOcupacao = taxaOcupacao
            };
        }

        public async Task<List<RelatorioAlunoItem>> ObterAlunosAsync(
            string? nome, int? turmaId, bool? ativo, CancellationToken cancellationToken = default)
        {
            var alunos = await _alunoRepository.ListarAsync(nome, ra: null, turmaId, ativo, cancellationToken);

            var presencas = await _alunoRepository.ContarPresencasValidasAsync(alunos.Select(a => a.Id).ToList(), cancellationToken);

            return alunos.Select(a => new RelatorioAlunoItem
            {
                Id = a.Id,
                Nome = a.Nome,
                Ra = a.Ra,
                TelefoneAluno = a.TelefoneAluno,
                TelefoneResponsavel = a.TelefoneResponsavel,
                EmailResponsavel = a.EmailResponsavel,
                Turmas = a.AlunosTurma.Select(at => at.Turma.Nome).ToList(),
                ValorAula = a.ValorAula,
                Frequencia = presencas.GetValueOrDefault(a.Id),
                Ativo = a.Ativo
            }).ToList();
        }

        public async Task<List<RelatorioMateriaItem>> ObterMateriasAsync(
            string? nivel, DateOnly? inicio, DateOnly? fim, CancellationToken cancellationToken = default)
        {
            var materias = await _materiaRepository.ListarAsync(nome: null, nivel, ativo: null, cancellationToken);
            var itens = new List<RelatorioMateriaItem>();

            foreach (var materia in materias)
            {
                itens.Add(new RelatorioMateriaItem
                {
                    Id = materia.Id,
                    Nome = materia.Nome,
                    Descricao = materia.Descricao,
                    Nivel = materia.Nivel,
                    QtdAulasNoPeriodo = await _relatorioRepository.ContarAulasDaMateriaNoPeriodoAsync(materia.Id, inicio, fim, cancellationToken),
                    QtdAlunosAtendidos = await _relatorioRepository.ContarAlunosAtendidosDaMateriaNoPeriodoAsync(materia.Id, inicio, fim, cancellationToken)
                });
            }

            return itens;
        }
    }
}
