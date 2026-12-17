using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp;
using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Responses;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    /// <summary>Envia respostas ao cliente pelo serviço de mensagens do WhatsApp.</summary>
    public class SendMessagenWATool
    {
        private readonly IWhatsAppService _service;
        private readonly ILogger<SendMessagenWATool> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="SendMessagenWATool"/>.</summary>
        /// <param name="service">O serviço que envia mensagens pelo WhatsApp.</param>
        /// <param name="logger">O logger associado à ferramenta.</param>
        public SendMessagenWATool(IWhatsAppService service, ILogger<SendMessagenWATool> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>Envia a resposta ao cliente usando o modelo de mensagem informado.</summary>
        /// <param name="request">O modelo que define a mensagem a ser enviada.</param>
        /// <returns>O resultado textual retornado pelo serviço do WhatsApp.</returns>
        [Description("Faz o envio da resposta ao cliente via whatsapp.")]
        public async Task<string> EnviarMessagemResposta(ReservationTemplate request)
        {
            //_logger.LogInformation("Iniciando consulta de elegibilidade para o documento: {DocumentNumber}", request.DocumentNumber);
            var response = await _service.SendMessageAsync(request);
            //_logger.LogInformation("Consulta de elegibilidade concluída para o documento: {DocumentNumber}", request.DocumentNumber);
            return response;
        }

    }
}
