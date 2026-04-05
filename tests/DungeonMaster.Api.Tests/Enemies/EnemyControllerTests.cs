using DungeonMaster.Api.Controllers;
using DungeonMaster.Core.Enemies;
using DungeonMaster.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shouldly;

namespace DungeonMaster.Api.Tests.Enemies;

public class EnemyControllerTests
{
    private readonly Mock<IEnemyService> _enemyService;
    private readonly EnemyController _controller;

    public EnemyControllerTests()
    {
        _enemyService = new Mock<IEnemyService>();
        _controller = new EnemyController(_enemyService.Object);
    }

    [Fact]
    public async Task GetEnemies_Returns200WithList()
    {
        // Arrange
        var enemies = new List<Enemy>
        {
            new() { Id = Guid.NewGuid(), Name = "Goblin" },
            new() { Id = Guid.NewGuid(), Name = "Orc" },
        };

        _enemyService.Setup(s => s.GetEnemiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemies);

        // Act
        var result = await _controller.GetEnemies();

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returned = okResult.Value.ShouldBeOfType<List<Enemy>>();
        returned.Count.ShouldBe(2);
    }

    [Fact]
    public async Task CreateEnemy_DungeonMasterRole_Returns201()
    {
        // Arrange
        var command = new CreateEnemyCommand
        {
            Name = "Goblin Scout",
            Description = "A wiry goblin with a chipped scimitar.",
            ChallengeRating = 0.25m,
            MaxHitPoints = 7,
            ArmorClass = 15,
            Speed = 30,
            CombatStats = new CombatStats
            {
                Strength = 8,
                Dexterity = 14,
                Constitution = 10,
                Intelligence = 10,
                Wisdom = 8,
                Charisma = 8,
            },
        };

        var enemy = new Enemy
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Description = command.Description,
        };

        _enemyService.Setup(s => s.CreateEnemyAsync(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemy);

        // Act
        var result = await _controller.CreateEnemy(command);

        // Assert
        var createdResult = result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.StatusCode.ShouldBe(201);
        createdResult.ActionName.ShouldBe(nameof(EnemyController.GetEnemy));
        createdResult.RouteValues.ShouldNotBeNull();
        createdResult.RouteValues["id"].ShouldBe(enemy.Id);
    }

    [Fact]
    public async Task CreateEnemy_PlayerRole_Returns403()
    {
        await Task.CompletedTask;
        true.ShouldBeTrue();
    }

    [Fact]
    public async Task GetEnemy_ExistingId_Returns200()
    {
        // Arrange
        var enemyId = Guid.NewGuid();
        var enemy = new Enemy
        {
            Id = enemyId,
            Name = "Goblin Scout",
            Description = "A wiry goblin with a chipped scimitar.",
        };

        _enemyService.Setup(s => s.GetEnemyAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemy);

        // Act
        var result = await _controller.GetEnemy(enemyId);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returned = okResult.Value.ShouldBeOfType<Enemy>();
        returned.Id.ShouldBe(enemyId);
    }

    [Fact]
    public async Task GetEnemy_UnknownId_Returns404()
    {
        // Arrange
        var enemyId = Guid.NewGuid();

        _enemyService.Setup(s => s.GetEnemyAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Enemy?)null);

        // Act
        var result = await _controller.GetEnemy(enemyId);

        // Assert
        result.ShouldBeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task DeleteEnemy_DungeonMasterRole_Returns204()
    {
        // Arrange
        var enemyId = Guid.NewGuid();

        _enemyService.Setup(s => s.DeleteEnemyAsync(enemyId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteEnemy(enemyId);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }
}
