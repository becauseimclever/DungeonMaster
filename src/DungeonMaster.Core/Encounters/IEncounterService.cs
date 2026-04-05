using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Encounters;

/// <summary>Service contract for encounter operations.</summary>
public interface IEncounterService
{
    /// <summary>Starts an encounter for a campaign.</summary>
    /// <param name="campaignId">Campaign identifier.</param>
    /// <param name="enemyIds">Enemy identifiers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created encounter.</returns>
    Task<Encounter> StartEncounterAsync(
        Guid campaignId,
        IReadOnlyList<Guid> enemyIds,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the active encounter for a campaign.</summary>
    /// <param name="campaignId">Campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The active encounter or <c>null</c> if none.</returns>
    Task<Encounter?> GetActiveEncounterAsync(Guid campaignId, CancellationToken cancellationToken = default);

    /// <summary>Marks an encounter enemy defeated.</summary>
    /// <param name="encounterId">Encounter identifier.</param>
    /// <param name="enemyId">Enemy identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task DefeatEnemyAsync(Guid encounterId, Guid enemyId, CancellationToken cancellationToken = default);

    /// <summary>Ends an encounter.</summary>
    /// <param name="encounterId">Encounter identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task EndEncounterAsync(Guid encounterId, CancellationToken cancellationToken = default);

    /// <summary>Rolls loot for defeated enemies in an encounter.</summary>
    /// <param name="encounterId">Encounter identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The loot results.</returns>
    Task<IReadOnlyList<LootResult>> RollLootAsync(Guid encounterId, CancellationToken cancellationToken = default);
}
