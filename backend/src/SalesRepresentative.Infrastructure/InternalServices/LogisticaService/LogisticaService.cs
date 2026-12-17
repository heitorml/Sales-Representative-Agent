using Microsoft.Extensions.Configuration;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;

namespace SalesRepresentative.Infrastructure.InternalServices.LogisticaService
{
    /// <summary>Consulta entregas na plataforma logística usando os filtros fornecidos.</summary>
    public class LogisticaService : ILogisticaService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private string BaseAddress = "";

        /// <summary>Inicializa uma nova instância da classe <see cref="LogisticaService"/>.</summary>
        /// <param name="httpService">O cliente HTTP usado para consultar a plataforma logística.</param>
        /// <param name="configuration">A configuração que fornece o endereço da API logística.</param>
        /// <exception cref="InvalidOperationException">O endereço da API logística não está configurado.</exception>
        public LogisticaService(IHttpService httpService, IConfiguration configuration)
        {
            _httpService = httpService;
            _configuration = configuration;
            BaseAddress = _configuration["LogisticaService:FullUrl"]
                ?? throw new InvalidOperationException("Configuration value 'LogisticaService:FullUrl' is required.");
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">Nenhum filtro válido foi informado.</exception>
        /// <exception cref="InvalidOperationException">A API retorna uma resposta vazia.</exception>
        public async Task<DeliveryResponse> GetDeliveries(DeliveryFilterRequest filter, CancellationToken cancellationToken = default)
        {
            var queryString = filter.ToQueryString();

            if (string.IsNullOrWhiteSpace(queryString))
                throw new ArgumentException("queryString must be provided", nameof(queryString));


            var urlResquest = $@"{BaseAddress}?{queryString}";

            var result = await _httpService.GetAsync<DeliveryResponse>(urlResquest, null, null)
                ?? throw new InvalidOperationException("The delivery service returned an empty response.");

            return result;
        }
    }
}
