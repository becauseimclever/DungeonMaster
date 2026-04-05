namespace DungeonMaster.Core.Campaigns;

/// <summary>Represents a request to initialize a campaign.</summary>
public sealed record InitializeCampaignCommand
{
    /// <summary>Gets the campaign name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the Discord channel identifier.</summary>
    public ulong ChannelId { get; init; }

    /// <summary>Gets the Discord guild identifier.</summary>
    public ulong GuildId { get; init; }

    /// <summary>Gets the world identifier.</summary>
    public Guid WorldId { get; init; }

    /// <summary>Gets the ruleset identifier.</summary>
    public Guid RulesetId { get; init; }
}
