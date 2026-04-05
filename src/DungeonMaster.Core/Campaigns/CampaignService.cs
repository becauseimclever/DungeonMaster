using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Core.Campaigns;

/// <summary>Campaign management service implementation.</summary>
public sealed class CampaignService : ICampaignService
{
    private readonly IRepository<Campaign> _campaignRepository;
    private readonly IRepository<World> _worldRepository;
    private readonly IRepository<Ruleset> _rulesetRepository;

    /// <summary>Initializes a new instance of the <see cref="CampaignService"/> class.</summary>
    /// <param name="campaignRepository">Campaign repository.</param>
    /// <param name="worldRepository">World repository.</param>
    /// <param name="rulesetRepository">Ruleset repository.</param>
    public CampaignService(
        IRepository<Campaign> campaignRepository,
        IRepository<World> worldRepository,
        IRepository<Ruleset> rulesetRepository)
    {
        _campaignRepository = campaignRepository;
        _worldRepository = worldRepository;
        _rulesetRepository = rulesetRepository;
    }

    /// <inheritdoc/>
    public async Task<CampaignDto> InitializeCampaignAsync(
        InitializeCampaignCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var existing = await _campaignRepository.GetByChannelAsync(
            command.GuildId,
            command.ChannelId,
            cancellationToken);
        if (existing is not null && existing.IsActive)
        {
            throw new DomainException("An active campaign already exists in this channel.");
        }

        var world = await _worldRepository.GetByIdAsync(command.WorldId, cancellationToken);
        if (world is null)
        {
            throw new DomainException("Invalid WorldId: world not found.");
        }

        var ruleset = await _rulesetRepository.GetByIdAsync(command.RulesetId, cancellationToken);
        if (ruleset is null)
        {
            throw new DomainException("Invalid RulesetId: ruleset not found.");
        }

        var campaign = new Campaign
        {
            Name = command.Name?.Trim() ?? string.Empty,
            ChannelId = command.ChannelId,
            GuildId = command.GuildId,
            WorldId = command.WorldId,
            RulesetId = command.RulesetId,
            IsActive = true,
            AutopilotEnabled = false,
            Status = CampaignStatus.Initializing,
        };

        var created = await _campaignRepository.AddAsync(campaign, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<CampaignDto?> GetCampaignAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var campaign = await _campaignRepository.GetByIdAsync(id, cancellationToken);
        return campaign is null ? null : MapToDto(campaign);
    }

    /// <inheritdoc/>
    public async Task<CampaignDto?> GetCampaignByChannelAsync(
        ulong guildId,
        ulong channelId,
        CancellationToken cancellationToken = default)
    {
        var campaign = await _campaignRepository.GetByChannelAsync(guildId, channelId, cancellationToken);
        return campaign is null ? null : MapToDto(campaign);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<CampaignDto>> GetActiveCampaignsAsync(CancellationToken cancellationToken = default)
    {
        var campaigns = await _campaignRepository.GetAllAsync(cancellationToken);
        return campaigns
            .Where(c => c.IsActive)
            .Select(MapToDto)
            .ToList();
    }

    /// <inheritdoc/>
    public async Task<CampaignDto> SetAutopilotAsync(
        Guid campaignId,
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        var campaign = await _campaignRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaign is null)
        {
            throw new DomainException("Campaign not found.");
        }

        campaign.AutopilotEnabled = enabled;
        var updated = await _campaignRepository.UpdateAsync(campaign, cancellationToken);
        return MapToDto(updated);
    }

    /// <inheritdoc/>
    public async Task<CampaignDto> PauseCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        var campaign = await _campaignRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaign is null)
        {
            throw new DomainException("Campaign not found.");
        }

        campaign.IsActive = false;
        campaign.Status = CampaignStatus.Paused;
        var updated = await _campaignRepository.UpdateAsync(campaign, cancellationToken);
        return MapToDto(updated);
    }

    /// <inheritdoc/>
    public async Task<CampaignDto> CompleteCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        var campaign = await _campaignRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaign is null)
        {
            throw new DomainException("Campaign not found.");
        }

        campaign.IsActive = false;
        campaign.Status = CampaignStatus.Completed;
        var updated = await _campaignRepository.UpdateAsync(campaign, cancellationToken);
        return MapToDto(updated);
    }

    private static CampaignDto MapToDto(Campaign campaign) =>
        new()
        {
            Id = campaign.Id,
            Name = campaign.Name,
            ChannelId = campaign.ChannelId,
            GuildId = campaign.GuildId,
            IsActive = campaign.IsActive,
            AutopilotEnabled = campaign.AutopilotEnabled,
            Status = campaign.Status,
            WorldId = campaign.WorldId,
            RulesetId = campaign.RulesetId,
            PlayerCount = campaign.Players?.Count ?? 0,
        };
}
