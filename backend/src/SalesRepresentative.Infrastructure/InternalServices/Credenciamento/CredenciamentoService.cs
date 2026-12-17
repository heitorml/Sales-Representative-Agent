using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using System.Text;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.Credenciamento
{
    public class CredenciamentoService : ICredenciamentoService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        //private readonly TelemetryClient _telemetry;
        private readonly ILogger<CredenciamentoService> _logger;
        public CredenciamentoService(
            IHttpService httpService,
            IConfiguration configuration,
            //TelemetryClient telemetry,
            ILogger<CredenciamentoService> logger)
        {
            this._httpService = httpService;
            _configuration = configuration;
            //_telemetry = telemetry;
            _logger = logger;
        }
        public async Task<HttpResponseMessage> RequestHabilitacao(RequestHabilitacao request)
        {
            var URL_API = _configuration["EligibilityService:FullUrlCredenciamento"]
                ?? throw new InvalidOperationException("Configuration value 'EligibilityService:FullUrlCredenciamento' is required.");
            var username = _configuration["EligibilityService:User"];
            var password = _configuration["EligibilityService:Password"];
            var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
            var basicAuth = Convert.ToBase64String(byteArray);
            var json = JsonSerializer.Serialize(request);

            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "Authorization",  $"Basic {basicAuth}" }
            };

            //LOGS do POD
            Console.WriteLine($"URL: {URL_API}");

            _logger.LogInformation(@$"CredenciamentoService - ROTA URL: {URL_API}");
            _logger.LogInformation(@$"CredenciamentoService - REQUEST HEADER: {JsonSerializer.Serialize(headers)}");
            _logger.LogInformation(@$"CredenciamentoService - REQUEST PAYLOAD: {json}");


            var response = await _httpService.PostAsync(URL_API, json, headers);

            //_telemetry.TrackEvent("CredenciamentoService",
            // new Dictionary<string, string>
            // {
            //     ["Headers"] = JsonSerializer.Serialize(headers),
            //     ["URL"] = URL_API,
            //     ["Request"] = JsonSerializer.Serialize(request)
            // });

            //_telemetry.TrackTrace("CredenciamentoService",
            //  new Dictionary<string, string>
            //  {
            //      ["Headers"] = JsonSerializer.Serialize(headers),
            //      ["URL"] = URL_API,
            //      ["Request"] = JsonSerializer.Serialize(request)
            //  });

            _logger.LogInformation("CredenciamentoService: {Headers} {URL} {Request}",
                JsonSerializer.Serialize(headers),
                URL_API,
                JsonSerializer.Serialize(request));

            return response;
        }
    }
}
