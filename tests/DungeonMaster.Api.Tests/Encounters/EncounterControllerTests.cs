using DungeonMaster.Api.Controllers;
using DungeonMaster.Core.Encounters;
using DungeonMaster.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shouldly;

namespace DungeonMaster.Api.Tests.Encounters;

public class EncounterControllerTests
{
    private readonly Mock<IEncounterService> _encounterService;
    private readonly EncounterController _controller;

    public EncounterControllerTests()
    {
        _encounterService = new Mock<IEncounterService>();
        _controller = new EncounterController(_encounterService.Object);
    }

    [Fact]
    public async Task StartEncounter_DungeonMasterRole_Returns201()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var enemyIds = new List<Guid> { Guid.NewGuid() };
        var command = new StartEncounterCommand
        {
            CampaignId = campaignId,
            EnemyIds = enemyIds,
        };

        var encounter = new Encounter
        {
            Id = Guid.NewGuid(),
            CampaignId = campaignId,
            Status = EncounterStatus.Active,
        };

        _encounterService.Setup(s => s.StartEncounterAsync(campaignId, enemyIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync(encounter);

        // Act
        var result = await _controller.StartEncounter(command);

        // Assert
        var createdResult = result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.StatusCode.ShouldBe(201);
        createdResult.ActionName.ShouldBe(nameof(EncounterController.GetActiveEncounter));
    }

    [Fact]
    public async Task GetActiveEncounter_PlayerRole_Returns200()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var encounter = new Encounter
        {
            Id = Guid.NewGuid(),
            CampaignId = campaignId,
            Status = EncounterStatus.Active,
        };

        _encounterService.Setup(s => s.GetActiveEncounterAsync(campaignId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(encounter);

        // Act
        var result = await _controller.GetActiveEncounter(campaignId);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returned = okResult.Value.ShouldBeOfType<Encounter>();
        returned.CampaignId.ShouldBe(campaignId);
    }

    [Fact]
    public async Task DefeatEnemy_DungeonMasterRole_Returns204()
    {
        // Arrange
        var encounterId = Guid.NewGuid();
        var enemyId = Guid.NewGuid();

        _encounterService.Setup(s => s.DefeatEnemyAsync(encounterId, enemyId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DefeatEnemy(encounterId, enemyId);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }

    [Fact]
    public async Task EndEncounter_DungeonMasterRole_Returns204()
    {
        // Arrange
        var encounterId = Guid.NewGuid();

        _encounterService.Setup(s => s.EndEncounterAsync(encounterId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.EndEncounter(encounterId);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }

    [Fact]
    public async Task RollLoot_DungeonMasterRole_Returns200WithLoot()
    {
        // Arrange
        var encounterId = Guid.NewGuid();
        var lootResults = new List<LootResult>
        {
            new(Guid.NewGuid(), "Goblin Ear", 1),
        };

        _encounterService.Setup(s => s.RollLootAsync(encounterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lootResults);

        // Act
        var result = await _controller.RollLoot(encounterId);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returned = okResult.Value.ShouldBeOfType<List<LootResult>>();
        returned.Count.ShouldBe(1);
    }
}
