using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Narrative;

namespace DungeonMaster.Core.Repositories;

/// <summary>Repository for narrative log operations.</summary>
public interface INarrativeLogRepository
{
    /// <summary>Creates a new narrative log entry.</summary>
    /// <param name="log">The narrative log to create.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created narrative log.</returns>
    Task<NarrativeLog> CreateAsync(NarrativeLog log, CancellationToken ct = default);

    /// <summary>Gets a narrative log by its identifier.</summary>
    /// <param name="id">The narrative log identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The narrative log, or null if not found.</returns>
    Task<NarrativeLog?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Gets narrative logs for a campaign with pagination.</summary>
    /// <param name="campaignId">The campaign identifier.</param>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="pageSize">The page size.</param>
    /// <param name="type">Optional narrative type filter.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A list of narrative logs.</returns>
    Task<IReadOnlyList<NarrativeLog>> GetByCampaignAsync(
        Guid campaignId,
        int page,
        int pageSize,
        NarrativeType? type,
        CancellationToken ct = default);

    /// <summary>Counts narrative logs for a campaign.</summary>
    /// <param name="campaignId">The campaign identifier.</param>
    /// <param name="type">Optional narrative type filter.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The count of narrative logs.</returns>
    Task<int> CountByCampaignAsync(Guid campaignId, NarrativeType? type, CancellationToken ct = default);

    /// <summary>Updates an existing narrative log.</summary>
    /// <param name="log">The narrative log to update.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task UpdateAsync(NarrativeLog log, CancellationToken ct = default);
}
