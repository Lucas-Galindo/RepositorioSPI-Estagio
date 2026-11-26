using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SPI.Application.Common;

namespace SPI.Api.Filters
{
    /// <summary>
    /// Responde 400 quando a acao recebe um periodo com a data final antes da inicial (specs/083).
    /// Recebe os nomes dos dois parametros; acoes sem eles passam direto.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class PeriodoValidoAttribute : ActionFilterAttribute
    {
        private readonly string _inicio;
        private readonly string _fim;

        public PeriodoValidoAttribute(string inicio, string fim)
        {
            _inicio = inicio;
            _fim = fim;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var inicio = context.ActionArguments.TryGetValue(_inicio, out var i) ? i as DateOnly? : null;
            var fim = context.ActionArguments.TryGetValue(_fim, out var f) ? f as DateOnly? : null;
            if (Periodo.Invertido(inicio, fim))
            {
                context.Result = new BadRequestObjectResult(Periodo.MensagemInvertido);
            }
        }
    }
}
