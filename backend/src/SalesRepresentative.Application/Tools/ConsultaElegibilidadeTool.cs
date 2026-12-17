using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    /// <summary>Consulta a elegibilidade de um cliente usando o serviço de elegibilidade.</summary>
    public class ConsultaElegibilidadeTool
    {
        private readonly IEligibilityService _eligibilityService;
        private readonly ILogger<ConsultaElegibilidadeTool> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="ConsultaElegibilidadeTool"/>.</summary>
        /// <param name="eligibilityService">O serviço que consulta a elegibilidade.</param>
        /// <param name="logger">O logger usado para registrar o início e a conclusão da consulta.</param>
        public ConsultaElegibilidadeTool(
            IEligibilityService eligibilityService,
            ILogger<ConsultaElegibilidadeTool> logger)
        {
            _eligibilityService = eligibilityService;
            _logger = logger;
        }

        /// <summary>Consulta a elegibilidade do cliente e retorna a resposta recebida do serviço.</summary>
        /// <param name="request">A solicitação que contém o documento do cliente.</param>
        /// <returns>A resposta HTTP produzida pelo serviço de elegibilidade.</returns>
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
