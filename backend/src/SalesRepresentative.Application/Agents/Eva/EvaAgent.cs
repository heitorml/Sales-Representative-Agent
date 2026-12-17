using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using Microsoft.Extensions.DependencyInjection;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService;
using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService;
using SalesRepresentative.Application.Tools;
using System.Net;

namespace SalesRepresentative.Application.Agents.Eva
{
    /// <summary>Configura e cria o agente Eva com suas ferramentas de atendimento.</summary>
    public static class EvaAgent
    {
        /// <summary>Cria o agente Eva com o cliente Azure OpenAI, instruções e ferramentas da aplicação.</summary>
        /// <param name="azureClientAI">O cliente Azure OpenAI usado para criar o cliente de chat.</param>
        /// <param name="serviceScopeFactory">A fábrica de escopos recebida pela assinatura do método.</param>
        /// <param name="configuration">A configuração usada para registrar e inicializar os serviços das ferramentas.</param>
        /// <returns>O agente configurado com as ferramentas de consulta e atendimento.</returns>
        public static ChatClientAgent AddAgentEva(
            AzureOpenAIClient azureClientAI,
            IServiceScopeFactory serviceScopeFactory,
            IConfiguration configuration)
        {
            IServiceProvider serviceProvider;
            ConsultaCartaoTool consultaCartaoTool;
            ConsultaElegibilidadeTool consultaElegibilidadeTool;
            ConsultaSaldoTool consultaSaldoTool;
            CredenciamentoTool credenciamentoTool;
            ReemissaoTool reemissaoTool;
            ConsultaEntregaTool consultaEntregaTool;

            BuildTools(configuration,
                out serviceProvider,
                out consultaCartaoTool,
                out consultaElegibilidadeTool,
                out consultaSaldoTool,
                out credenciamentoTool,
                out reemissaoTool,
                out consultaEntregaTool);

            var chatClientAgent = OpenAIChatClientExtensions.AsAIAgent(
                azureClientAI.GetChatClient("gpt-4.1-mini"),
                instructions: EvaAgentInstructions.GetInstructions(),
                tools:
                [
                    AIFunctionFactory.Create(consultaCartaoTool.ConsultaCartaoAsync, "ConsultaCartao"),
                    AIFunctionFactory.Create(consultaElegibilidadeTool.ConsultaElegibilidade, "ConsultaElegibilidade"),
                    AIFunctionFactory.Create(consultaSaldoTool.ConsultaSaldo, "ConsultaSaldo"),
                    AIFunctionFactory.Create(credenciamentoTool.CredenciamentoAsync, "Credenciamento"),
                    AIFunctionFactory.Create(reemissaoTool.SolicitarReemissaoCartao, "ReemissaoCartao"),
                    AIFunctionFactory.Create(consultaEntregaTool.ConsultaEntregaAsync, "ConsultaEntrega"),
                ],
                services: serviceProvider);

            return chatClientAgent;
        }

        private static void BuildTools(IConfiguration configuration, out IServiceProvider serviceProvider, out ConsultaCartaoTool consultaCartaoTool, out ConsultaElegibilidadeTool consultaElegibilidadeTool, out ConsultaSaldoTool consultaSaldoTool, out CredenciamentoTool credenciamentoTool, out ReemissaoTool reemissaoTool, out ConsultaEntregaTool consultaEntregaTool)
        {
            ServiceCollection services = new();
            InjectionDependecy(configuration, services);
            serviceProvider = services.BuildServiceProvider();
            consultaCartaoTool = serviceProvider.GetRequiredService<ConsultaCartaoTool>();
            consultaElegibilidadeTool = serviceProvider.GetRequiredService<ConsultaElegibilidadeTool>();
            consultaSaldoTool = serviceProvider.GetRequiredService<ConsultaSaldoTool>();
            credenciamentoTool = serviceProvider.GetRequiredService<CredenciamentoTool>();
            reemissaoTool = serviceProvider.GetRequiredService<ReemissaoTool>();
            consultaEntregaTool = serviceProvider.GetRequiredService<ConsultaEntregaTool>();
        }

        private static void InjectionDependecy(IConfiguration configuration, ServiceCollection services)
        {
            services.AddHttpClient<IHttpService, HttpService>()
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    var handler = new HttpClientHandler
                    {
                        UseCookies = true,
                        CookieContainer = new CookieContainer()
                    };
                    return handler;
                });

            services.AddSingleton(configuration);

            services.AddScoped<ConsultaCartaoTool>();
            services.AddScoped<ConsultaElegibilidadeTool>();
            services.AddScoped<ConsultaSaldoTool>();
            services.AddScoped<CredenciamentoTool>();
            services.AddScoped<ReemissaoTool>();
            services.AddScoped<ConsultaEntregaTool>();

            services.AddScoped<IConsultaCartao, ConsultaCartaoService>();
            services.AddScoped<IReemissaoService, ReemissaoService>();
            services.AddScoped<ISaldoService, SaldoService>();
            services.AddScoped<IEligibilityService, EligibilityService>();
            services.AddScoped<ICredenciamentoService, CredenciamentoService>();
            services.AddScoped<ILogisticaService, LogisticaService>();
        }
    }
}
