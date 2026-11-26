using SPI.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPI.Application.Dashboard.Services;
using SPI.Domain.Enums;

namespace SPI.Api.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    [Authorize(Roles = nameof(PerfilUsuario.Professor))]
    [PeriodoValido("periodoInicio", "periodoFim")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        /// <summary>
        /// Endpoint para obter os indicadores resumidos do dashboard (Estoria 11)
        /// </summary>
        /// <param name="periodoInicio">Inicio do periodo considerado para aulas/faturamento (padrao: inicio do mes corrente; so com o fim informado, o 1o dia do mes do fim - specs/071)</param>
        /// <param name="periodoFim">Fim do periodo considerado (padrao: fim do mes corrente)</param>
        /// <param name="alunoId">Filtra por aluno a secao de pacotes (specs/058) e os cards de alunos atendidos e recebidos no periodo (specs/071)</param>
        /// <returns>Retorna os indicadores consolidados em tempo real</returns>
        public async Task<IActionResult> Obter([FromQuery] DateOnly? periodoInicio, [FromQuery] DateOnly? periodoFim, [FromQuery] int? alunoId)
        {
            return Ok(await _dashboardService.ObterAsync(periodoInicio, periodoFim, alunoId));
        }
    }
}
