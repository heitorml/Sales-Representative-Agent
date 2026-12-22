using Microsoft.EntityFrameworkCore;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;
using SalesRepresentative.Infrastructure.Persistence;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Infrastructure.Repositories;

internal sealed class LogisticsRepository(LogisticsDbContext context)
    : EfRepository<LogisticsRecord, LogisticsDbContext>(context), ILogisticsRepository
{
    public async Task<IReadOnlyList<LogisticsRecord>> SearchAsync(
        DeliveryFilterRequest filter, 
        CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Hawb)) 
            query = query.Where(record => record.Hawb == filter.Hawb);

        if (!string.IsNullOrWhiteSpace(filter.NomeColaborador))
            query = query.Where(record => record.NomeColaborador == filter.NomeColaborador);

        if (filter.Pedido != 0) 
            query = query.Where(record => record.Pedido == filter.Pedido);

        if (!string.IsNullOrWhiteSpace(filter.RazaoSocialCliente)) 
            query = query.Where(record => record.RazaoSocialCliente == filter.RazaoSocialCliente);

        if (!string.IsNullOrWhiteSpace(filter.CnpjCliente))
            query = query.Where(record => record.CnpjCliente == filter.CnpjCliente);

        return await query.ToListAsync(cancellationToken);
    }
}
