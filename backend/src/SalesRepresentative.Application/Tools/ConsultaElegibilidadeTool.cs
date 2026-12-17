using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    public class ConsultaElegibilidadeTool
    {
        private readonly IEligibilityService _eligibilityService;
        private readonly ILogger<ConsultaElegibilidadeTool> _logger;

        public ConsultaElegibilidadeTool(
            IEligibilityService eligibilityService,
            ILogger<ConsultaElegibilidadeTool> logger)
        {
            _eligibilityService = eligibilityService;
            _logger = logger;
        }

        [Description("Faz a consulta de elegibilidade através do número do documento do cliente.")]
        public async Task<HttpResponseMessage> ConsultaElegibilidade(EligibilityRequest request)
        {
            _logger.LogInformation("Iniciando consulta de elegibilidade para o documento: {DocumentNumber}", request.DocumentNumber);
            var response = await _eligibilityService.GetEligibilityAsync(request);
            _logger.LogInformation("Consulta de elegibilidade concluída para o documento: {DocumentNumber}", request.DocumentNumber);
            return response;
        }
    }
}
