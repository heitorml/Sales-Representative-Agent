using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.Persistence;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Infrastructure.Repositories;

internal sealed class ReissueRepository(ReissueDbContext context)
    : EfRepository<ReissueRecord, ReissueDbContext>(context), IReissueRepository
{
    public async Task<bool> ConfirmAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await Set.FindAsync([id], cancellationToken);
        if (record is null)
            return false;

        record.Status = "Confirmada";
        await Context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
