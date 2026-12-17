using System.Text.Json;
using System.Text.Json.Serialization;

namespace SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo
{

    /// <summary>Representa o saldo retornado para um cartão.</summary>
    public class RetornoSaldo
    {
        [JsonPropertyName("card-balance")]
        public string? cardbalance { get; set; }
    }

}
