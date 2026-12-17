using SalesRepresentative.Infrastructure.InternalServices.Credenciamento;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    public class CredenciamentoTool
    {
        private readonly ICredenciamentoService _service;
        private readonly ILogger<CredenciamentoTool> _logger;

        public CredenciamentoTool(ICredenciamentoService service, ILogger<CredenciamentoTool> logger)
        {
            _service = service;
            _logger = logger;
        }

        [Description("Faz o credenciamento do cliente.")]
        public async Task<HttpResponseMessage> CredenciamentoAsync(RequestHabilitacao request)
        {
            _logger.LogInformation("Iniciando requisição de habilitação para credenciamento.");
            var response = await _service.RequestHabilitacao(request);
            _logger.LogInformation("Requisição de habilitação para credenciamento concluída.");
            return response;
        }
    }
}

