namespace DungeonMaster.Core.Entities;

/// <summary>Represents a campaign-scoped narrative flag.</summary>
public sealed class NarrativeFlag : BaseEntity
{
    /// <summary>Gets or sets the campaign identifier.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the flag name.</summary>
    public string FlagName { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the flag is set.</summary>
    public bool Value { get; set; }

    /// <summary>Gets or sets the timestamp when the flag was set.</summary>
    public DateTime SetAtUtc { get; set; }
}
