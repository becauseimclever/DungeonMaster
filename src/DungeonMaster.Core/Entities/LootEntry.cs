namespace DungeonMaster.Core.Entities;

/// <summary>Represents a loot table entry.</summary>
public class LootEntry : BaseEntity
{
    /// <summary>Gets or sets the loot table identifier.</summary>
    public Guid LootTableId { get; set; }

    /// <summary>Gets or sets the item identifier.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the drop chance (0.0 to 1.0).</summary>
    public decimal DropChance { get; set; }

    /// <summary>Gets or sets the minimum quantity.</summary>
    public int MinQuantity { get; set; } = 1;

    /// <summary>Gets or sets the maximum quantity.</summary>
    public int MaxQuantity { get; set; } = 1;
}
