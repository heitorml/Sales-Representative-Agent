using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Infrastructure.Repositories.Interfaces;

/// <summary>Defines queries for stored card balances.</summary>
public interface IBalanceRepository : IRepository<BalanceRecord>
{
    /// <summary>Finds a balance by card number.</summary>
    /// <param name="cardNumber">The card number to match.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The matching balance, or <see langword="null"/> when not found.</returns>
    Task<BalanceRecord?> FindByCardNumberAsync(string cardNumber, CancellationToken cancellationToken = default);
}
