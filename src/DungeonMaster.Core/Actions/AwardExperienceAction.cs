namespace DungeonMaster.Core.Actions;

/// <summary>Represents an AI action that awards experience points to players.</summary>
public sealed record AwardExperienceAction(IReadOnlyList<Guid> PlayerIds, int Amount) : IAiAction;
