namespace DungeonMaster.Core.Entities;

/// <summary>Represents an item in a player's inventory.</summary>
public sealed class PlayerInventoryItem : BaseEntity
{
    /// <summary>Gets or sets the player identifier.</summary>
    public Guid PlayerId { get; set; }

    /// <summary>Gets or sets the item identifier.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public int Quantity { get; set; }

    /// <summary>Gets or sets the acquisition source.</summary>
    public PlayerInventoryItemSource Source { get; set; }

    /// <summary>Gets or sets the acquisition timestamp.</summary>
    public DateTime AcquiredAtUtc { get; set; }
}
