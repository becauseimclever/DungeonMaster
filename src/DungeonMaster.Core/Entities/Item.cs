namespace DungeonMaster.Core.Entities;

/// <summary>Represents a catalog item.</summary>
public class Item : BaseEntity
{
    /// <summary>Gets or sets the item name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the item description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the item type.</summary>
    public string ItemType { get; set; } = global::DungeonMaster.Core.Entities.ItemType.Generic.ToString();

    /// <summary>Gets or sets the item rarity.</summary>
    public string Rarity { get; set; } = ItemRarity.Common.ToString();

    /// <summary>Gets or sets the item weight.</summary>
    public decimal Weight { get; set; }

    /// <summary>Gets or sets the item value.</summary>
    public decimal Value { get; set; }

    /// <summary>Gets or sets a value indicating whether the item is available.</summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>Gets or sets the optional image identifier.</summary>
    /// <remarks>TODO: Add FK/navigation to StoredImage when spec #17 lands.</remarks>
    public Guid? ImageId { get; set; }

    /// <summary>Gets or sets the optional ruleset identifier.</summary>
    public Guid? RulesetId { get; set; }
}
