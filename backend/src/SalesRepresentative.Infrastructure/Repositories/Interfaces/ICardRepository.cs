using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;

namespace SalesRepresentative.Infrastructure.Repositories.Interfaces;

/// <summary>Defines queries for card response records.</summary>
public interface ICardRepository : IRepository<CardRecord>
{
    /// <summary>Finds the stored response matching the card query.</summary>
    /// <param name="request">The request criteria to match.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The matching card response, or <see langword="null"/> when not found.</returns>
    Task<CardRecord?> FindByRequestAsync(RequestConsultaCartao request, CancellationToken cancellationToken = default);
}
