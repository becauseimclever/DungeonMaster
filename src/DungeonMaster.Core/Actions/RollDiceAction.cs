namespace DungeonMaster.Core.Actions;

/// <summary>Represents an AI action that rolls dice.</summary>
public sealed record RollDiceAction(string Expression, Guid RolledBy, Guid CampaignId) : IAiAction;
