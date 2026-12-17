using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;
using System.ComponentModel;
using System.Text.Json;

namespace SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService
{
    /// <summary>Obtém o saldo de um cartão por meio da API de saldos.</summary>
    public class SaldoService : ISaldoService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SaldoService> _logger;
        /// <summary>Inicializa uma nova instância da classe <see cref="SaldoService"/>.</summary>
        /// <param name="httpService">O cliente HTTP usado para consultar a API.</param>
        /// <param name="configuration">A configuração do endereço e do token do serviço.</param>
        /// <param name="logger">O logger usado para registrar a consulta.</param>
        public SaldoService(
            IHttpService httpService,
            IConfiguration configuration,
            ILogger<SaldoService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }


        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">O endereço ou token não está configurado, ou a API retorna uma resposta vazia.</exception>
        [Description("Faz a consulta de saldo do cartão através do número do cartão do cliente.")]
        public async Task<RetornoSaldo> GetSaldo(string cardNumber)
        {
      
            string URL_API = _configuration["SaldoService:FullUrl"] ?? throw new InvalidOperationException("Configuration value 'SaldoService' is required."); 
            string TOKEN = _configuration["SaldoService:Token"] ?? throw new InvalidOperationException("Configuration value 'SaldoService' is required."); ;
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "card_number", cardNumber },
                { "token", TOKEN }
            };

            var retorno = await _httpService.GetAsync<RetornoSaldo>(URL_API, null, headers)
                ?? throw new InvalidOperationException("The balance service returned an empty response.");

            _logger.LogInformation("SaldoService: {Headers} {URL} {Request}",
                JsonSerializer.Serialize(headers),
                URL_API,
                cardNumber);

            return retorno;
        }
    }
}
