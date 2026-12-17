using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;
using System.ComponentModel;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService
{
    public class SaldoService : ISaldoService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        //private readonly TelemetryClient _telemetry;
        private readonly ILogger<SaldoService> _logger;
        public SaldoService(
            IHttpService httpService,
            IConfiguration configuration,
            //TelemetryClient telemetry,
            ILogger<SaldoService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            //_telemetry = telemetry;
            _logger = logger;
        }


        [Description("Faz a consulta de saldo do cartão através do número do cartão do cliente.")]
        public async Task<RetornoSaldo> GetSaldo(string cardNumber)
        {
            //string URL_API = "/AssistenteVirtual.API/usuarios/cartoes/Saldo";
            string URL_API = _configuration["SaldoService:FullUrl"] ?? "https://api.ticket.edenred.com/AssistenteVirtual.API/usuarios/cartoes/Saldo";
            string TOKEN = _configuration["SaldoService:Token"] ?? "6785ea7b-3c73-4b32-a1f8-93f06834660a";
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "card_number", cardNumber },
                { "token", TOKEN }
            };

            var retorno = await _httpService.GetAsync<RetornoSaldo>(URL_API, null, headers)
                ?? throw new InvalidOperationException("The balance service returned an empty response.");

            //_telemetry.TrackEvent("SaldoService",
            //   new Dictionary<string, string>
            //   {
            //       ["Headers"] = JsonSerializer.Serialize(headers),
            //       ["URL"] = URL_API,
            //       ["Request"] = cardNumber
            //   });


            _logger.LogInformation("SaldoService: {Headers} {URL} {Request}",
                JsonSerializer.Serialize(headers),
                URL_API,
                cardNumber);

            return retorno;
        }
    }
}
