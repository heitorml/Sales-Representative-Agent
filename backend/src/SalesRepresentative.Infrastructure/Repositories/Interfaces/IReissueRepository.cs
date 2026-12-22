using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Infrastructure.Repositories.Interfaces;

/// <summary>Defines persistence and confirmation operations for reissue requests.</summary>
public interface IReissueRepository : IRepository<ReissueRecord>
{
    /// <summary>Confirms a reissue request.</summary>
    /// <param name="id">The identifier of the reissue request.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns><see langword="true"/> when the request was confirmed; otherwise, <see langword="false"/>.</returns>
    Task<bool> ConfirmAsync(Guid id, CancellationToken cancellationToken = default);
}
