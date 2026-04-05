namespace DungeonMaster.Core.WorldBuilding;

/// <summary>Command for creating a new world.</summary>
public sealed record CreateWorldCommand
{
    /// <summary>Gets the world name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the world description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the tone and mood descriptors.</summary>
    public string? ToneMood { get; init; }

    /// <summary>Gets the creation lore text.</summary>
    public string? CreationLore { get; init; }
}
