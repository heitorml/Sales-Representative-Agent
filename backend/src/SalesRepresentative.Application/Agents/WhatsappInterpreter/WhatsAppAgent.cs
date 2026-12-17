//using Azure.AI.OpenAI;
//using Microsoft.Agents.AI;
//using Microsoft.Extensions.AI;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp;
//using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.WhatsAppApi;
//using SalesRepresentative.Infrastructure.InternalServices.HTTP;
//using SalesRepresentative.Application.Tools;
//using System.Net;

//namespace SalesRepresentative.Application.Agents.WhatsappInterpreter
//{
//    public static class WhatsAppAgent
//    {
//        public static ChatClientAgent AddWhatsAppAgent(
//          AzureOpenAIClient azureClientAI,
//          IServiceScopeFactory serviceScopeFactory,
//          IConfiguration configuration)
//        {

//            ServiceCollection services = new();
//            InjectionDependecy(configuration, services);
//            IServiceProvider serviceProvider = services.BuildServiceProvider();
//            SendMessagenWATool whatsappTool = serviceProvider.GetRequiredService<SendMessagenWATool>(); ;


//            var chatClientAgent = azureClientAI
//                .GetChatClient("gpt-4.1-mini")
//                .AsAIAgent(instructions: WhatsappAgentInstructions.GetInstructions(),
//                tools: [
//                        AIFunctionFactory.Create(whatsappTool.EnviarMessagemResposta, "WhatsApp")
//                   ],
//                   services: serviceProvider);

//            return chatClientAgent;
//        }

//        private static void InjectionDependecy(IConfiguration configuration, ServiceCollection services)
//        {
//            services.AddHttpClient<IHttpService, HttpService>()
//                .ConfigurePrimaryHttpMessageHandler(() =>
//                {
//                    var handler = new HttpClientHandler
//                    {
//                        UseCookies = true,
//                        CookieContainer = new CookieContainer()
//                    };
//                    return handler;
//                });

//            services.AddSingleton(configuration);

//            services.AddScoped<SendMessagenWATool>();

//            //services.AddRefitClient<IWhatsAppApi>()
//            //                .ConfigureHttpClient(c => c.BaseAddress = new Uri(configuration["WhatsApp:Url"]));

//            services.AddScoped<IWhatsAppService, WhatsAppService>();
//        }
//    }
//}
