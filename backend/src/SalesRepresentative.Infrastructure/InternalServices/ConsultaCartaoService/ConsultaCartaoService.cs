using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService
{
    public class ConsultaCartaoService : IConsultaCartao
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        //private readonly TelemetryClient _telemetry;
        private readonly ILogger<ConsultaCartaoService> _logger;

        public ConsultaCartaoService(
            IHttpService httpService,
            IConfiguration configuration,
            //TelemetryClient telemetry,
            ILogger<ConsultaCartaoService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            //_telemetry = telemetry;
            _logger = logger;
        }

        public async Task<ResponseConsultaCartao> ConsultarCartao(RequestConsultaCartao request)
        {
            var URL_API = _configuration["ConsultaService:FullUrl"] ?? "http://apiticketautoservicos.lanet.accorservices.net/Edenred.AssistenteVirtual.ConsultaApi/api/Cartao/Consultar";
            var retorno = await _httpService.PostAsync<ResponseConsultaCartao>(URL_API, JsonSerializer.Serialize(request))
                ?? throw new InvalidOperationException("A consulta de cartão retornou uma resposta vazia.");

            //_telemetry.TrackEvent("ConsultarCartaoService",
            //  new Dictionary<string, string>
            //  {
            //      ["URL"] = URL_API,
            //      ["Request"] = JsonSerializer.Serialize(request)
            //  });

            _logger.LogInformation("ConsultarCartaoService: {URL} {Request}",
                URL_API,
                JsonSerializer.Serialize(request));

            return retorno;
        }
    }
}
