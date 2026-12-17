using Microsoft.Extensions.Configuration;
using SalesRepresentative.Infrastructure.InternalServices.HTTP;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;

namespace SalesRepresentative.Infrastructure.InternalServices.LogisticaService
{
    public class LogisticaService : ILogisticaService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private string BaseAddress = "";

        public LogisticaService(IHttpService httpService, IConfiguration configuration)
        {
            _httpService = httpService;
            _configuration = configuration;
            BaseAddress = _configuration["LogisticaService:FullUrl"]
                ?? throw new InvalidOperationException("Configuration value 'LogisticaService:FullUrl' is required.");
        }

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
