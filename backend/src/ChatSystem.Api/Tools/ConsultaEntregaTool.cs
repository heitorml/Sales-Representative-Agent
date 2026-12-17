using Eva.Infrastructure.InternalServices.LogisticaService;
using Eva.Infrastructure.InternalServices.LogisticaService.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace ChatSystem.Api.Tools
{
    public class ConsultaEntregaTool
    {
        private readonly ILogisticaService _logisticaApi;
        private readonly ILogger<ConsultaEntregaTool> _logger;

        public ConsultaEntregaTool(
            ILogisticaService logisticaApi,
            ILogger<ConsultaEntregaTool> logger)
        {
            _logisticaApi = logisticaApi;
            _logger = logger;
        }

        [Description("Obtém dados da entrega do cartão através dos filtros")]
        public async Task<DeliveryResponse> ConsultaEntregaAsync(DeliveryFilterRequest request)
        {
            _logger.LogInformation("Iniciando consulta entrega");
            var response = await _logisticaApi.GetDeliveries(request, CancellationToken.None);
            return response;
        }
    }
}
