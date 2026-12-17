using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    /// <summary>Consulta dados de cartão, contrato e titular a partir da solicitação informada.</summary>
    public class ConsultaCartaoTool
    {
        private readonly IConsultaCartao _consultaCartaoApi;
        private readonly ILogger<ConsultaCartaoTool> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="ConsultaCartaoTool"/>.</summary>
        /// <param name="consultaCartaoApi">O serviço que consulta os dados do cartão.</param>
        /// <param name="logger">O logger usado para registrar a consulta.</param>
        public ConsultaCartaoTool(
            IConsultaCartao consultaCartaoApi,
            ILogger<ConsultaCartaoTool> logger)
        {
            _consultaCartaoApi = consultaCartaoApi;
            _logger = logger;
        }

        /// <summary>Obtém os dados do cartão, do contrato e do titular relacionados à solicitação.</summary>
        /// <param name="request">Os dados usados para localizar o cartão.</param>
        /// <returns>Os dados do cartão retornados pelo serviço.</returns>
        [Description("Obtém dados do cartão, contrato e usuário. O cartão é um produto.")]
        public async Task<ResponseConsultaCartao> ConsultaCartaoAsync(RequestConsultaCartao request)
        {
            _logger.LogInformation("Iniciando consulta de cartão para CPF: {Cpf}", request.cpf);
            var response = await _consultaCartaoApi.ConsultarCartao(request);
            _logger.LogInformation("Requisição de consulta de cartão: {@Request}", request);
            return response;
        }
    }
}
