using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Infrastructure.Repositories.Interfaces;

/// <summary>Defines asynchronous CRUD operations for a persisted domain entity.</summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
public interface IRepository<TEntity> where TEntity : class, IEntity
{
    /// <summary>Gets all entities without tracking them in the current context.</summary>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The entities found.</returns>
    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets an entity by its identifier without tracking it.</summary>
    /// <param name="id">The entity identifier.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The entity, or <see langword="null"/> when it does not exist.</returns>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Adds an entity and saves the change.</summary>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing entity and saves the change.</summary>
    /// <param name="id">The identifier of the entity to update.</param>
    /// <param name="entity">The new entity values.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns><see langword="true"/> when an entity was updated; otherwise, <see langword="false"/>.</returns>
    Task<bool> UpdateAsync(Guid id, TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Deletes an entity and saves the change.</summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns><see langword="true"/> when an entity was deleted; otherwise, <see langword="false"/>.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
