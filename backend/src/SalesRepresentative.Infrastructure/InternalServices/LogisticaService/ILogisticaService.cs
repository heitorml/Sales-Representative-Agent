using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;

namespace SalesRepresentative.Infrastructure.InternalServices.LogisticaService
{
    /// <summary>Define a consulta de entregas por filtros logísticos.</summary>
    public interface ILogisticaService
    {
        /// <summary>Obtém as entregas que correspondem aos filtros informados.</summary>
        /// <param name="filter">Os critérios usados para localizar as entregas.</param>
        /// <param name="cancellationToken">O token que permite cancelar a operação.</param>
        /// <returns>A resposta contendo as entregas encontradas.</returns>
        Task<DeliveryResponse> GetDeliveries(DeliveryFilterRequest filter, CancellationToken cancellationToken = default);
    }
}
