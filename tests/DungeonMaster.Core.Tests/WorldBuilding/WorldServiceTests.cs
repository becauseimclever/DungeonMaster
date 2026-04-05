using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Core.Tests.Helpers;
using DungeonMaster.Core.WorldBuilding;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.WorldBuilding;

public class WorldServiceTests
{
    private readonly Mock<IRepository<World>> _worldRepository;
    private readonly IWorldService _worldService;

    public WorldServiceTests()
    {
        _worldRepository = new Mock<IRepository<World>>();
        _worldService = new WorldService(_worldRepository.Object);
    }

    [Fact]
    public async Task CreateWorldAsync_ValidCommand_ReturnsWorldDto()
    {
        // Arrange
        var command = new CreateWorldCommand
        {
            Name = "Gallanthia",
            Description = "A world of magic and wonder",
            ToneMood = "Epic, Mythic",
            CreationLore = "In the beginning...",
        };

        _worldRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync((World?)null);

        _worldRepository.Setup(r => r.AddAsync(It.IsAny<World>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((World w, CancellationToken ct) => w);

        // Act
        var result = await _worldService.CreateWorldAsync(command);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe(command.Name);
        result.Description.ShouldBe(command.Description);
        result.ToneMood.ShouldBe(command.ToneMood);
        result.CreationLore.ShouldBe(command.CreationLore);
    }

    [Fact]
    public async Task CreateWorldAsync_DuplicateName_ThrowsDomainException()
    {
        // Arrange
        var existingWorld = new World
        {
            Id = Guid.NewGuid(),
            Name = "Gallanthia",
        };

        var command = new CreateWorldCommand
        {
            Name = "Gallanthia",
            Description = "A duplicate world",
        };

        _worldRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingWorld);

        // Act & Assert
        await DomainExceptionAssertions.ShouldThrowDomainExceptionAsync(
            () => _worldService.CreateWorldAsync(command),
            "already exists");
    }

    [Fact]
    public async Task GetWorldAsync_ExistingId_ReturnsWorldDto()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var world = new World
        {
            Id = worldId,
            Name = "Gallanthia",
            Description = "A world of magic and wonder",
        };

        _worldRepository.Setup(r => r.GetByIdAsync(worldId))
            .ReturnsAsync(world);

        // Act
        var result = await _worldService.GetWorldAsync(worldId);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(worldId);
        result.Name.ShouldBe(world.Name);
    }

    [Fact]
    public async Task GetWorldAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        var worldId = Guid.NewGuid();

        _worldRepository.Setup(r => r.GetByIdAsync(worldId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((World?)null);

        // Act
        var result = await _worldService.GetWorldAsync(worldId);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task AddRegionAsync_ValidRegion_AddsToWorld()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var world = new World
        {
            Id = worldId,
            Name = "Gallanthia",
            Regions = new List<Region>(),
        };

        var regionCommand = new AddRegionCommand
        {
            WorldId = worldId,
            Name = "The Blighted Marshes",
            Description = "A dark and foreboding region",
            TerrainType = "Swamp",
        };

        _worldRepository.Setup(r => r.GetByIdAsync(worldId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(world);

        _worldRepository.Setup(r => r.UpdateAsync(It.IsAny<World>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((World w, CancellationToken ct) => w);

        // Act
        var result = await _worldService.AddRegionAsync(regionCommand);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe(regionCommand.Name);
        result.WorldId.ShouldBe(worldId);
        _worldRepository.Verify(r => r.UpdateAsync(It.IsAny<World>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateWorldAsync_ValidChanges_PersistsChanges()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var world = new World
        {
            Id = worldId,
            Name = "Gallanthia",
            Description = "Old description",
        };

        var updateCommand = new UpdateWorldCommand
        {
            Id = worldId,
            Description = "New description",
            ToneMood = "Dark, Grim",
        };

        _worldRepository.Setup(r => r.GetByIdAsync(worldId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(world);

        _worldRepository.Setup(r => r.UpdateAsync(It.IsAny<World>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((World w, CancellationToken ct) => w);

        // Act
        var result = await _worldService.UpdateWorldAsync(updateCommand);

        // Assert
        result.ShouldNotBeNull();
        result.Description.ShouldBe(updateCommand.Description);
        result.ToneMood.ShouldBe(updateCommand.ToneMood);
        _worldRepository.Verify(r => r.UpdateAsync(It.IsAny<World>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteWorldAsync_ExistingWorld_RemovesWorld()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var world = new World
        {
            Id = worldId,
            Name = "Gallanthia",
        };

        _worldRepository.Setup(r => r.GetByIdAsync(worldId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(world);

        _worldRepository.Setup(r => r.DeleteAsync(worldId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _worldService.DeleteWorldAsync(worldId);

        // Assert
        _worldRepository.Verify(r => r.DeleteAsync(worldId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllWorldsAsync_MultipleWorlds_ReturnsAll()
    {
        // Arrange
        var worlds = new List<World>
        {
            new World { Id = Guid.NewGuid(), Name = "Gallanthia" },
            new World { Id = Guid.NewGuid(), Name = "Shadowrealm" },
            new World { Id = Guid.NewGuid(), Name = "Brightlands" },
        };

        _worldRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(worlds);

        // Act
        var result = await _worldService.GetAllWorldsAsync();

        // Assert
        result.ShouldNotBeNull();
        result.Count().ShouldBe(3);
    }
}
