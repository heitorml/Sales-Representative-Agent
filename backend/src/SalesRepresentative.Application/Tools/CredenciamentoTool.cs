using SalesRepresentative.Infrastructure.InternalServices.Credenciamento;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    /// <summary>Encaminha uma solicitação de credenciamento ao serviço correspondente.</summary>
    public class CredenciamentoTool
    {
        private readonly ICredenciamentoService _service;
        private readonly ILogger<CredenciamentoTool> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="CredenciamentoTool"/>.</summary>
        /// <param name="service">O serviço que processa solicitações de credenciamento.</param>
        /// <param name="logger">O logger usado para registrar o processamento.</param>
        public CredenciamentoTool(ICredenciamentoService service, ILogger<CredenciamentoTool> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>Solicita o credenciamento do cliente com os dados fornecidos.</summary>
        /// <param name="request">Os dados necessários para a habilitação do cliente.</param>
        /// <returns>A resposta HTTP do serviço de credenciamento.</returns>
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

