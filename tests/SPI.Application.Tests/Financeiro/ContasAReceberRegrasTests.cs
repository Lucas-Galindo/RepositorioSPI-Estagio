using System.Reflection;
using SPI.Application.Anexos.Services;
using SPI.Application.Pagamentos.Dtos;
using SPI.Application.Pagamentos.Services;
using SPI.Application.Pagamentos.Validators;
using SPI.Domain.Entities;
using SPI.Domain.Exceptions;
using SPI.Domain.Repositories;
using Xunit;

namespace SPI.Application.Tests.Financeiro
{
    // specs/088
    public class ContasAReceberRegrasTests
    {
        public class Falso<T> : DispatchProxy
        {
            public Dictionary<string, Func<object?[], object?>> Respostas { get; } = new();

            protected override object? Invoke(MethodInfo? metodo, object?[]? args) =>
                Respostas.TryGetValue(metodo!.Name, out var resposta) ? resposta(args!) : throw new NotImplementedException(metodo.Name);

            public static (T Objeto, Falso<T> Controle) Criar()
            {
                var objeto = DispatchProxy.Create<T, Falso<T>>();
                return (objeto, (Falso<T>)(object)objeto!);
            }
        }

        private static Pagamento Conta(string status) => new()
        {
            Id = 1, AlunoId = 2, Aluno = new Aluno { Id = 2, Nome = "Ana" }, Status = status, ValorFinal = 100m,
            DataVencimento = new DateOnly(2026, 5, 10), FormaPagamentoId = 3, Competencia = new DateOnly(2026, 5, 1),
            Descricao = "Aulas", Observacoes = "obs",
        };

        private static PagamentoService Servico(Pagamento conta)
        {
            var (pagamentos, p) = Falso<IPagamentoRepository>.Criar();
            p.Respostas["ObterPorIdAsync"] = _ => Task.FromResult<Pagamento?>(conta);
            p.Respostas["SalvarAlteracoesAsync"] = _ => Task.CompletedTask;
            var (alunos, _) = Falso<IAlunoRepository>.Criar();
            var (formas, f) = Falso<IFormaPagamentoRepository>.Criar();
            f.Respostas["ObterPorIdAsync"] = _ => Task.FromResult<FormaPagamento?>(new FormaPagamento { Id = 4 });
            var (categorias, _) = Falso<ICategoriaReceitaRepository>.Criar();
            var (aulas, _) = Falso<IAulaRepository>.Criar();
            return new PagamentoService(pagamentos, alunos, formas, categorias, aulas);
        }

        // O formulario reenvia todos os campos, iguais aos gravados.
        private static AtualizarPagamentoRequest Formulario() => new()
        {
            Descricao = "Aulas", ValorFinal = 100m, DataVencimento = new DateOnly(2026, 5, 10), FormaPagamentoId = 3,
            Competencia = new DateOnly(2026, 5, 1), Observacoes = "obs",
        };

        [Theory]
        [InlineData("Pago")]
        [InlineData("Cancelado")]
        public async Task Conta_paga_ou_cancelada_aceita_so_descricao_e_observacoes(string status)
        {
            var conta = Conta(status);
            var pedido = Formulario();
            pedido.Descricao = "Aulas de maio";
            pedido.Observacoes = "";

            await Servico(conta).AtualizarAsync(1, pedido);

            Assert.Equal("Aulas de maio", conta.Descricao);
            Assert.Null(conta.Observacoes);
        }

        [Theory]
        [InlineData("valor")]
        [InlineData("vencimento")]
        [InlineData("forma")]
        [InlineData("competencia")]
        public async Task Conta_paga_recusa_mudanca_de_valor_data_forma_ou_competencia(string campo)
        {
            var conta = Conta("Pago");
            var pedido = Formulario();
            if (campo == "valor") pedido.ValorFinal = 90m;
            if (campo == "vencimento") pedido.DataVencimento = new DateOnly(2026, 6, 10);
            if (campo == "forma") pedido.FormaPagamentoId = 4;
            if (campo == "competencia") pedido.Competencia = new DateOnly(2026, 6, 1);

            await Assert.ThrowsAsync<ConflitoException>(() => Servico(conta).AtualizarAsync(1, pedido));

            Assert.Equal(100m, conta.ValorFinal);
            Assert.Equal(3, conta.FormaPagamentoId);
        }

        [Fact]
        public async Task Conta_pendente_continua_editavel()
        {
            var conta = Conta("Pendente");
            var pedido = Formulario();
            pedido.ValorFinal = 90m;
            await Servico(conta).AtualizarAsync(1, pedido);
            Assert.Equal(90m, conta.ValorFinal);
        }

        [Theory]
        [InlineData("Pendente", true)]
        [InlineData("Pago", true)]
        [InlineData("Cancelado", true)]
        [InlineData("Atrasado", false)]
        public void Atrasado_nao_pode_ser_escolhido(string status, bool valido) =>
            Assert.Equal(valido, new AtualizarStatusPagamentoRequestValidator().Validate(new AtualizarStatusPagamentoRequest { Status = status }).IsValid);

        [Fact]
        public void Tipo_do_anexo_vem_do_conteudo_e_o_nome_cabe_na_coluna()
        {
            Assert.Equal("application/pdf", AnexoValidator.TipoPeloConteudo("%PDF-1.4 <script>"u8));
            Assert.Equal("image/jpeg", AnexoValidator.TipoPeloConteudo(new byte[] { 0xFF, 0xD8, 0xFF, 0x00 }));
            Assert.Null(AnexoValidator.TipoPeloConteudo("<html>"u8));
            var nome = AnexoValidator.NomeSeguro(new string('a', 300) + ".pdf");
            Assert.Equal(255, nome.Length);
            Assert.EndsWith(".pdf", nome);
            Assert.Equal("curto.pdf", AnexoValidator.NomeSeguro("curto.pdf"));
        }
    }
}
