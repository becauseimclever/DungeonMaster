namespace DungeonMaster.Core.Entities;

/// <summary>Specifies how a player acquired an inventory item.</summary>
public enum PlayerInventoryItemSource
{
    /// <summary>Item was awarded by the AI.</summary>
    AiDrop = 0,

    /// <summary>Item was awarded by the Human DM.</summary>
    HumanDmAwarded = 1,

    /// <summary>Item was part of starting inventory.</summary>
    Starting = 2,
}
