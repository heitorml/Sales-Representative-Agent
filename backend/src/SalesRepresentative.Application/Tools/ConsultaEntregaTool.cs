using SalesRepresentative.Infrastructure.InternalServices.LogisticaService;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    /// <summary>Consulta entregas de cartões usando os filtros fornecidos.</summary>
    public class ConsultaEntregaTool
    {
        private readonly ILogisticaService _logisticaApi;
        private readonly ILogger<ConsultaEntregaTool> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="ConsultaEntregaTool"/>.</summary>
        /// <param name="logisticaApi">O serviço responsável por localizar as entregas.</param>
        /// <param name="logger">O logger usado para registrar o início da consulta.</param>
        public ConsultaEntregaTool(
            ILogisticaService logisticaApi,
            ILogger<ConsultaEntregaTool> logger)
        {
            _logisticaApi = logisticaApi;
            _logger = logger;
        }

        /// <summary>Consulta as entregas que correspondem aos filtros informados.</summary>
        /// <param name="request">Os filtros usados para localizar as entregas.</param>
        /// <returns>As entregas encontradas pelo serviço de logística.</returns>
        [Description("Obtém dados da entrega do cartão através dos filtros")]
        public async Task<DeliveryResponse> ConsultaEntregaAsync(DeliveryFilterRequest request)
        {
            _logger.LogInformation("Iniciando consulta entrega");
            var response = await _logisticaApi.GetDeliveries(request, CancellationToken.None);
            return response;
        }
    }
}
