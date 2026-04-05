using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Repositories;

/// <summary>Generic async CRUD repository abstraction.</summary>
/// <typeparam name="T">The entity type, must derive from <see cref="BaseEntity"/>.</typeparam>
public interface IRepository<T>
    where T : BaseEntity
{
    /// <summary>Gets an entity by its identifier.</summary>
    /// <param name="id">The entity identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity, or <c>null</c> if not found.</returns>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Gets all entities.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A read-only list of all entities.</returns>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets an entity by its name.</summary>
    /// <param name="name">The entity name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity, or <c>null</c> if not found.</returns>
    Task<T?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>Gets entities by a type discriminator.</summary>
    /// <param name="type">The discriminator type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A read-only list of entities matching the type.</returns>
    Task<IReadOnlyList<T>> GetByTypeAsync(string type, CancellationToken cancellationToken = default);

    /// <summary>Gets an entity by Discord guild and channel identifiers.</summary>
    /// <param name="guildId">Discord guild identifier.</param>
    /// <param name="channelId">Discord channel identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity, or <c>null</c> if not found.</returns>
    Task<T?> GetByChannelAsync(
        ulong guildId,
        ulong channelId,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a new entity and persists it.</summary>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The added entity with generated values populated.</returns>
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing entity and persists the change.</summary>
    /// <param name="entity">The entity to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated entity.</returns>
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Deletes an entity and persists the change.</summary>
    /// <param name="id">The entity identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Finds a single entity matching the specified predicate.</summary>
    /// <param name="predicate">The filter predicate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The first entity matching the predicate, or <c>null</c> if none match.</returns>
    Task<T?> FindAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>Gets an entity matching the specified predicate.</summary>
    /// <param name="predicate">The filter predicate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The first entity matching the predicate, or <c>null</c> if none match.</returns>
    Task<T?> GetByConditionAsync(
        System.Linq.Expressions.Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);
}
