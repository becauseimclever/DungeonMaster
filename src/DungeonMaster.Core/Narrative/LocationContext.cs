namespace DungeonMaster.Core.Narrative;

/// <summary>Context for generating location descriptions.</summary>
/// <param name="LocationId">The location identifier.</param>
/// <param name="LocationName">The location's name.</param>
/// <param name="LocationType">The type of location.</param>
/// <param name="Description">The location's base description.</param>
/// <param name="ConnectedLocations">Names of connected locations.</param>
/// <param name="VisitCount">Number of times the location has been visited.</param>
public sealed record LocationContext(
    Guid LocationId,
    string LocationName,
    string LocationType,
    string Description,
    IReadOnlyList<string> ConnectedLocations,
    int VisitCount);
