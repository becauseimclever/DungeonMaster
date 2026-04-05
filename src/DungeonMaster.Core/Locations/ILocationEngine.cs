namespace DungeonMaster.Core.Locations;

/// <summary>Service for location-based operations.</summary>
public interface ILocationEngine
{
    /// <summary>Attempts to move the campaign in the specified direction or to a destination.</summary>
    /// <param name="campaignId">The campaign ID.</param>
    /// <param name="command">The movement command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The movement result.</returns>
    Task<MovementResult> MoveAsync(Guid campaignId, MoveCommand command, CancellationToken cancellationToken = default);

    /// <summary>Gets the current location snapshot for the campaign.</summary>
    /// <param name="campaignId">The campaign ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The current location snapshot.</returns>
    Task<LocationSnapshot> GetCurrentLocationAsync(Guid campaignId, CancellationToken cancellationToken = default);

    /// <summary>Gets available exits from the current location.</summary>
    /// <param name="campaignId">The campaign ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of available exits.</returns>
    Task<IReadOnlyList<LocationExit>> GetAvailableExitsAsync(Guid campaignId, CancellationToken cancellationToken = default);

    /// <summary>Looks around at the current location.</summary>
    /// <param name="campaignId">The campaign ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The location snapshot.</returns>
    Task<LocationSnapshot> LookAsync(Guid campaignId, CancellationToken cancellationToken = default);
}
