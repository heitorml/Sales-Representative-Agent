using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService
{
    /// <summary>Consulta dados de cartão por meio da API interna de cartões.</summary>
    public class ConsultaCartaoService : IConsultaCartao
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        //private readonly TelemetryClient _telemetry;
        private readonly ILogger<ConsultaCartaoService> _logger;

        /// <summary>Inicializa uma nova instância da classe <see cref="ConsultaCartaoService"/>.</summary>
        /// <param name="httpService">O cliente HTTP usado para acessar a API de cartões.</param>
        /// <param name="configuration">A configuração que fornece o endereço da API.</param>
        /// <param name="logger">O logger usado para registrar a consulta.</param>
        public ConsultaCartaoService(
            IHttpService httpService,
            IConfiguration configuration,
            ILogger<ConsultaCartaoService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">O endereço da API não está configurado ou a resposta não contém dados.</exception>
        public async Task<ResponseConsultaCartao> ConsultarCartao(RequestConsultaCartao request)
        {
            var URL_API = _configuration["ConsultaService:FullUrl"] ?? 
                throw new InvalidOperationException("Configuration value 'ConsultaService:FullUrl' is required.");
           
            var retorno = await _httpService.PostAsync<ResponseConsultaCartao>(URL_API, JsonSerializer.Serialize(request))
                ?? throw new InvalidOperationException("A consulta de cartão retornou uma resposta vazia.");

  
            _logger.LogInformation("ConsultarCartaoService: {URL} {Request}",
                URL_API,
                JsonSerializer.Serialize(request));

            return retorno;
        }
    }
}
