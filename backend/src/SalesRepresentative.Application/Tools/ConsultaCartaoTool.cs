using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    public class ConsultaCartaoTool
    {
        private readonly IConsultaCartao _consultaCartaoApi;
        private readonly ILogger<ConsultaCartaoTool> _logger;

        public ConsultaCartaoTool(
            IConsultaCartao consultaCartaoApi,
            ILogger<ConsultaCartaoTool> logger)
        {
            _consultaCartaoApi = consultaCartaoApi;
            _logger = logger;
        }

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
