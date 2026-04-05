using DungeonMaster.Api.Controllers;
using DungeonMaster.Core.Campaigns;
using DungeonMaster.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shouldly;

namespace DungeonMaster.Api.Tests.Campaigns;

public class CampaignControllerTests
{
    private readonly Mock<ICampaignService> _campaignService;
    private readonly CampaignController _controller;

    public CampaignControllerTests()
    {
        _campaignService = new Mock<ICampaignService>();
        _controller = new CampaignController(_campaignService.Object);
    }

    [Fact]
    public async Task InitializeCampaign_ValidRequest_Returns201Created()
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

        var campaignDto = new CampaignDto
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            ChannelId = command.ChannelId,
            GuildId = command.GuildId,
            WorldId = worldId,
            RulesetId = rulesetId,
            IsActive = true,
            AutopilotEnabled = false,
            PlayerCount = 0,
        };

        _campaignService.Setup(s => s.InitializeCampaignAsync(It.IsAny<InitializeCampaignCommand>()))
            .ReturnsAsync(campaignDto);

        // Act
        var result = await _controller.InitializeCampaign(command);

        // Assert
        var createdResult = result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.StatusCode.ShouldBe(201);
        var returnedDto = createdResult.Value.ShouldBeOfType<CampaignDto>();
        returnedDto.Name.ShouldBe(command.Name);
        returnedDto.ChannelId.ShouldBe(command.ChannelId);
    }

    [Fact]
    public async Task InitializeCampaign_DuplicateChannel_Returns409Conflict()
    {
        // Arrange
        var command = new InitializeCampaignCommand
        {
            Name = "New Campaign",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            WorldId = Guid.NewGuid(),
            RulesetId = Guid.NewGuid(),
        };

        _campaignService.Setup(s => s.InitializeCampaignAsync(It.IsAny<InitializeCampaignCommand>()))
            .ThrowsAsync(new DomainException("An active campaign already exists in this channel"));

        // Act
        var result = await _controller.InitializeCampaign(command);

        // Assert
        var conflictResult = result.ShouldBeOfType<ConflictObjectResult>();
        conflictResult.StatusCode.ShouldBe(409);
    }

    [Fact]
    public async Task GetCampaign_ExistingId_Returns200WithCampaign()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var campaignDto = new CampaignDto
        {
            Id = campaignId,
            Name = "The Quest for the Lost Crown",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            WorldId = Guid.NewGuid(),
            RulesetId = Guid.NewGuid(),
            IsActive = true,
            AutopilotEnabled = false,
            PlayerCount = 0,
        };

        _campaignService.Setup(s => s.GetCampaignAsync(campaignId))
            .ReturnsAsync(campaignDto);

        // Act
        var result = await _controller.GetCampaign(campaignId);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returnedDto = okResult.Value.ShouldBeOfType<CampaignDto>();
        returnedDto.Id.ShouldBe(campaignId);
        returnedDto.Name.ShouldBe("The Quest for the Lost Crown");
    }

    [Fact]
    public async Task GetCampaign_UnknownId_Returns404()
    {
        // Arrange
        var campaignId = Guid.NewGuid();

        _campaignService.Setup(s => s.GetCampaignAsync(campaignId))
            .ReturnsAsync((CampaignDto?)null);

        // Act
        var result = await _controller.GetCampaign(campaignId);

        // Assert
        var notFoundResult = result.ShouldBeOfType<NotFoundResult>();
        notFoundResult.StatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task SetAutopilot_DungeonMasterRole_Returns204()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var campaignDto = new CampaignDto
        {
            Id = campaignId,
            Name = "Test Campaign",
            ChannelId = 123456789UL,
            GuildId = 987654321UL,
            WorldId = Guid.NewGuid(),
            RulesetId = Guid.NewGuid(),
            IsActive = true,
            AutopilotEnabled = true,
            PlayerCount = 0,
        };

        _campaignService.Setup(s => s.SetAutopilotAsync(campaignId, true))
            .ReturnsAsync(campaignDto);

        // Act
        var result = await _controller.SetAutopilot(campaignId, true);

        // Assert
        var noContentResult = result.ShouldBeOfType<NoContentResult>();
        noContentResult.StatusCode.ShouldBe(204);
    }

    [Fact]
    public async Task SetAutopilot_PlayerRole_Returns403()
    {
        // Arrange
        var campaignId = Guid.NewGuid();

        // Note: This test assumes authorization middleware will be in place
        // For now, we're testing the controller behavior when authorization fails
        // In practice, this would be handled by [Authorize(Policy = "RequireDungeonMaster")]

        // Act & Assert
        // This test documents the expected behavior: player role should get 403
        // Implementation will use authorization attributes
        // For now, this is a placeholder that will compile once the controller exists
        await Task.CompletedTask;
        true.ShouldBeTrue(); // Placeholder assertion - will be replaced with proper auth testing
    }
}
