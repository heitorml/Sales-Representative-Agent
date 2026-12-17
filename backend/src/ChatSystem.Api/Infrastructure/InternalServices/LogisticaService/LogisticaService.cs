using Eva.Infrastructure.InternalServices.HTTP;
using Eva.Infrastructure.InternalServices.LogisticaService.Models;
using Eva.Infrastructure.InternalServices.SaldoService.Saldo;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Eva.Infrastructure.InternalServices.LogisticaService
{
    public class LogisticaService : ILogisticaService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private const string BaseAddress = "http://apidelivery-stg-logisticplatform.ticket.edenred.net/api/entrega";

        public LogisticaService(IHttpService httpService, IConfiguration configuration)
        {
            _httpService = httpService;
            _configuration = configuration;
        }

        public async Task<DeliveryResponse> GetDeliveries(DeliveryFilterRequest filter, CancellationToken cancellationToken = default)
        {
            var queryString = filter.ToQueryString();

            if (string.IsNullOrWhiteSpace(queryString))
                throw new ArgumentException("queryString must be provided", nameof(queryString));

         
            var urlResquest = $@"{BaseAddress}?{queryString}";

            var result = await _httpService.GetAsync<DeliveryResponse>(urlResquest, null, null);

            return result;
        }
    }
}
