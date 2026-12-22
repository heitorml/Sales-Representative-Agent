using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Infrastructure.Repositories.Interfaces;

/// <summary>Defines queries for stored eligibility responses.</summary>
public interface IEligibilityRepository : IRepository<EligibilityRecord>
{
    /// <summary>Finds an eligibility response by document number.</summary>
    /// <param name="documentNumber">The document number to match.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The matching response, or <see langword="null"/> when not found.</returns>
    Task<EligibilityRecord?> FindByDocumentNumberAsync(string documentNumber, CancellationToken cancellationToken = default);
}
