namespace DungeonMaster.Core.Items;

/// <summary>Represents an item update request.</summary>
public sealed record UpdateItemCommand
{
    /// <summary>Gets the item identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the updated name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the updated description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the updated rarity.</summary>
    public string? Rarity { get; init; }

    /// <summary>Gets the updated weight.</summary>
    public decimal? Weight { get; init; }

    /// <summary>Gets the updated value.</summary>
    public decimal? Value { get; init; }

    /// <summary>Gets the updated availability flag.</summary>
    public bool? IsAvailable { get; init; }
}
