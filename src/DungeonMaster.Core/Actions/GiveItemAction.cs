namespace DungeonMaster.Core.Actions;

/// <summary>Represents an AI action that gives an item to a player.</summary>
public sealed record GiveItemAction(Guid PlayerId, Guid ItemId, int Quantity) : IAiAction;
