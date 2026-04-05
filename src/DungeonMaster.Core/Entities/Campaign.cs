namespace DungeonMaster.Core.Entities;

/// <summary>Represents a campaign bound to a Discord channel.</summary>
public class Campaign : BaseEntity
{
    /// <summary>Gets or sets the campaign name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the Discord channel identifier.</summary>
    public ulong ChannelId { get; set; }

    /// <summary>Gets or sets the Discord guild identifier.</summary>
    public ulong GuildId { get; set; }

    /// <summary>Gets or sets a value indicating whether the campaign is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether autopilot is enabled.</summary>
    public bool AutopilotEnabled { get; set; } = false;

    /// <summary>Gets or sets the campaign status.</summary>
    public CampaignStatus Status { get; set; } = CampaignStatus.Initializing;

    /// <summary>Gets or sets the world identifier.</summary>
    public Guid WorldId { get; set; }

    /// <summary>Gets or sets the ruleset identifier.</summary>
    public Guid RulesetId { get; set; }

    /// <summary>Gets or sets the world.</summary>
    public World? World { get; set; }

    /// <summary>Gets or sets the ruleset.</summary>
    public Ruleset? Ruleset { get; set; }

    /// <summary>Gets or sets the enrolled players.</summary>
    public ICollection<CampaignPlayer> Players { get; set; } = new List<CampaignPlayer>();
}
