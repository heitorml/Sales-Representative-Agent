using Microsoft.EntityFrameworkCore;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.Persistence;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Infrastructure.Repositories;

internal sealed class EligibilityRepository(EligibilityDbContext context)
    : EfRepository<EligibilityRecord, EligibilityDbContext>(context), IEligibilityRepository
{
    public Task<EligibilityRecord?> FindByDocumentNumberAsync(
        string documentNumber, 
        CancellationToken cancellationToken = default) =>
            Set.AsNoTracking()
               .FirstOrDefaultAsync(
                    record => record.DocumentNumber == documentNumber, 
                    cancellationToken);
}
