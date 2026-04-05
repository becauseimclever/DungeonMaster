namespace DungeonMaster.Core.Encounters;

/// <summary>Represents a loot outcome.</summary>
/// <param name="ItemId">The item identifier.</param>
/// <param name="ItemName">The item name.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record LootResult(Guid ItemId, string ItemName, int Quantity);
