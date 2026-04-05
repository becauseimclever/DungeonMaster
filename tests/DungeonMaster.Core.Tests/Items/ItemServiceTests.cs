using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Items;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Core.Tests.Helpers;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.Items;

public class ItemServiceTests
{
    private readonly Mock<IRepository<Item>> _itemRepository;
    private readonly IItemService _itemService;

    public ItemServiceTests()
    {
        _itemRepository = new Mock<IRepository<Item>>();
        _itemService = new ItemService(_itemRepository.Object);
    }

    [Fact]
    public async Task CreateItemAsync_ValidCommand_ReturnsItemDto()
    {
        // Arrange
        var command = new CreateItemCommand
        {
            Name = "Flame Tongue Longsword",
            Description = "A magical sword wreathed in flames",
            Rarity = "Rare",
            ItemType = "Weapon",
            IsAvailable = true,
        };

        _itemRepository.Setup(r => r.GetByNameAsync(command.Name))
            .ReturnsAsync((Item?)null);

        _itemRepository.Setup(r => r.AddAsync(It.IsAny<Item>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Item i, CancellationToken ct) => i);

        // Act
        var result = await _itemService.CreateItemAsync(command);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe(command.Name);
        result.Description.ShouldBe(command.Description);
        result.Rarity.ShouldBe(command.Rarity);
    }

    [Fact]
    public async Task CreateItemAsync_DuplicateName_ThrowsDomainException()
    {
        // Arrange
        var existingItem = new Item
        {
            Id = Guid.NewGuid(),
            Name = "Flame Tongue Longsword",
        };

        var command = new CreateItemCommand
        {
            Name = "Flame Tongue Longsword",
            Description = "Duplicate item",
        };

        _itemRepository.Setup(r => r.GetByNameAsync(command.Name))
            .ReturnsAsync(existingItem);

        // Act & Assert
        await DomainExceptionAssertions.ShouldThrowDomainExceptionAsync(
            () => _itemService.CreateItemAsync(command),
            "already exists");
    }

    [Fact]
    public async Task GetItemAsync_ExistingId_ReturnsItemDto()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var item = new Item
        {
            Id = itemId,
            Name = "Flame Tongue Longsword",
            Description = "A magical sword",
            Rarity = "Rare",
        };

        _itemRepository.Setup(r => r.GetByIdAsync(itemId))
            .ReturnsAsync(item);

        // Act
        var result = await _itemService.GetItemAsync(itemId);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(itemId);
        result.Name.ShouldBe(item.Name);
    }

    [Fact]
    public async Task GetItemAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        var itemId = Guid.NewGuid();

        _itemRepository.Setup(r => r.GetByIdAsync(itemId))
            .ReturnsAsync((Item?)null);

        // Act
        var result = await _itemService.GetItemAsync(itemId);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task UpdateItemAsync_ValidChanges_PersistsChanges()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var item = new Item
        {
            Id = itemId,
            Name = "Flame Tongue Longsword",
            Description = "Old description",
        };

        var updateCommand = new UpdateItemCommand
        {
            Id = itemId,
            Description = "New description",
            Rarity = "Very Rare",
        };

        _itemRepository.Setup(r => r.GetByIdAsync(itemId))
            .ReturnsAsync(item);

        _itemRepository.Setup(r => r.UpdateAsync(It.IsAny<Item>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Item i, CancellationToken ct) => i);

        // Act
        var result = await _itemService.UpdateItemAsync(updateCommand);

        // Assert
        result.ShouldNotBeNull();
        result.Description.ShouldBe(updateCommand.Description);
        result.Rarity.ShouldBe(updateCommand.Rarity);
        _itemRepository.Verify(r => r.UpdateAsync(It.IsAny<Item>()), Times.Once);
    }

    [Fact]
    public async Task DeleteItemAsync_ExistingItem_RemovesItem()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var item = new Item
        {
            Id = itemId,
            Name = "Flame Tongue Longsword",
        };

        _itemRepository.Setup(r => r.GetByIdAsync(itemId))
            .ReturnsAsync(item);

        _itemRepository.Setup(r => r.DeleteAsync(itemId))
            .Returns(Task.CompletedTask);

        // Act
        await _itemService.DeleteItemAsync(itemId);

        // Assert
        _itemRepository.Verify(r => r.DeleteAsync(itemId), Times.Once);
    }

    [Fact]
    public async Task GetItemsByTypeAsync_Weapons_ReturnsOnlyWeapons()
    {
        // Arrange
        var weapons = new List<Item>
        {
            new Weapon { Id = Guid.NewGuid(), Name = "Longsword" },
            new Weapon { Id = Guid.NewGuid(), Name = "Dagger" },
        };

        _itemRepository.Setup(r => r.GetByTypeAsync("Weapon"))
            .ReturnsAsync(weapons);

        // Act
        var result = await _itemService.GetItemsByTypeAsync("Weapon");

        // Assert
        result.ShouldNotBeNull();
        result.Count().ShouldBe(2);
        result.All(i => i is Weapon).ShouldBeTrue();
    }

    [Fact]
    public async Task GetItemsByTypeAsync_Spells_ReturnsOnlySpells()
    {
        // Arrange
        var spells = new List<Item>
        {
            new Spell { Id = Guid.NewGuid(), Name = "Fireball" },
            new Spell { Id = Guid.NewGuid(), Name = "Lightning Bolt" },
        };

        _itemRepository.Setup(r => r.GetByTypeAsync("Spell"))
            .ReturnsAsync(spells);

        // Act
        var result = await _itemService.GetItemsByTypeAsync("Spell");

        // Assert
        result.ShouldNotBeNull();
        result.Count().ShouldBe(2);
        result.All(i => i is Spell).ShouldBeTrue();
    }

    [Fact]
    public async Task SetItemImageAsync_ValidImageId_UpdatesItem()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var imageId = Guid.NewGuid();
        var item = new Item
        {
            Id = itemId,
            Name = "Flame Tongue Longsword",
            ImageId = null,
        };

        _itemRepository.Setup(r => r.GetByIdAsync(itemId))
            .ReturnsAsync(item);

        _itemRepository.Setup(r => r.UpdateAsync(It.IsAny<Item>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Item i, CancellationToken ct) => i);

        // Act
        var result = await _itemService.SetItemImageAsync(itemId, imageId);

        // Assert
        result.ShouldNotBeNull();
        result.ImageId.ShouldBe(imageId);
        _itemRepository.Verify(r => r.UpdateAsync(It.IsAny<Item>()), Times.Once);
    }

    [Fact]
    public async Task SetItemImageAsync_NullImageId_ClearsItemImage()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var item = new Item
        {
            Id = itemId,
            Name = "Flame Tongue Longsword",
            ImageId = Guid.NewGuid(),
        };

        _itemRepository.Setup(r => r.GetByIdAsync(itemId))
            .ReturnsAsync(item);

        _itemRepository.Setup(r => r.UpdateAsync(It.IsAny<Item>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Item i, CancellationToken ct) => i);

        // Act
        var result = await _itemService.SetItemImageAsync(itemId, null);

        // Assert
        result.ShouldNotBeNull();
        result.ImageId.ShouldBeNull();
        _itemRepository.Verify(r => r.UpdateAsync(It.IsAny<Item>()), Times.Once);
    }
}
