using DungeonMaster.Core.Campaigns;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.Campaigns;

public class CampaignServiceTests
{
    private readonly Mock<IRepository<Campaign>> _campaignRepository;
    private readonly Mock<IRepository<World>> _worldRepository;
    private readonly Mock<IRepository<Ruleset>> _rulesetRepository;
    private readonly ICampaignService _campaignService;

    public CampaignServiceTests()
    {
        _campaignRepository = new Mock<IRepository<Campaign>>();
        _worldRepository = new Mock<IRepository<World>>();
        _rulesetRepository = new Mock<IRepository<Ruleset>>();
        _campaignService = new CampaignService(
            _campaignRepository.Object,
            _worldRepository.Object,
            _rulesetRepository.Object);
    }

    [Fact]
    public async Task InitializeCampaignAsync_ValidCommand_ReturnsNewCampaign()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var rulesetId = Guid.NewGuid();
        var command = new InitializeCampaignCommand
        {
            Name = "The Quest for the Lost Crown",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            WorldId = worldId,
            RulesetId = rulesetId,
        };

        var world = new World { Id = worldId, Name = "Gallanthia" };
        var ruleset = new Ruleset { Id = rulesetId, Name = "D&D 5e", IsDefault = true };

        _worldRepository.Setup(r => r.GetByIdAsync(worldId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(world);

        _rulesetRepository.Setup(r => r.GetByIdAsync(rulesetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ruleset);

        _campaignRepository.Setup(r => r.GetByChannelAsync(command.GuildId, command.ChannelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign?)null);

        _campaignRepository.Setup(r => r.AddAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign c, CancellationToken ct) => c);

        // Act
        var result = await _campaignService.InitializeCampaignAsync(command);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe(command.Name);
        result.ChannelId.ShouldBe(command.ChannelId);
        result.GuildId.ShouldBe(command.GuildId);
        result.WorldId.ShouldBe(worldId);
        result.RulesetId.ShouldBe(rulesetId);
        result.IsActive.ShouldBeTrue();
        result.AutopilotEnabled.ShouldBeFalse();
    }

    [Fact]
    public async Task InitializeCampaignAsync_DuplicateChannelId_ThrowsDomainException()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var rulesetId = Guid.NewGuid();
        var command = new InitializeCampaignCommand
        {
            Name = "New Campaign",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            WorldId = worldId,
            RulesetId = rulesetId,
        };

        var existingCampaign = new Campaign
        {
            Id = Guid.NewGuid(),
            Name = "Existing Campaign",
            ChannelId = command.ChannelId,
            GuildId = command.GuildId,
            IsActive = true,
        };

        _campaignRepository.Setup(r => r.GetByChannelAsync(command.GuildId, command.ChannelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingCampaign);

        // Act & Assert
        var exception = await Should.ThrowAsync<DomainException>(
            async () => await _campaignService.InitializeCampaignAsync(command));

        exception.Message.ShouldContain("active campaign already exists");
    }

    [Fact]
    public async Task InitializeCampaignAsync_InvalidWorldId_ThrowsDomainException()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var rulesetId = Guid.NewGuid();
        var command = new InitializeCampaignCommand
        {
            Name = "New Campaign",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            WorldId = worldId,
            RulesetId = rulesetId,
        };

        _worldRepository.Setup(r => r.GetByIdAsync(worldId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((World?)null);

        _campaignRepository.Setup(r => r.GetByChannelAsync(command.GuildId, command.ChannelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign?)null);

        // Act & Assert
        var exception = await Should.ThrowAsync<DomainException>(
            async () => await _campaignService.InitializeCampaignAsync(command));

        exception.Message.ShouldContain("Invalid WorldId");
    }

    [Fact]
    public async Task InitializeCampaignAsync_InvalidRulesetId_ThrowsDomainException()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var rulesetId = Guid.NewGuid();
        var command = new InitializeCampaignCommand
        {
            Name = "New Campaign",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            WorldId = worldId,
            RulesetId = rulesetId,
        };

        var world = new World { Id = worldId, Name = "Gallanthia" };

        _worldRepository.Setup(r => r.GetByIdAsync(worldId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(world);

        _rulesetRepository.Setup(r => r.GetByIdAsync(rulesetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ruleset?)null);

        _campaignRepository.Setup(r => r.GetByChannelAsync(command.GuildId, command.ChannelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign?)null);

        // Act & Assert
        var exception = await Should.ThrowAsync<DomainException>(
            async () => await _campaignService.InitializeCampaignAsync(command));

        exception.Message.ShouldContain("Invalid RulesetId");
    }

    [Fact]
    public async Task GetCampaignByChannelAsync_ExistingChannel_ReturnsCampaign()
    {
        // Arrange
        var guildId = 987654321UL;
        var channelId = 123456789UL;
        var campaign = new Campaign
        {
            Id = Guid.NewGuid(),
            Name = "The Quest for the Lost Crown",
            ChannelId = channelId,
            GuildId = guildId,
            IsActive = true,
        };

        _campaignRepository.Setup(r => r.GetByChannelAsync(guildId, channelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);

        // Act
        var result = await _campaignService.GetCampaignByChannelAsync(guildId, channelId);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(campaign.Id);
        result.ChannelId.ShouldBe(channelId);
        result.GuildId.ShouldBe(guildId);
    }

    [Fact]
    public async Task GetCampaignByChannelAsync_UnknownChannel_ReturnsNull()
    {
        // Arrange
        var guildId = 987654321UL;
        var channelId = 123456789UL;

        _campaignRepository.Setup(r => r.GetByChannelAsync(guildId, channelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign?)null);

        // Act
        var result = await _campaignService.GetCampaignByChannelAsync(guildId, channelId);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task SetAutopilotAsync_ValidCampaign_UpdatesFlag()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var campaign = new Campaign
        {
            Id = campaignId,
            Name = "Test Campaign",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            IsActive = true,
            AutopilotEnabled = false,
        };

        _campaignRepository.Setup(r => r.GetByIdAsync(campaignId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);

        _campaignRepository.Setup(r => r.UpdateAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign c, CancellationToken ct) => c);

        // Act
        var result = await _campaignService.SetAutopilotAsync(campaignId, true);

        // Assert
        result.ShouldNotBeNull();
        result.AutopilotEnabled.ShouldBeTrue();
    }

    [Fact]
    public async Task PauseCampaignAsync_ActiveCampaign_SetsIsActiveFalse()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var campaign = new Campaign
        {
            Id = campaignId,
            Name = "Test Campaign",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            IsActive = true,
        };

        _campaignRepository.Setup(r => r.GetByIdAsync(campaignId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);

        _campaignRepository.Setup(r => r.UpdateAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign c, CancellationToken ct) => c);

        // Act
        var result = await _campaignService.PauseCampaignAsync(campaignId);

        // Assert
        result.ShouldNotBeNull();
        result.IsActive.ShouldBeFalse();
    }
}
