using Microsoft.EntityFrameworkCore;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;

namespace SalesRepresentative.Infrastructure.Persistence.InternalServices;

/// <summary>Defines asynchronous CRUD operations for one persistence aggregate.</summary>
/// <typeparam name="TEntity">The persisted entity type.</typeparam>
public interface IRepository<TEntity> where TEntity : class, IEntity
{
    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, TEntity entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>Provides repository operations specific to card query responses.</summary>
public interface ICardRepository : IRepository<CardRecord>
{
    Task<CardRecord?> FindByRequestAsync(RequestConsultaCartao request, CancellationToken cancellationToken = default);
}

/// <summary>Provides repository operations specific to eligibility responses.</summary>
public interface IEligibilityRepository : IRepository<EligibilityRecord>
{
    Task<EligibilityRecord?> FindByDocumentNumberAsync(string documentNumber, CancellationToken cancellationToken = default);
}

/// <summary>Provides repository operations specific to enrollment requests.</summary>
public interface IEnrollmentRepository : IRepository<EnrollmentRecord>
{
}

/// <summary>Provides repository operations specific to card balances.</summary>
public interface IBalanceRepository : IRepository<BalanceRecord>
{
    Task<BalanceRecord?> FindByCardNumberAsync(string cardNumber, CancellationToken cancellationToken = default);
}

/// <summary>Provides repository operations specific to logistics delivery responses.</summary>
public interface ILogisticsRepository : IRepository<LogisticsRecord>
{
    Task<IReadOnlyList<LogisticsRecord>> SearchAsync(DeliveryFilterRequest filter, CancellationToken cancellationToken = default);
}

/// <summary>Provides repository operations specific to card reissue requests.</summary>
public interface IReissueRepository : IRepository<ReissueRecord>
{
    Task<bool> ConfirmAsync(Guid id, CancellationToken cancellationToken = default);
}

internal abstract class EfRepository<TEntity, TContext>(TContext context) : IRepository<TEntity>
    where TEntity : class, IEntity
    where TContext : DbContext
{
    protected TContext Context { get; } = context;
    protected DbSet<TEntity> Set => Context.Set<TEntity>();

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Guid id, TEntity entity, CancellationToken cancellationToken = default)
    {
        var existing = await Set.FindAsync([id], cancellationToken);
        if (existing is null)
            return false;

        Context.Entry(existing).CurrentValues.SetValues(entity);
        await Context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await Set.FindAsync([id], cancellationToken);
        if (entity is null)
            return false;

        Set.Remove(entity);
        await Context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

internal sealed class CardRepository(CardDbContext context) : EfRepository<CardRecord, CardDbContext>(context), ICardRepository
{
    public Task<CardRecord?> FindByRequestAsync(RequestConsultaCartao request, CancellationToken cancellationToken = default) =>
        Set.AsNoTracking().FirstOrDefaultAsync(record =>
            record.cpf == request.cpf && record.dataNascimento == request.dataNascimento && record.produto == request.produto
            && record.origemSolicitacao == request.origemSolicitacao && record.idUnicoSolicitacao == request.idUnicoSolicitacao,
            cancellationToken);
}

internal sealed class EligibilityRepository(EligibilityDbContext context)
    : EfRepository<EligibilityRecord, EligibilityDbContext>(context), IEligibilityRepository
{
    public Task<EligibilityRecord?> FindByDocumentNumberAsync(string documentNumber, CancellationToken cancellationToken = default) =>
        Set.AsNoTracking().FirstOrDefaultAsync(record => record.DocumentNumber == documentNumber, cancellationToken);
}

internal sealed class EnrollmentRepository(EnrollmentDbContext context)
    : EfRepository<EnrollmentRecord, EnrollmentDbContext>(context), IEnrollmentRepository
{
}

internal sealed class BalanceRepository(BalanceDbContext context)
    : EfRepository<BalanceRecord, BalanceDbContext>(context), IBalanceRepository
{
    public Task<BalanceRecord?> FindByCardNumberAsync(string cardNumber, CancellationToken cancellationToken = default) =>
        Set.AsNoTracking().FirstOrDefaultAsync(record => record.CardNumber == cardNumber, cancellationToken);
}

internal sealed class LogisticsRepository(LogisticsDbContext context)
    : EfRepository<LogisticsRecord, LogisticsDbContext>(context), ILogisticsRepository
{
    public async Task<IReadOnlyList<LogisticsRecord>> SearchAsync(DeliveryFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Hawb)) query = query.Where(record => record.Hawb == filter.Hawb);
        if (!string.IsNullOrWhiteSpace(filter.NomeColaborador)) query = query.Where(record => record.NomeColaborador == filter.NomeColaborador);
        if (filter.Pedido != 0) query = query.Where(record => record.Pedido == filter.Pedido);
        if (!string.IsNullOrWhiteSpace(filter.RazaoSocialCliente)) query = query.Where(record => record.RazaoSocialCliente == filter.RazaoSocialCliente);
        if (!string.IsNullOrWhiteSpace(filter.CnpjCliente)) query = query.Where(record => record.CnpjCliente == filter.CnpjCliente);
        return await query.ToListAsync(cancellationToken);
    }
}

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
