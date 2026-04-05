namespace DungeonMaster.Core.Entities;

/// <summary>Represents the lifecycle status of a campaign.</summary>
public enum CampaignStatus
{
    /// <summary>The campaign is being initialized.</summary>
    Initializing,

    /// <summary>The campaign is actively running.</summary>
    Active,

    /// <summary>The campaign is paused.</summary>
    Paused,

    /// <summary>The campaign has been completed.</summary>
    Completed,
}
