namespace DungeonMaster.Core.Locations;

/// <summary>Snapshot of a location's current state.</summary>
/// <param name="LocationName">The location name.</param>
/// <param name="Type">The location node type.</param>
/// <param name="Description">The location description.</param>
/// <param name="VisibleExits">List of visible exits.</param>
/// <param name="VisibleItems">List of visible items.</param>
public sealed record LocationSnapshot(
    string LocationName,
    LocationNodeType Type,
    string Description,
    IReadOnlyList<ExitSummary> VisibleExits,
    IReadOnlyList<string> VisibleItems);
