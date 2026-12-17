using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SalesRepresentative.Application.Tools
{
    /// <summary>Consulta o saldo associado a um número de cartão.</summary>
    public class ConsultaSaldoTool
    {
        private readonly ISaldoService _saldoService;
        private readonly ILogger<ConsultaCartaoTool> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="ConsultaSaldoTool"/>.</summary>
        /// <param name="saldoService">O serviço que consulta o saldo do cartão.</param>
        /// <param name="logger">O logger usado para registrar a consulta.</param>
        public ConsultaSaldoTool(ISaldoService saldoService, ILogger<ConsultaCartaoTool> logger)
        {
            _saldoService = saldoService;
            _logger = logger;
        }

        /// <summary>Obtém o saldo do cartão informado por meio do serviço de saldo.</summary>
        /// <param name="numeroCartao">O número do cartão cujo saldo será consultado.</param>
        /// <returns>Os dados de saldo retornados pelo serviço.</returns>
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
