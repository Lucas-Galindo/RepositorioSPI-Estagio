using Microsoft.AspNetCore.Http;
using SPI.Application.Anexos.Dtos;
using SPI.Application.Anexos.Services;
using SPI.Application.Common;
using SPI.Application.ContasPagar.Dtos;
using SPI.Domain.Entities;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;

namespace SPI.Application.ContasPagar.Services
{
    public class ContaPagarService : IContaPagarService
    {
        private readonly IContaPagarRepository _contaPagarRepository;
        private readonly ICategoriaDespesaRepository _categoriaDespesaRepository;
        private readonly IFormaPagamentoRepository _formaPagamentoRepository;

        public ContaPagarService(
            IContaPagarRepository contaPagarRepository,
            ICategoriaDespesaRepository categoriaDespesaRepository,
            IFormaPagamentoRepository formaPagamentoRepository)
        {
            _contaPagarRepository = contaPagarRepository;
            _categoriaDespesaRepository = categoriaDespesaRepository;
            _formaPagamentoRepository = formaPagamentoRepository;
        }

        public async Task<List<ContaPagarResponse>> ListarAsync(
            int? categoriaDespesaId,
            string? status,
            string? favorecido,
            DateOnly? vencimentoInicio,
            DateOnly? vencimentoFim,
            CancellationToken cancellationToken = default)
        {
            // "Atrasado" nao e persistido: e um Pendente cuja DataVencimento ja passou
            // (mesma convencao de Pagamento). Ao filtrar por Atrasado, buscamos os
            // Pendentes e deixamos o Mapear calcular/expor o status efetivo.
            // specs/089: tambem os antigos gravados como "Atrasado"; quem decide e o status efetivo, abaixo.
            var statusConsulta = status == "Atrasado" ? null : status;

            var contas = await _contaPagarRepository.ListarAsync(categoriaDespesaId, statusConsulta, favorecido, vencimentoInicio, vencimentoFim, cancellationToken);
            var mapeadas = contas.Select(Mapear);

            return status == "Atrasado"
                ? mapeadas.Where(c => c.Status == "Atrasado").ToList()
                : mapeadas.ToList();
        }

        public async Task<ContaPagarResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var contaPagar = await _contaPagarRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Conta a pagar nao encontrada.");

            return Mapear(contaPagar);
        }

        public async Task<ContaPagarResponse> RegistrarAsync(RegistrarContaPagarRequest request, CancellationToken cancellationToken = default)
        {
            if (await _categoriaDespesaRepository.ObterPorIdAsync(request.CategoriaDespesaId, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Categoria de despesa nao encontrada.");
            }

            if (request.FormaPagamentoId.HasValue
                && await _formaPagamentoRepository.ObterPorIdAsync(request.FormaPagamentoId.Value, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Forma de pagamento nao encontrada.");
            }

            var contaPagar = new ContaPagar
            {
                Descricao = request.Descricao,
                CategoriaDespesaId = request.CategoriaDespesaId,
                Favorecido = request.Favorecido,
                Valor = request.Valor,
                Competencia = request.Competencia,
                DataVencimento = request.DataVencimento,
                FormaPagamentoId = request.FormaPagamentoId,
                Observacoes = request.Observacoes,
                Status = request.Status,
                DataPagamento = request.Status == "Pago" ? DateOnly.FromDateTime(DateTime.Now) : null
            };

            await _contaPagarRepository.AdicionarAsync(contaPagar, cancellationToken);
            await _contaPagarRepository.SalvarAlteracoesAsync(cancellationToken);

            var contaPagarCompleta = await _contaPagarRepository.ObterPorIdAsync(contaPagar.Id, cancellationToken);
            return Mapear(contaPagarCompleta!);
        }

        public async Task<ContaPagarResponse> AtualizarAsync(int id, AtualizarContaPagarRequest request, CancellationToken cancellationToken = default)
        {
            var contaPagar = await _contaPagarRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Conta a pagar nao encontrada.");

            if (request.CategoriaDespesaId.HasValue
                && await _categoriaDespesaRepository.ObterPorIdAsync(request.CategoriaDespesaId.Value, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Categoria de despesa nao encontrada.");
            }

            if (request.FormaPagamentoId.HasValue
                && await _formaPagamentoRepository.ObterPorIdAsync(request.FormaPagamentoId.Value, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Forma de pagamento nao encontrada.");
            }

            ContaEncerrada.GarantirSemMudanca(contaPagar.Status,
                request.Valor, contaPagar.Valor,
                request.DataVencimento, contaPagar.DataVencimento,
                request.FormaPagamentoId, contaPagar.FormaPagamentoId,
                request.Competencia, contaPagar.Competencia);

            // Campos nao informados no request mantem o valor atual; texto enviado vazio e apagado (specs/089).
            contaPagar.Descricao = request.Descricao ?? contaPagar.Descricao;
            contaPagar.CategoriaDespesaId = request.CategoriaDespesaId ?? contaPagar.CategoriaDespesaId;
            contaPagar.Favorecido = TextoOpcional.Aplicar(request.Favorecido, contaPagar.Favorecido);
            contaPagar.Valor = request.Valor ?? contaPagar.Valor;
            contaPagar.Competencia = request.Competencia ?? contaPagar.Competencia;
            contaPagar.DataVencimento = request.DataVencimento ?? contaPagar.DataVencimento;
            contaPagar.FormaPagamentoId = request.FormaPagamentoId ?? contaPagar.FormaPagamentoId;
            contaPagar.Observacoes = TextoOpcional.Aplicar(request.Observacoes, contaPagar.Observacoes);

            await _contaPagarRepository.SalvarAlteracoesAsync(cancellationToken);

            var contaPagarAtualizada = await _contaPagarRepository.ObterPorIdAsync(id, cancellationToken);
            return Mapear(contaPagarAtualizada!);
        }

        public async Task<ContaPagarResponse> AtualizarStatusAsync(int id, AtualizarStatusContaPagarRequest request, CancellationToken cancellationToken = default)
        {
            if (await _contaPagarRepository.ObterPorIdAsync(id, cancellationToken) is null)
            {
                throw new NaoEncontradoException("Conta a pagar nao encontrada.");
            }

            // sp_atualizar_status_conta_pagar ja preenche data_pagamento
            // automaticamente quando o novo status e 'Pago'.
            await _contaPagarRepository.AtualizarStatusViaProcedureAsync(id, request.Status, cancellationToken);

            var contaPagarAtualizada = await _contaPagarRepository.ObterPorIdAsync(id, cancellationToken);

            // specs/089: a procedure so PREENCHE a data ao pagar; ao desfazer, ela e apagada aqui.
            if (request.Status != "Pago" && contaPagarAtualizada!.DataPagamento is not null)
            {
                contaPagarAtualizada.DataPagamento = null;
                await _contaPagarRepository.SalvarAlteracoesAsync(cancellationToken);
            }

            return Mapear(contaPagarAtualizada!);
        }

        public async Task<AnexoResponse> AnexarArquivoAsync(int id, IFormFile arquivo, CancellationToken cancellationToken = default)
        {
            var contaPagar = await _contaPagarRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new NaoEncontradoException("Conta a pagar nao encontrada.");

            using var stream = new MemoryStream();
            await arquivo.CopyToAsync(stream, cancellationToken);

            contaPagar.ArquivoConteudo = stream.ToArray();
            contaPagar.ArquivoNomeOriginal = AnexoValidator.NomeSeguro(arquivo.FileName);
            contaPagar.ArquivoTipoMime = AnexoValidator.TipoPeloConteudo(contaPagar.ArquivoConteudo) ?? "application/octet-stream";
            contaPagar.ArquivoTamanhoBytes = (int)arquivo.Length;
            contaPagar.ArquivoDataUpload = DateTime.UtcNow;

            await _contaPagarRepository.SalvarAlteracoesAsync(cancellationToken);

            return new AnexoResponse
            {
                NomeOriginal = contaPagar.ArquivoNomeOriginal,
                TipoMime = contaPagar.ArquivoTipoMime,
                TamanhoBytes = contaPagar.ArquivoTamanhoBytes.Value,
                DataUpload = contaPagar.ArquivoDataUpload.Value
            };
        }

        public async Task<(byte[] Conteudo, string TipoMime, string NomeOriginal)?> ObterArquivoAsync(int id, CancellationToken cancellationToken = default)
        {
            var contaPagar = await _contaPagarRepository.ObterPorIdAsync(id, cancellationToken);
            if (contaPagar?.ArquivoConteudo is null)
            {
                return null;
            }

            return (contaPagar.ArquivoConteudo, AnexoValidator.TipoPeloConteudo(contaPagar.ArquivoConteudo) ?? "application/octet-stream", contaPagar.ArquivoNomeOriginal!);
        }

        private static ContaPagarResponse Mapear(ContaPagar contaPagar)
        {
            var statusEfetivo = contaPagar.Status == "Pendente" && contaPagar.DataVencimento < DateOnly.FromDateTime(DateTime.Now)
                ? "Atrasado"
                : contaPagar.Status;

            return new ContaPagarResponse
            {
                Id = contaPagar.Id,
                Descricao = contaPagar.Descricao,
                CategoriaDespesaId = contaPagar.CategoriaDespesaId,
                CategoriaDespesaNome = contaPagar.CategoriaDespesa.Nome,
                Favorecido = contaPagar.Favorecido,
                Valor = contaPagar.Valor,
                Competencia = contaPagar.Competencia,
                DataVencimento = contaPagar.DataVencimento,
                DataPagamento = contaPagar.DataPagamento,
                FormaPagamentoId = contaPagar.FormaPagamentoId,
                FormaPagamentoNome = contaPagar.FormaPagamento?.Forma,
                Observacoes = contaPagar.Observacoes,
                Status = statusEfetivo,
                Anexo = contaPagar.ArquivoConteudo is not null
                    ? new AnexoResponse
                    {
                        NomeOriginal = contaPagar.ArquivoNomeOriginal!,
                        TipoMime = contaPagar.ArquivoTipoMime!,
                        TamanhoBytes = contaPagar.ArquivoTamanhoBytes!.Value,
                        DataUpload = contaPagar.ArquivoDataUpload!.Value
                    }
                    : null
            };
        }
    }
}
