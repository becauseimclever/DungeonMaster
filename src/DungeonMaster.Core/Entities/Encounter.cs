using DungeonMaster.Core.Locations;

namespace DungeonMaster.Core.Entities;

/// <summary>Represents a campaign encounter.</summary>
public class Encounter : BaseEntity
{
    /// <summary>Gets or sets the campaign identifier.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the optional location node identifier.</summary>
    public Guid? LocationNodeId { get; set; }

    /// <summary>Gets or sets the location node navigation.</summary>
    public LocationNode? LocationNode { get; set; }

    /// <summary>Gets or sets the encounter status.</summary>
    public EncounterStatus Status { get; set; } = EncounterStatus.Pending;

    /// <summary>Gets or sets the encounter start timestamp (UTC).</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets the encounter end timestamp (UTC).</summary>
    public DateTime? EndedAt { get; set; }

    /// <summary>Gets or sets the encounter enemies.</summary>
    public ICollection<EncounterEnemy> Enemies { get; set; } = new List<EncounterEnemy>();
}
