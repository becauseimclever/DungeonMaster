using DungeonMaster.Core.Dice;
using DungeonMaster.Core.Encounters;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Core.Tests.Helpers;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.Encounters;

public class EncounterServiceTests
{
    private readonly Mock<IRepository<Campaign>> _campaignRepository;
    private readonly Mock<IRepository<Enemy>> _enemyRepository;
    private readonly Mock<IRepository<Encounter>> _encounterRepository;
    private readonly Mock<IRepository<LootEntry>> _lootEntryRepository;
    private readonly Mock<IDiceService> _diceService;
    private readonly IEncounterService _encounterService;

    public EncounterServiceTests()
    {
        _campaignRepository = new Mock<IRepository<Campaign>>();
        _enemyRepository = new Mock<IRepository<Enemy>>();
        _encounterRepository = new Mock<IRepository<Encounter>>();
        _lootEntryRepository = new Mock<IRepository<LootEntry>>();
        _diceService = new Mock<IDiceService>();
        _encounterService = new EncounterService(
            _encounterRepository.Object,
            _enemyRepository.Object,
            _campaignRepository.Object,
            _lootEntryRepository.Object,
            _diceService.Object);
    }

    [Fact]
    public async Task StartEncounterAsync_ValidCampaignAndEnemies_CreatesEncounter()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var enemyIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var campaign = new Campaign { Id = campaignId, Name = "Gallanthia", IsActive = true };
        var enemies = enemyIds.Select(id => new Enemy { Id = id, Name = "Goblin", MaxHitPoints = 7 }).ToList();

        _campaignRepository.Setup(r => r.GetByIdAsync(campaignId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);

        foreach (var enemy in enemies)
        {
            _enemyRepository.Setup(r => r.GetByIdAsync(enemy.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(enemy);
        }

        _encounterRepository.Setup(r => r.AddAsync(It.IsAny<Encounter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Encounter encounter, CancellationToken ct) => encounter);

        // Act
        var result = await _encounterService.StartEncounterAsync(campaignId, enemyIds);

        // Assert
        result.ShouldNotBeNull();
        result.CampaignId.ShouldBe(campaignId);
        result.Status.ShouldBe(EncounterStatus.Active);
        result.Enemies.Count.ShouldBe(enemyIds.Count);
        result.Enemies.All(e => e.CurrentHitPoints > 0).ShouldBeTrue();
    }

    [Fact]
    public async Task StartEncounterAsync_NoCampaign_ThrowsDomainException()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var enemyIds = new List<Guid> { Guid.NewGuid() };

        _campaignRepository.Setup(r => r.GetByIdAsync(campaignId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign?)null);

        // Act & Assert
        await DomainExceptionAssertions.ShouldThrowDomainExceptionAsync(
            () => _encounterService.StartEncounterAsync(campaignId, enemyIds),
            "Campaign");
    }

    [Fact]
    public async Task GetActiveEncounterAsync_ActiveExists_ReturnsEncounter()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var encounter = new Encounter
        {
            Id = Guid.NewGuid(),
            CampaignId = campaignId,
            Status = EncounterStatus.Active,
        };

        _encounterRepository.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Encounter, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(encounter);

        // Act
        var result = await _encounterService.GetActiveEncounterAsync(campaignId);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(encounter.Id);
    }

    [Fact]
    public async Task GetActiveEncounterAsync_NoneActive_ReturnsNull()
    {
        // Arrange
        var campaignId = Guid.NewGuid();

        _encounterRepository.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Encounter, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Encounter?)null);

        // Act
        var result = await _encounterService.GetActiveEncounterAsync(campaignId);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task DefeatEnemyAsync_ValidEncounterEnemy_MarksDefeated()
    {
        // Arrange
        var encounterId = Guid.NewGuid();
        var enemyId = Guid.NewGuid();
        var encounterEnemy = new EncounterEnemy
        {
            EnemyId = enemyId,
            CurrentHitPoints = 0,
            IsDefeated = false,
        };

        var encounter = new Encounter
        {
            Id = encounterId,
            CampaignId = Guid.NewGuid(),
            Status = EncounterStatus.Active,
            Enemies = new List<EncounterEnemy> { encounterEnemy },
        };

        _encounterRepository.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Encounter, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(encounter);

        _encounterRepository.Setup(r => r.UpdateAsync(It.IsAny<Encounter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Encounter updated, CancellationToken ct) => updated);

        // Act
        await _encounterService.DefeatEnemyAsync(encounterId, enemyId);

        // Assert
        encounterEnemy.IsDefeated.ShouldBeTrue();
    }

    [Fact]
    public async Task EndEncounterAsync_ActiveEncounter_SetsCompleted()
    {
        // Arrange
        var encounterId = Guid.NewGuid();
        var encounter = new Encounter
        {
            Id = encounterId,
            CampaignId = Guid.NewGuid(),
            Status = EncounterStatus.Active,
            StartedAt = DateTime.UtcNow.AddMinutes(-10),
        };

        Encounter? updatedEncounter = null;

        _encounterRepository.Setup(r => r.GetByIdAsync(encounterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(encounter);

        _encounterRepository.Setup(r => r.UpdateAsync(It.IsAny<Encounter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Encounter updated, CancellationToken ct) =>
            {
                updatedEncounter = updated;
                return updated;
            });

        // Act
        await _encounterService.EndEncounterAsync(encounterId);

        // Assert
        updatedEncounter.ShouldNotBeNull();
        updatedEncounter.Status.ShouldBe(EncounterStatus.Completed);
        updatedEncounter.EndedAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task RollLootAsync_DefeatedEnemies_ReturnsLootResults()
    {
        // Arrange
        var encounterId = Guid.NewGuid();
        var campaignId = Guid.NewGuid();
        var enemyId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var encounter = new Encounter
        {
            Id = encounterId,
            CampaignId = campaignId,
            Status = EncounterStatus.Completed,
            Enemies = new List<EncounterEnemy>
            {
                new()
                {
                    EnemyId = enemyId,
                    CurrentHitPoints = 0,
                    IsDefeated = true,
                },
            },
        };

        var enemy = new Enemy
        {
            Id = enemyId,
            Name = "Goblin",
            LootTable = new LootTable
            {
                Entries = new List<LootEntry>
                {
                    new()
                    {
                        ItemId = itemId,
                        DropChance = 1.0m,
                        MinQuantity = 1,
                        MaxQuantity = 1,
                    },
                },
            },
        };

        var rollResult = new DiceRollResult(
            new DiceExpression(1, DieType.D6, 0),
            new List<int> { 1 },
            1,
            1,
            DateTime.UtcNow);

        _encounterRepository.Setup(r => r.GetByIdAsync(encounterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(encounter);

        _enemyRepository.Setup(r => r.GetByIdAsync(enemyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enemy);

        _diceService.Setup(s => s.ParseAndRollAsync(
                It.IsAny<string>(),
                It.IsAny<Guid>(),
                campaignId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rollResult);

        // Act
        var results = await _encounterService.RollLootAsync(encounterId);

        // Assert
        results.ShouldNotBeNull();
        results.Count.ShouldBe(1);
        results[0].ItemId.ShouldBe(itemId);
        results[0].Quantity.ShouldBe(1);
    }
}
