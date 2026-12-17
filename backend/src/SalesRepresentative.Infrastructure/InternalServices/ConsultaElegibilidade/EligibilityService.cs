using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using System.Text;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade
{
    public class EligibilityService : IEligibilityService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        //private readonly TelemetryClient _telemetry;
        private readonly ILogger<EligibilityService> _logger;

        public EligibilityService(
            IHttpService httpService,
            IConfiguration configuration,
            //TelemetryClient telemetry,
            ILogger<EligibilityService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            //_telemetry = telemetry;
            _logger = logger;
        }
        public async Task<HttpResponseMessage> GetEligibilityAsync(EligibilityRequest request)
        {
            var URL_API = _configuration["EligibilityService:FullUrl"]
                ?? throw new InvalidOperationException("Configuration value 'EligibilityService:FullUrl' is required.");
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

            _logger.LogInformation(@$"Eligibility - EligibilityService ROTA: {URL_API}");
            _logger.LogInformation(@$"Eligibility - EligibilityService REQUEST PAYLOAD: {json}");

            var response = await _httpService.PostAsync(URL_API, json, headers);

            //_telemetry.TrackEvent("RequestEligibility",
            //    new Dictionary<string, string>
            //    {
            //        ["URL"] = URL_API,
            //        ["Request"] = json
            //    });


            //_telemetry.TrackTrace("RequestEligibility",
            // new Dictionary<string, string>
            // {
            //     ["Message"] = $"{JsonSerializer.Serialize(request)}"
            // });

            _logger.LogInformation(@$"EligibilityService:  {URL_API}  REQUEST: {json}  RESPONSE: {response}");

            return response;
        }
    }
}
