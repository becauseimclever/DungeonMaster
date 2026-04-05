using DungeonMaster.Core.Entities;

namespace DungeonMaster.Core.Locations;

/// <summary>Tracks a campaign's current location.</summary>
public class CampaignLocation : BaseEntity
{
    /// <summary>Gets or sets the campaign ID (serves as both PK and FK).</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the current location node ID.</summary>
    public Guid? CurrentLocationNodeId { get; set; }

    /// <summary>Gets or sets the current location node.</summary>
    public LocationNode? CurrentLocationNode { get; set; }

    /// <summary>Gets or sets the current settlement ID.</summary>
    public Guid? CurrentSettlementId { get; set; }

    /// <summary>Gets or sets the current region ID.</summary>
    public Guid? CurrentRegionId { get; set; }

    /// <summary>Gets or sets when the campaign last moved.</summary>
    public DateTimeOffset LastMovedAt { get; set; }
}
