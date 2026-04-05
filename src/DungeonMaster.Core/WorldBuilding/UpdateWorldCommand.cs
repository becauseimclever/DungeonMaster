namespace DungeonMaster.Core.WorldBuilding;

/// <summary>Command for updating an existing world.</summary>
public sealed record UpdateWorldCommand
{
    /// <summary>Gets the world identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the world name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the world description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the tone and mood descriptors.</summary>
    public string? ToneMood { get; init; }

    /// <summary>Gets the creation lore text.</summary>
    public string? CreationLore { get; init; }
}
