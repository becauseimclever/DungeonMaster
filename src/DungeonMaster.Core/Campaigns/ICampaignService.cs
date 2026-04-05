namespace DungeonMaster.Core.Campaigns;

/// <summary>Service contract for campaign operations.</summary>
public interface ICampaignService
{
    /// <summary>Initializes a new campaign.</summary>
    /// <param name="command">Initialization command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created campaign.</returns>
    Task<CampaignDto> InitializeCampaignAsync(
        InitializeCampaignCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>Gets a campaign by identifier.</summary>
    /// <param name="id">Campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The campaign if found.</returns>
    Task<CampaignDto?> GetCampaignAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Gets a campaign by Discord channel.</summary>
    /// <param name="guildId">Discord guild identifier.</param>
    /// <param name="channelId">Discord channel identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The campaign if found.</returns>
    Task<CampaignDto?> GetCampaignByChannelAsync(
        ulong guildId,
        ulong channelId,
        CancellationToken cancellationToken = default);

    /// <summary>Gets active campaigns.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Active campaigns.</returns>
    Task<IReadOnlyList<CampaignDto>> GetActiveCampaignsAsync(CancellationToken cancellationToken = default);

    /// <summary>Sets the autopilot flag on a campaign.</summary>
    /// <param name="campaignId">Campaign identifier.</param>
    /// <param name="enabled">Whether autopilot should be enabled.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated campaign.</returns>
    Task<CampaignDto> SetAutopilotAsync(
        Guid campaignId,
        bool enabled,
        CancellationToken cancellationToken = default);

    /// <summary>Pauses an active campaign.</summary>
    /// <param name="campaignId">Campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated campaign.</returns>
    Task<CampaignDto> PauseCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default);

    /// <summary>Completes a campaign.</summary>
    /// <param name="campaignId">Campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated campaign.</returns>
    Task<CampaignDto> CompleteCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default);
}
