using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Enemies;

/// <summary>Service contract for enemy operations.</summary>
public interface IEnemyService
{
    /// <summary>Gets all enemies.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The enemy list.</returns>
    Task<IReadOnlyList<Enemy>> GetEnemiesAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets an enemy by identifier.</summary>
    /// <param name="id">Enemy identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The enemy or <c>null</c> if not found.</returns>
    Task<Enemy?> GetEnemyAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Creates an enemy.</summary>
    /// <param name="command">Creation command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created enemy.</returns>
    Task<Enemy> CreateEnemyAsync(CreateEnemyCommand command, CancellationToken cancellationToken = default);

    /// <summary>Updates an enemy.</summary>
    /// <param name="enemy">Enemy to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated enemy.</returns>
    Task<Enemy> UpdateEnemyAsync(Enemy enemy, CancellationToken cancellationToken = default);

    /// <summary>Deletes an enemy.</summary>
    /// <param name="id">Enemy identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task DeleteEnemyAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Sets the enemy image identifier.</summary>
    /// <param name="enemyId">Enemy identifier.</param>
    /// <param name="imageId">Image identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated enemy or <c>null</c> if not found.</returns>
    Task<Enemy?> SetEnemyImageAsync(Guid enemyId, Guid imageId, CancellationToken cancellationToken = default);

    /// <summary>Updates the loot table for an enemy.</summary>
    /// <param name="enemyId">Enemy identifier.</param>
    /// <param name="entries">Loot entries.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated enemy or <c>null</c> if not found.</returns>
    Task<Enemy?> UpdateLootTableAsync(
        Guid enemyId,
        IReadOnlyList<LootEntry> entries,
        CancellationToken cancellationToken = default);
}
