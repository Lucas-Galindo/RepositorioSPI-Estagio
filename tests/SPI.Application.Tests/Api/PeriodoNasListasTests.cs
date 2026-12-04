using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using SPI.Api.Controllers;
using SPI.Api.Filters;
using SPI.Application.Common;
using Xunit;

namespace SPI.Application.Tests.Api
{
    // specs/095: as listas filtradas por datas recusam o periodo invertido como a Home e os relatorios (specs/083).
    public class PeriodoNasListasTests
    {
        private static MethodInfo Listar(Type controller) => controller.GetMethod("Listar")!;

        private static IActionResult? Executar(Type controller, string inicio, DateOnly? de, string fim, DateOnly? ate)
        {
            var filtro = Listar(controller).GetCustomAttribute<PeriodoValidoAttribute>();
            Assert.NotNull(filtro);
            var contexto = new ActionExecutingContext(
                new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()),
                new List<IFilterMetadata>(),
                new Dictionary<string, object?> { [inicio] = de, [fim] = ate },
                new object());
            filtro!.OnActionExecuting(contexto);
            return contexto.Result;
        }

        public static TheoryData<Type, string, string> Listas => new()
        {
            { typeof(AulasController), "dataInicio", "dataFim" },
            { typeof(PagamentosController), "vencimentoInicio", "vencimentoFim" },
            { typeof(ContasPagarController), "vencimentoInicio", "vencimentoFim" },
        };

        [Theory]
        [MemberData(nameof(Listas))]
        public void Periodo_invertido_e_recusado(Type controller, string inicio, string fim)
        {
            var resultado = Executar(controller, inicio, new DateOnly(2026, 12, 31), fim, new DateOnly(2026, 1, 1));

            var recusa = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.Equal(Periodo.MensagemInvertido, recusa.Value);
        }

        [Theory]
        [MemberData(nameof(Listas))]
        public void Periodo_valido_ou_incompleto_passa(Type controller, string inicio, string fim)
        {
            var dia = new DateOnly(2026, 6, 1);

            Assert.Null(Executar(controller, inicio, dia, fim, dia));
            Assert.Null(Executar(controller, inicio, dia, fim, null));
            Assert.Null(Executar(controller, inicio, null, fim, dia));
            Assert.Null(Executar(controller, inicio, null, fim, null));
        }

        // Toda acao que recebe duas datas precisa do filtro, e com os nomes certos: um nome errado passaria direto.
        [Fact]
        public void Nenhuma_consulta_por_periodo_fica_sem_a_recusa()
        {
            var semRecusa = new List<string>();
            var controllers = typeof(AulasController).Assembly.GetTypes().Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract);
            foreach (var controller in controllers)
            {
                foreach (var acao in controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    var datas = acao.GetParameters().Where(p => p.ParameterType == typeof(DateOnly?)).Select(p => p.Name!).ToList();
                    if (datas.Count < 2)
                    {
                        continue;
                    }

                    var filtro = acao.GetCustomAttribute<PeriodoValidoAttribute>() ?? controller.GetCustomAttribute<PeriodoValidoAttribute>();
                    if (filtro is null || !datas.Contains(Nome(filtro, "_inicio")) || !datas.Contains(Nome(filtro, "_fim")))
                    {
                        semRecusa.Add($"{controller.Name}.{acao.Name}");
                    }
                }
            }

            Assert.Empty(semRecusa);
        }

        private static string Nome(PeriodoValidoAttribute filtro, string campo) =>
            (string)typeof(PeriodoValidoAttribute).GetField(campo, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(filtro)!;
    }
}
