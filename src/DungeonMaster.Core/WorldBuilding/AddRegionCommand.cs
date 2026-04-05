namespace DungeonMaster.Core.WorldBuilding;

/// <summary>Command for adding a region to a world.</summary>
public sealed record AddRegionCommand
{
    /// <summary>Gets the world identifier.</summary>
    public Guid WorldId { get; init; }

    /// <summary>Gets the region name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the region description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the terrain type.</summary>
    public string? TerrainType { get; init; }

    /// <summary>Gets the political status.</summary>
    public string? PoliticalStatus { get; init; }
}
