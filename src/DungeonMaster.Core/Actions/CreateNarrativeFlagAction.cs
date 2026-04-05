namespace DungeonMaster.Core.Actions;

/// <summary>Represents an AI action that creates or updates a narrative flag.</summary>
public sealed record CreateNarrativeFlagAction(Guid CampaignId, string FlagName, bool Value) : IAiAction;
