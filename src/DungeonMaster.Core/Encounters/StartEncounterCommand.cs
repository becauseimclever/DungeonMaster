namespace DungeonMaster.Core.Encounters;

/// <summary>Represents a request to start an encounter.</summary>
public sealed record StartEncounterCommand
{
    /// <summary>Gets the campaign identifier.</summary>
    public Guid CampaignId { get; init; }

    /// <summary>Gets the enemy identifiers.</summary>
    public IReadOnlyList<Guid> EnemyIds { get; init; } = Array.Empty<Guid>();

    /// <summary>Gets the optional location node identifier.</summary>
    public Guid? LocationNodeId { get; init; }
}
