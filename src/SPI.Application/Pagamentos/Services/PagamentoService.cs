using Microsoft.AspNetCore.Http;
using SPI.Application.Anexos.Dtos;
using SPI.Application.Anexos.Services;
using SPI.Application.Common;
using SPI.Application.Pagamentos.Dtos;
using SPI.Domain.Entities;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;

namespace SPI.Application.Pagamentos.Services
{
    public class PagamentoService : IPagamentoService
    {
        private readonly IPagamentoRepository _pagamentoRepository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly IFormaPagamentoRepository _formaPagamentoRepository;
        private readonly ICategoriaReceitaRepository _categoriaReceitaRepository;
        private readonly IAulaRepository _aulaRepository;

        public PagamentoService(
            IPagamentoRepository pagamentoRepository,
            IAlunoRepository alunoRepository,
            IFormaPagamentoRepository formaPagamentoRepository,
            ICategoriaReceitaRepository categoriaReceitaRepository,
            IAulaRepository aulaRepository)
        {
            _pagamentoRepository = pagamentoRepository;
            _alunoRepository = alunoRepository;
            _formaPagamentoRepository = formaPagamentoRepository;
            _categoriaReceitaRepository = categoriaReceitaRepository;
            _aulaRepository = aulaRepository;
        }

        public async Task<List<PagamentoResponse>> ListarAsync(
            int? alunoId,
            string? status,
            DateOnly? vencimentoInicio,
            DateOnly? vencimentoFim,
            CancellationToken cancellationToken = default)
        {
            // "Atrasado" nao e persistido: e um Pendente cuja DataVencimento ja passou
            // (ver 02_criacao_tabelas.sql). Ao filtrar por Atrasado, buscamos os
            // Pendentes e deixamos o Mapear calcular/expor o status efetivo.
            // specs/088: tambem os antigos gravados como "Atrasado"; quem decide e o status efetivo, abaixo.
            var statusConsulta = status == "Atrasado" ? null : status;

            var pagamentos = await _pagamentoRepository.ListarAsync(alunoId, statusConsulta, vencimentoInicio, vencimentoFim, cancellationToken);
            var mapeados = pagamentos.Select(Mapear);

            return status == "Atrasado"
                ? mapeados.Where(p => p.Status == "Atrasado").ToList()
                : mapeados.ToList();
        }

        public async Task<PagamentoResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var pagamento = await _pagamentoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Pagamento nao encontrado.");

            return Mapear(pagamento);
        }

        public async Task<PagamentoResponse> RegistrarAsync(RegistrarPagamentoRequest request, CancellationToken cancellationToken = default)
        {
            // Primeiro confirma que tudo o que o pagamento referencia existe (aluno, forma, categoria
            // e cada aula); so depois grava, para nao deixar um pagamento parcial por um id invalido.
            if (await _alunoRepository.ObterPorIdAsync(request.AlunoId, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Aluno nao encontrado.");
            }

            if (await _formaPagamentoRepository.ObterPorIdAsync(request.FormaPagamentoId, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Forma de pagamento nao encontrada.");
            }

            if (request.CategoriaReceitaId.HasValue
                && await _categoriaReceitaRepository.ObterPorIdAsync(request.CategoriaReceitaId.Value, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Categoria de receita nao encontrada.");
            }

            // specs/088: cada aula uma vez, do proprio aluno e ainda nao cobrada em conta nao cancelada.
            var aulaIds = request.AulaIds.Distinct().ToList();
            var aulas = new List<Aula>();
            foreach (var aulaId in aulaIds)
            {
                var aula = await _aulaRepository.ObterPorIdAsync(aulaId, cancellationToken)
                    ?? throw new NaoEncontradoException($"Aula {aulaId} nao encontrada.");
                if (!aula.AulaAlunos.Any(aa => aa.AlunoId == request.AlunoId))
                {
                    throw new ConflitoException($"A aula de {aula.DataInicio:dd/MM/yyyy} nao e deste aluno.");
                }

                aulas.Add(aula);
            }

            if (aulaIds.Count > 0)
            {
                var cobradas = await _pagamentoRepository.ListarAulasJaCobradasAsync(request.AlunoId, aulaIds, cancellationToken);
                if (cobradas.Count > 0)
                {
                    var datas = string.Join(", ", aulas.Where(a => cobradas.Contains(a.Id)).Select(a => a.DataInicio.ToString("dd/MM/yyyy")));
                    throw new ConflitoException($"Ja existe conta a receber para a(s) aula(s) de {datas}.");
                }
            }

            var pagamento = new Pagamento
            {
                AlunoId = request.AlunoId,
                Descricao = request.Descricao,
                CategoriaReceitaId = request.CategoriaReceitaId,
                FormaPagamentoId = request.FormaPagamentoId,
                DataVencimento = request.DataVencimento,
                Competencia = request.Competencia,
                ValorFinal = request.ValorFinal,
                Status = request.Status,
                Observacoes = request.Observacoes,
                // Pagamento ja registrado como pago nasce com a data de pagamento de hoje (em UTC);
                // nos demais status ela fica vazia ate a baixa (ver AtualizarStatusAsync).
                DataPagamento = request.Status == "Pago" ? DateOnly.FromDateTime(DateTime.Now) : null,
                // specs/088: a conta e as aulas dela entram num unico salvamento (tudo ou nada).
                PagamentosAula = aulaIds.Select(aulaId => new PagamentoAula { AulaId = aulaId }).ToList()
            };

            await _pagamentoRepository.AdicionarAsync(pagamento, cancellationToken);
            await _pagamentoRepository.SalvarAlteracoesAsync(cancellationToken);

            var pagamentoCompleto = await _pagamentoRepository.ObterPorIdAsync(pagamento.Id, cancellationToken);
            return Mapear(pagamentoCompleto!);
        }

        public async Task<PagamentoResponse> AtualizarAsync(int id, AtualizarPagamentoRequest request, CancellationToken cancellationToken = default)
        {
            var pagamento = await _pagamentoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Pagamento nao encontrado.");

            if (request.FormaPagamentoId.HasValue
                && await _formaPagamentoRepository.ObterPorIdAsync(request.FormaPagamentoId.Value, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Forma de pagamento nao encontrada.");
            }

            if (request.CategoriaReceitaId.HasValue
                && await _categoriaReceitaRepository.ObterPorIdAsync(request.CategoriaReceitaId.Value, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Categoria de receita nao encontrada.");
            }

            // specs/088: conta paga ou cancelada so muda descricao, categoria e observacoes. O formulario reenvia tudo, entao
            // so e recusado o que mudaria de fato.
            if (pagamento.Status is "Pago" or "Cancelado"
                && ((request.ValorFinal is { } valor && valor != pagamento.ValorFinal)
                    || (request.DataVencimento is { } vencimento && vencimento != pagamento.DataVencimento)
                    || (request.FormaPagamentoId is { } forma && forma != pagamento.FormaPagamentoId)
                    || (request.Competencia is { } competencia
                        && (pagamento.Competencia?.Year != competencia.Year || pagamento.Competencia?.Month != competencia.Month))))
            {
                throw new ConflitoException(
                    "Conta paga ou cancelada: volte a conta para Pendente antes de mudar valor, vencimento, forma de pagamento ou competencia.");
            }

            // Campos nao informados no request mantem o valor atual; texto enviado vazio e apagado (specs/088).
            pagamento.Descricao = TextoOpcional.Aplicar(request.Descricao, pagamento.Descricao);
            pagamento.CategoriaReceitaId = request.CategoriaReceitaId ?? pagamento.CategoriaReceitaId;
            pagamento.FormaPagamentoId = request.FormaPagamentoId ?? pagamento.FormaPagamentoId;
            pagamento.DataVencimento = request.DataVencimento ?? pagamento.DataVencimento;
            pagamento.ValorFinal = request.ValorFinal ?? pagamento.ValorFinal;
            pagamento.Competencia = request.Competencia ?? pagamento.Competencia;
            pagamento.Observacoes = TextoOpcional.Aplicar(request.Observacoes, pagamento.Observacoes);

            await _pagamentoRepository.SalvarAlteracoesAsync(cancellationToken);

            var pagamentoAtualizado = await _pagamentoRepository.ObterPorIdAsync(id, cancellationToken);
            return Mapear(pagamentoAtualizado!);
        }

        public async Task<PagamentoResponse> AtualizarStatusAsync(int id, AtualizarStatusPagamentoRequest request, CancellationToken cancellationToken = default)
        {
            if (await _pagamentoRepository.ObterPorIdAsync(id, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Pagamento nao encontrado.");
            }

            // sp_atualizar_status_pagamento ja preenche data_pagamento
            // automaticamente quando o novo status e 'Pago'.
            await _pagamentoRepository.AtualizarStatusViaProcedureAsync(id, request.Status, cancellationToken);

            var pagamentoAtualizado = await _pagamentoRepository.ObterPorIdAsync(id, cancellationToken);

            // specs/088: a procedure so PREENCHE a data ao pagar; ao desfazer, ela e apagada aqui.
            if (request.Status != "Pago" && pagamentoAtualizado!.DataPagamento is not null)
            {
                pagamentoAtualizado.DataPagamento = null;
                await _pagamentoRepository.SalvarAlteracoesAsync(cancellationToken);
            }

            return Mapear(pagamentoAtualizado!);
        }

        public async Task<AnexoResponse> AnexarArquivoAsync(int id, IFormFile arquivo, CancellationToken cancellationToken = default)
        {
            var pagamento = await _pagamentoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Pagamento nao encontrado.");

            using var stream = new MemoryStream();
            await arquivo.CopyToAsync(stream, cancellationToken);

            pagamento.ArquivoConteudo = stream.ToArray();
            pagamento.ArquivoNomeOriginal = AnexoValidator.NomeSeguro(arquivo.FileName);
            pagamento.ArquivoTipoMime = AnexoValidator.TipoPeloConteudo(pagamento.ArquivoConteudo) ?? "application/octet-stream";
            pagamento.ArquivoTamanhoBytes = (int)arquivo.Length;
            pagamento.ArquivoDataUpload = DateTime.UtcNow;

            await _pagamentoRepository.SalvarAlteracoesAsync(cancellationToken);

            return new AnexoResponse
            {
                NomeOriginal = pagamento.ArquivoNomeOriginal,
                TipoMime = pagamento.ArquivoTipoMime,
                TamanhoBytes = pagamento.ArquivoTamanhoBytes.Value,
                DataUpload = pagamento.ArquivoDataUpload.Value
            };
        }

        public async Task<(byte[] Conteudo, string TipoMime, string NomeOriginal)?> ObterArquivoAsync(int id, CancellationToken cancellationToken = default)
        {
            var pagamento = await _pagamentoRepository.ObterPorIdAsync(id, cancellationToken);
            if (pagamento?.ArquivoConteudo is null)
            {
                return null;
            }

            return (pagamento.ArquivoConteudo, AnexoValidator.TipoPeloConteudo(pagamento.ArquivoConteudo) ?? "application/octet-stream", pagamento.ArquivoNomeOriginal!);
        }

        private static PagamentoResponse Mapear(Pagamento pagamento)
        {
            var statusEfetivo = pagamento.StatusEfetivo(DateOnly.FromDateTime(DateTime.Now));

            return new PagamentoResponse
            {
                Id = pagamento.Id,
                AlunoId = pagamento.AlunoId,
                AlunoNome = pagamento.Aluno.Nome,
                Descricao = pagamento.Descricao,
                CategoriaReceitaId = pagamento.CategoriaReceitaId,
                CategoriaReceitaNome = pagamento.CategoriaReceita?.Nome,
                FormaPagamentoId = pagamento.FormaPagamentoId,
                FormaPagamentoNome = pagamento.FormaPagamento?.Forma,
                DataVencimento = pagamento.DataVencimento,
                DataPagamento = pagamento.DataPagamento,
                Competencia = pagamento.Competencia,
                ValorFinal = pagamento.ValorFinal,
                Observacoes = pagamento.Observacoes,
                Status = statusEfetivo,
                AulaIds = pagamento.PagamentosAula.Select(pa => pa.AulaId).ToList(),
                Anexo = pagamento.ArquivoConteudo is not null
                    ? new AnexoResponse
                    {
                        NomeOriginal = pagamento.ArquivoNomeOriginal!,
                        TipoMime = pagamento.ArquivoTipoMime!,
                        TamanhoBytes = pagamento.ArquivoTamanhoBytes!.Value,
                        DataUpload = pagamento.ArquivoDataUpload!.Value
                    }
                    : null
            };
        }
    }
}
