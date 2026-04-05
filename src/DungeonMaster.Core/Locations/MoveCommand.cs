namespace DungeonMaster.Core.Locations;

/// <summary>Command to move to a new location.</summary>
/// <param name="Direction">Optional directional movement.</param>
/// <param name="DestinationName">Optional destination name for travel.</param>
/// <param name="DestinationId">Optional destination ID for direct travel.</param>
public sealed record MoveCommand(
    Direction? Direction,
    string? DestinationName,
    Guid? DestinationId);
