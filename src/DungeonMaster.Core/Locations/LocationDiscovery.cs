using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Locations;

/// <summary>Tracks which locations a campaign has discovered.</summary>
public class LocationDiscovery : BaseEntity
{
    /// <summary>Gets or sets the campaign ID.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the location node ID.</summary>
    public Guid LocationNodeId { get; set; }

    /// <summary>Gets or sets the location node.</summary>
    public LocationNode LocationNode { get; set; } = default!;

    /// <summary>Gets or sets when the location was discovered.</summary>
    public DateTimeOffset DiscoveredAt { get; set; }
}
