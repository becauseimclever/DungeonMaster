namespace DungeonMaster.Core.Locations;

/// <summary>Summary of a location exit.</summary>
/// <param name="ExitId">The exit identifier.</param>
/// <param name="Direction">The direction of the exit.</param>
/// <param name="DestinationName">The name of the destination.</param>
/// <param name="IsLocked">Whether the exit is locked.</param>
public sealed record ExitSummary(
    Guid ExitId,
    Direction Direction,
    string DestinationName,
    bool IsLocked);
