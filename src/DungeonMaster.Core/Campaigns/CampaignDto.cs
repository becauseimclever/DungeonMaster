using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Campaigns;

/// <summary>Represents a campaign summary.</summary>
public sealed record CampaignDto
{
    /// <summary>Gets the campaign identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the campaign name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the Discord channel identifier.</summary>
    public ulong ChannelId { get; init; }

    /// <summary>Gets the Discord guild identifier.</summary>
    public ulong GuildId { get; init; }

    /// <summary>Gets a value indicating whether the campaign is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether autopilot is enabled.</summary>
    public bool AutopilotEnabled { get; init; }

    /// <summary>Gets the campaign status.</summary>
    public CampaignStatus Status { get; init; }

    /// <summary>Gets the world identifier.</summary>
    public Guid WorldId { get; init; }

    /// <summary>Gets the ruleset identifier.</summary>
    public Guid RulesetId { get; init; }

    /// <summary>Gets the player count.</summary>
    public int PlayerCount { get; init; }
}
