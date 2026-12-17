using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using System.Text;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade
{
    /// <summary>Consulta a elegibilidade de clientes por meio da API interna correspondente.</summary>
    public class EligibilityService : IEligibilityService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EligibilityService> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="EligibilityService"/>.</summary>
        /// <param name="httpService">O cliente HTTP usado para enviar a consulta.</param>
        /// <param name="configuration">A configuração do endereço e das credenciais do serviço.</param>
        /// <param name="logger">O logger usado para registrar a solicitação e a resposta.</param>
        public EligibilityService(
            IHttpService httpService,
            IConfiguration configuration,
            ILogger<EligibilityService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }
        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">O endereço da API de elegibilidade não está configurado.</exception>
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

          
            _logger.LogInformation(@$"EligibilityService:  {URL_API}  REQUEST: {json}  RESPONSE: {response}");

            return response;
        }
    }
}
