using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;

namespace SalesRepresentative.Infrastructure.Repositories.Interfaces;

/// <summary>Defines logistics record queries.</summary>
public interface ILogisticsRepository : IRepository<LogisticsRecord>
{
    /// <summary>Searches stored deliveries using the supplied filters.</summary>
    /// <param name="filter">The delivery search criteria.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The records matching the supplied filters.</returns>
    Task<IReadOnlyList<LogisticsRecord>> SearchAsync(DeliveryFilterRequest filter, CancellationToken cancellationToken = default);
}
