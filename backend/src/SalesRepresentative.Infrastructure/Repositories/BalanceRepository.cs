using Microsoft.EntityFrameworkCore;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.Persistence;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Infrastructure.Repositories;

internal sealed class BalanceRepository(BalanceDbContext context)
    : EfRepository<BalanceRecord, BalanceDbContext>(context), IBalanceRepository
{
    public Task<BalanceRecord?> FindByCardNumberAsync(
        string cardNumber, 
        CancellationToken cancellationToken = default) =>  
            Set.AsNoTracking().FirstOrDefaultAsync(
                    record => record.CardNumber == cardNumber, 
                    cancellationToken);
        }
