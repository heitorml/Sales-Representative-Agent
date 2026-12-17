using Azure.AI.OpenAI;
using ChatSystem.Api.Tools;
using Eva.Infrastructure.ExternalServices.WhatsApp;
using Eva.Infrastructure.ExternalServices.WhatsApp.WhatsAppApi;
using Eva.Infrastructure.InternalServices.HTTP;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using Refit;
using System.Net;

namespace Eva.Application.Agents.WhatsappInterpreter
{
    public static class WhatsAppAgent
    {
        public static ChatClientAgent AddWhatsAppAgent(
          AzureOpenAIClient azureClientAI,
          IServiceScopeFactory serviceScopeFactory,
          IConfiguration configuration)
        {

            ServiceCollection services = new();
            InjectionDependecy(configuration, services);
            IServiceProvider serviceProvider = services.BuildServiceProvider();
            SendMessagenWATool whatsappTool = serviceProvider.GetRequiredService<SendMessagenWATool>(); ;


            var chatClientAgent = azureClientAI
                .GetChatClient("gpt-4.1-mini")
                .CreateAIAgent(instructions: WhatsappAgentInstructions.GetInstructions(),
                tools: [
                        AIFunctionFactory.Create(whatsappTool.EnviarMessagemResposta, "WhatsApp")
                   ],
                   services: serviceProvider);

            return chatClientAgent;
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

            services.AddScoped<SendMessagenWATool>();

            services.AddRefitClient<IWhatsAppApi>()
                            .ConfigureHttpClient(c => c.BaseAddress = new Uri(configuration["WhatsApp:Url"]));

            services.AddScoped<IWhatsAppService, WhatsAppService>();
        }
    }
}
