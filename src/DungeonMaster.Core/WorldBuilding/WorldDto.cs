namespace DungeonMaster.Core.WorldBuilding;

/// <summary>Represents a world summary for API and UI consumers.</summary>
public sealed record WorldDto
{
    /// <summary>Gets the world identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the world name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the world description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the tone and mood descriptors.</summary>
    public string? ToneMood { get; init; }

    /// <summary>Gets the creation lore text.</summary>
    public string? CreationLore { get; init; }

    /// <summary>Gets the number of regions in the world.</summary>
    public int RegionCount { get; init; }
}
