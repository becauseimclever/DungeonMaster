namespace DungeonMaster.Core.Items;

/// <summary>Represents an item creation request.</summary>
public sealed record CreateItemCommand
{
    /// <summary>Gets the item name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the item description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the item type.</summary>
    public string? ItemType { get; init; }

    /// <summary>Gets the item rarity.</summary>
    public string? Rarity { get; init; }

    /// <summary>Gets the item weight.</summary>
    public decimal Weight { get; init; }

    /// <summary>Gets the item value.</summary>
    public decimal Value { get; init; }

    /// <summary>Gets a value indicating whether the item is available.</summary>
    public bool IsAvailable { get; init; } = true;
}
