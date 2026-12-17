using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    public class ConsultaSaldoTool
    {
        private readonly ISaldoService _saldoService;
        private readonly ILogger<ConsultaCartaoTool> _logger;

        public ConsultaSaldoTool(ISaldoService saldoService, ILogger<ConsultaCartaoTool> logger)
        {
            _saldoService = saldoService;
            _logger = logger;
        }

        [Description("Faz a consulta de saldo do cartão através do número do cartão do cliente.")]
        public async Task<RetornoSaldo> ConsultaSaldo(string numeroCartao)
        {
            _logger.LogInformation("Iniciando consulta de saldo : {numeroCartao}", numeroCartao);
            var response = await _saldoService.GetSaldo(numeroCartao);
            _logger.LogInformation("Consulta consulta de saldo concluída : {numeroCartao}", numeroCartao);
            return response;
        }
    }
}
