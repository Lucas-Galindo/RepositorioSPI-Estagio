using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SPI.Application.Common;

namespace SPI.Api.Filters
{
    /// <summary>
    /// Responde 400 quando a acao recebe um intervalo de horario com o final antes do inicial (specs/097).
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class HorarioValidoAttribute : ActionFilterAttribute
    {
        private readonly string _de;
        private readonly string _ate;

        public HorarioValidoAttribute(string de, string ate)
        {
            _de = de;
            _ate = ate;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var de = context.ActionArguments.TryGetValue(_de, out var d) ? d as TimeOnly? : null;
            var ate = context.ActionArguments.TryGetValue(_ate, out var a) ? a as TimeOnly? : null;
            if (Periodo.HorarioInvertido(de, ate))
            {
                context.Result = new BadRequestObjectResult(Periodo.MensagemHorarioInvertido);
            }
        }
    }
}
