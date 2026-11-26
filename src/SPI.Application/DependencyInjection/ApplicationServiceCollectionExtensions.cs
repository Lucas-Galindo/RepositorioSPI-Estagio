using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SPI.Application.Alunos.Services;
using SPI.Application.Anexos.Services;
using SPI.Application.Aulas.Services;
using SPI.Application.Auth.Services;
using SPI.Application.Common;
using SPI.Application.ContasPagar.Services;
using SPI.Application.Dashboard.Services;
using SPI.Application.Financeiro.Services;
using SPI.Application.Lembretes.Services;
using SPI.Application.Materias.Services;
using SPI.Application.Notificacoes.Services;
using SPI.Application.Pagamentos.Services;
using SPI.Application.Professores.Services;
using SPI.Application.Relatorios.Services;
using SPI.Application.Turmas.Services;
using SPI.Application.VinculosCobranca.Services;

namespace SPI.Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        /// <summary>
        /// Registra os validators FluentValidation e os casos de uso da Application.
        /// </summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(ApplicationServiceCollectionExtensions).Assembly);

            // specs/064: relogio injetavel (a regra da chamada decide pela hora de Sao Paulo).
            services.AddSingleton(TimeProvider.System);

            // specs/067: link da aula, so em memoria (singleton: precisa sobreviver entre requisicoes e
            // ser visto pela rotina de lembretes; nunca vai para o banco).
            services.AddSingleton<ILinkAulaTemporario, LinkAulaTemporario>();

            services.AddScoped<IAutenticacaoService, AutenticacaoService>();
            services.AddScoped<IRecuperacaoSenhaService, RecuperacaoSenhaService>();
            services.AddScoped<IProfessorService, ProfessorService>();
            services.AddScoped<IMateriaService, MateriaService>();
            services.AddScoped<IEncerramentoTurmaPacoteService, EncerramentoTurmaPacoteService>();
            services.AddScoped<IEmailLoginUnico, EmailLoginUnico>();
            services.AddScoped<ITurmaService, TurmaService>();
            services.AddScoped<IVinculoCobrancaService, VinculoCobrancaService>();
            services.AddScoped<ISaidaPacoteService, SaidaPacoteService>();
            services.AddScoped<IResumoCobrancaService, ResumoCobrancaService>();
            services.AddScoped<IAlunoService, AlunoService>();
            services.AddScoped<IAulaService, AulaService>();
            services.AddScoped<IPagamentoService, PagamentoService>();
            services.AddScoped<IContaPagarService, ContaPagarService>();
            services.AddScoped<ILembreteService, LembreteService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<INotificacaoService, NotificacaoService>();
            services.AddScoped<ILembretePagamentoService, LembretePagamentoService>();
            services.AddScoped<IFinanceiroService, FinanceiroService>();
            services.AddScoped<IRelatorioService, RelatorioService>();
            services.AddScoped<IAnexoValidator, AnexoValidator>();

            return services;
        }
    }
}
