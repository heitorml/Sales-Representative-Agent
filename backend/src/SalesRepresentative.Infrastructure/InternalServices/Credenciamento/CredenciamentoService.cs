using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using System.Text;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.Credenciamento
{
    /// <summary>Envia solicitações de habilitação para a API de credenciamento.</summary>
    public class CredenciamentoService : ICredenciamentoService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CredenciamentoService> _logger;
        /// <summary>Inicializa uma nova instância da classe <see cref="CredenciamentoService"/>.</summary>
        /// <param name="httpService">O cliente HTTP usado para enviar a solicitação.</param>
        /// <param name="configuration">A configuração do endereço e das credenciais do serviço.</param>
        /// <param name="logger">O logger usado para registrar os dados da operação.</param>
        public CredenciamentoService(
            IHttpService httpService,
            IConfiguration configuration,
            ILogger<CredenciamentoService> logger)
        {
            this._httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }
        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">O endereço da API de credenciamento não está configurado.</exception>
        public async Task<HttpResponseMessage> RequestHabilitacao(RequestHabilitacao request)
        {
            var URL_API = _configuration["EligibilityService:FullUrlCredenciamento"]
                ?? throw new InvalidOperationException("Configuration value 'EligibilityService:FullUrlCredenciamento' is required.");
           
            var username = _configuration["EnrollmentService:User"]
                ?? _configuration["EligibilityService:User"];
            var password = _configuration["EnrollmentService:Password"]
                ?? _configuration["EligibilityService:Password"];
            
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

            _logger.LogInformation("CredenciamentoService: {Headers} {URL} {Request}",
                JsonSerializer.Serialize(headers),
                URL_API,
                JsonSerializer.Serialize(request));

            return response;
        }
    }
}
