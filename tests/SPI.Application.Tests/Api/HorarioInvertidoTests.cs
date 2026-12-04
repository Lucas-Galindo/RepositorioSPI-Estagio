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
    // specs/097: o intervalo de horario invertido da lista de aulas e recusado como o periodo (specs/095).
    public class HorarioInvertidoTests
    {
        private static IActionResult? Executar(TimeOnly? de, TimeOnly? ate)
        {
            var filtro = typeof(AulasController).GetMethod("Listar")!.GetCustomAttribute<HorarioValidoAttribute>();
            Assert.NotNull(filtro);
            var contexto = new ActionExecutingContext(
                new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()),
                new List<IFilterMetadata>(),
                new Dictionary<string, object?> { ["horaInicioDe"] = de, ["horaInicioAte"] = ate },
                new object());
            filtro!.OnActionExecuting(contexto);
            return contexto.Result;
        }

        [Fact]
        public void Horario_invertido_e_recusado()
        {
            var recusa = Assert.IsType<BadRequestObjectResult>(Executar(new TimeOnly(18, 0), new TimeOnly(8, 0)));

            Assert.Equal(Periodo.MensagemHorarioInvertido, recusa.Value);
        }

        [Fact]
        public void Horario_igual_ou_incompleto_passa()
        {
            var hora = new TimeOnly(10, 0);

            Assert.Null(Executar(hora, hora));
            Assert.Null(Executar(new TimeOnly(8, 0), new TimeOnly(18, 0)));
            Assert.Null(Executar(hora, null));
            Assert.Null(Executar(null, hora));
            Assert.Null(Executar(null, null));
        }
    }
}
