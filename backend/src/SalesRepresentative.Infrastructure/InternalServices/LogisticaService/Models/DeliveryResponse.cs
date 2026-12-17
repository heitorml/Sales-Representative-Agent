namespace SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models
{
    /// <summary>Representa o conjunto de entregas retornado pela consulta logística.</summary>
    public class DeliveryResponse
    {
        public List<DeliveryListResponse> Items { get; set; } = [];
    }
}
