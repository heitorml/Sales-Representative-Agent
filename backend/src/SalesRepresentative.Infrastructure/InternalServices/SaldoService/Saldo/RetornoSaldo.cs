using System.Text.Json;
using System.Text.Json.Serialization;

namespace SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo
{

    public class RetornoSaldo
    {
        [JsonPropertyName("card-balance")]
        public string? cardbalance { get; set; }
    }

}
