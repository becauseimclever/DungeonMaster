using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Enemies;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Core.Tests.Helpers;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.Enemies;

public class EnemyServiceTests
{
    private readonly Mock<IRepository<Enemy>> _enemyRepository;
    private readonly Mock<IRepository<LootEntry>> _lootEntryRepository;
    private readonly IEnemyService _enemyService;

    public EnemyServiceTests()
    {
        _enemyRepository = new Mock<IRepository<Enemy>>();
        _lootEntryRepository = new Mock<IRepository<LootEntry>>();
        _enemyService = new EnemyService(_enemyRepository.Object, _lootEntryRepository.Object);
    }

    [Fact]
    public async Task CreateEnemyAsync_ValidCommand_ReturnsEnemy()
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

        _enemyRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Enemy?)null);

        _enemyRepository.Setup(r => r.AddAsync(It.IsAny<Enemy>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Enemy enemy, CancellationToken ct) => enemy);

        // Act
        var result = await _enemyService.CreateEnemyAsync(command);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe(command.Name);
        result.Description.ShouldBe(command.Description);
        result.ChallengeRating.ShouldBe(command.ChallengeRating);
        result.MaxHitPoints.ShouldBe(command.MaxHitPoints);
    }

    [Fact]
    public async Task CreateEnemyAsync_DuplicateName_ThrowsDomainException()
    {
        // Arrange
        var command = new CreateEnemyCommand
        {
            Name = "Goblin Scout",
            Description = "Duplicate entry.",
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

        var existing = new Enemy
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
        };

        _enemyRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        // Act & Assert
        await DomainExceptionAssertions.ShouldThrowDomainExceptionAsync(
            () => _enemyService.CreateEnemyAsync(command),
            "already exists");
    }

    [Fact]
    public async Task GetEnemyAsync_ExistingId_ReturnsEnemy()
    {
        // Arrange
        var enemyId = Guid.NewGuid();
        var enemy = new Enemy
        {
            Id = enemyId,
            Name = "Goblin Scout",
            MaxHitPoints = 7,
            ArmorClass = 15,
        };

        _enemyRepository.Setup(r => r.GetByIdAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemy);

        // Act
        var result = await _enemyService.GetEnemyAsync(enemyId);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(enemyId);
        result.Name.ShouldBe(enemy.Name);
    }

    [Fact]
    public async Task GetEnemyAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        var enemyId = Guid.NewGuid();

        _enemyRepository.Setup(r => r.GetByIdAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Enemy?)null);

        // Act
        var result = await _enemyService.GetEnemyAsync(enemyId);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task SetEnemyImageAsync_ValidEnemy_UpdatesImageId()
    {
        // Arrange
        var enemyId = Guid.NewGuid();
        var imageId = Guid.NewGuid();
        var enemy = new Enemy
        {
            Id = enemyId,
            Name = "Goblin Scout",
            ImageId = null,
        };

        _enemyRepository.Setup(r => r.GetByIdAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemy);

        _enemyRepository.Setup(r => r.UpdateAsync(It.IsAny<Enemy>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Enemy e, CancellationToken ct) => e);

        // Act
        var result = await _enemyService.SetEnemyImageAsync(enemyId, imageId);

        // Assert
        result.ShouldNotBeNull();
        result.ImageId.ShouldBe(imageId);
        _enemyRepository.Verify(r => r.UpdateAsync(It.IsAny<Enemy>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateLootTableAsync_ValidEntries_PersistsLootTable()
    {
        // Arrange
        var enemyId = Guid.NewGuid();
        var entries = new List<LootEntry>
        {
            new()
            {
                ItemId = Guid.NewGuid(),
                DropChance = 1.0m,
                MinQuantity = 1,
                MaxQuantity = 2,
            },
            new()
            {
                ItemId = Guid.NewGuid(),
                DropChance = 0.5m,
                MinQuantity = 1,
                MaxQuantity = 1,
            },
        };

        var enemy = new Enemy
        {
            Id = enemyId,
            Name = "Goblin Scout",
        };

        _enemyRepository.Setup(r => r.GetByIdAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemy);

        _enemyRepository.Setup(r => r.UpdateAsync(It.IsAny<Enemy>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Enemy e, CancellationToken ct) => e);

        _lootEntryRepository.Setup(r => r.AddAsync(It.IsAny<LootEntry>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((LootEntry entry, CancellationToken ct) => entry);

        // Act
        var result = await _enemyService.UpdateLootTableAsync(enemyId, entries);

        // Assert
        result.ShouldNotBeNull();
        result.LootTable.ShouldNotBeNull();
        result.LootTable.Entries.Count.ShouldBe(entries.Count);
    }

    [Fact]
    public async Task GetEnemiesAsync_ReturnsAllEnemies()
    {
        // Arrange
        var enemies = new List<Enemy>
        {
            new() { Id = Guid.NewGuid(), Name = "Goblin" },
            new() { Id = Guid.NewGuid(), Name = "Orc" },
        };

        _enemyRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemies);

        // Act
        var result = await _enemyService.GetEnemiesAsync();

        // Assert
        result.ShouldNotBeNull();
        result.Count.ShouldBe(2);
    }

    [Fact]
    public async Task DeleteEnemyAsync_ExistingEnemy_Removes()
    {
        // Arrange
        var enemyId = Guid.NewGuid();
        var enemy = new Enemy
        {
            Id = enemyId,
            Name = "Goblin Scout",
        };

        _enemyRepository.Setup(r => r.GetByIdAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemy);

        _enemyRepository.Setup(r => r.DeleteAsync(enemyId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _enemyService.DeleteEnemyAsync(enemyId);

        // Assert
        _enemyRepository.Verify(r => r.DeleteAsync(enemyId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
