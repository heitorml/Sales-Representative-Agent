using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp;
using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Responses;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    public class SendMessagenWATool
    {
        private readonly IWhatsAppService _service;
        private readonly ILogger<SendMessagenWATool> _logger;

        public SendMessagenWATool(IWhatsAppService service, ILogger<SendMessagenWATool> logger)
        {
            _service = service;
            _logger = logger;
        }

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
