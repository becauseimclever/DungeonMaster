using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.WorldBuilding;

/// <summary>Service contract for world-building operations.</summary>
public interface IWorldService
{
    /// <summary>Creates a new world.</summary>
    /// <param name="command">Create command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created world DTO.</returns>
    Task<WorldDto> CreateWorldAsync(CreateWorldCommand command, CancellationToken cancellationToken = default);

    /// <summary>Gets a world by identifier.</summary>
    /// <param name="id">World identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The world DTO or null if not found.</returns>
    Task<WorldDto?> GetWorldAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Gets all worlds.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of world DTOs.</returns>
    Task<IReadOnlyList<WorldDto>> GetAllWorldsAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds a region to a world.</summary>
    /// <param name="command">Add region command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created region.</returns>
    Task<Region> AddRegionAsync(AddRegionCommand command, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing world.</summary>
    /// <param name="command">Update command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated world DTO.</returns>
    Task<WorldDto> UpdateWorldAsync(UpdateWorldCommand command, CancellationToken cancellationToken = default);

    /// <summary>Deletes a world.</summary>
    /// <param name="id">World identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task DeleteWorldAsync(Guid id, CancellationToken cancellationToken = default);
}
