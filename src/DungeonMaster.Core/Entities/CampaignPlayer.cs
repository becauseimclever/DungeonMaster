namespace DungeonMaster.Core.Entities;

/// <summary>Represents a player enrolled in a campaign.</summary>
public class CampaignPlayer : BaseEntity
{
    /// <summary>Gets or sets the campaign identifier.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the campaign.</summary>
    public Campaign? Campaign { get; set; }

    /// <summary>Gets or sets the Discord user identifier.</summary>
    public ulong DiscordUserId { get; set; }

    /// <summary>Gets or sets the UTC time when the player joined.</summary>
    public DateTime JoinedAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the player is active.</summary>
    public bool IsActive { get; set; } = true;
}
