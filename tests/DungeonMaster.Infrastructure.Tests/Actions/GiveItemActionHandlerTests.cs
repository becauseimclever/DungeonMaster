using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Actions;
using Moq;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Actions;

/// <summary>
/// Unit tests for GiveItemActionHandler — verifies inventory item creation, source tagging,
/// and failure paths when referenced entities cannot be found.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class GiveItemActionHandlerTests
{
    private static readonly Guid SamplePlayerId    = new("c1000000-0000-0000-0000-000000000001");
    private static readonly Guid SampleItemId      = new("c1000000-0000-0000-0000-000000000002");
    private static readonly Guid SampleCharacterId = new("c1000000-0000-0000-0000-000000000003");
    private const int DefaultQuantity = 1;

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static CharacterSheet BuildCharacterSheet() =>
        new() { Id = SampleCharacterId, PlayerId = SamplePlayerId };

    private static Item BuildItem() =>
        new() { Id = SampleItemId, Name = "Sword of Flames", IsAvailable = true };

    // ── HandleAsync_ValidAction_AddsPlayerInventoryItem ───────────────────────

    [Fact]
    public async Task HandleAsync_ValidAction_AddsPlayerInventoryItem()
    {
        // Arrange
        var inventoryRepo  = new Mock<IRepository<PlayerInventoryItem>>();
        var characterRepo  = new Mock<IRepository<CharacterSheet>>();
        var itemRepo       = new Mock<IRepository<Item>>();

        characterRepo.Setup(r => r.GetByIdAsync(SamplePlayerId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(BuildCharacterSheet());
        itemRepo.Setup(r => r.GetByIdAsync(SampleItemId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(BuildItem());
        inventoryRepo.Setup(r => r.AddAsync(It.IsAny<PlayerInventoryItem>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync((PlayerInventoryItem item, CancellationToken _) => item);

        var handler = new GiveItemActionHandler(inventoryRepo.Object, characterRepo.Object, itemRepo.Object);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeTrue();
        inventoryRepo.Verify(r => r.AddAsync(It.IsAny<PlayerInventoryItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── HandleAsync_ValidAction_SetsSourceToAiDrop ────────────────────────────

    [Fact]
    public async Task HandleAsync_ValidAction_SetsSourceToAiDrop()
    {
        // Arrange
        PlayerInventoryItem? capturedItem = null;

        var inventoryRepo = new Mock<IRepository<PlayerInventoryItem>>();
        var characterRepo = new Mock<IRepository<CharacterSheet>>();
        var itemRepo      = new Mock<IRepository<Item>>();

        characterRepo.Setup(r => r.GetByIdAsync(SamplePlayerId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(BuildCharacterSheet());
        itemRepo.Setup(r => r.GetByIdAsync(SampleItemId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(BuildItem());
        inventoryRepo.Setup(r => r.AddAsync(It.IsAny<PlayerInventoryItem>(), It.IsAny<CancellationToken>()))
                     .Callback<PlayerInventoryItem, CancellationToken>((item, _) => capturedItem = item)
                     .ReturnsAsync((PlayerInventoryItem item, CancellationToken _) => item);

        var handler = new GiveItemActionHandler(inventoryRepo.Object, characterRepo.Object, itemRepo.Object);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        await handler.HandleAsync(action);

        // Assert
        capturedItem.ShouldNotBeNull();
        capturedItem!.Source.ShouldBe(PlayerInventoryItemSource.AiDrop);
    }

    // ── HandleAsync_CharacterNotFound_ReturnsFailure ───────────────────────────

    [Fact]
    public async Task HandleAsync_CharacterNotFound_ReturnsFailure()
    {
        // Arrange
        var inventoryRepo = new Mock<IRepository<PlayerInventoryItem>>();
        var characterRepo = new Mock<IRepository<CharacterSheet>>();
        var itemRepo      = new Mock<IRepository<Item>>();

        characterRepo.Setup(r => r.GetByIdAsync(SamplePlayerId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync((CharacterSheet?)null);

        var handler = new GiveItemActionHandler(inventoryRepo.Object, characterRepo.Object, itemRepo.Object);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeFalse();
        result.ErrorMessage.ShouldNotBeNullOrWhiteSpace();
        inventoryRepo.Verify(r => r.AddAsync(It.IsAny<PlayerInventoryItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ── HandleAsync_ItemNotFound_ReturnsFailure ───────────────────────────────

    [Fact]
    public async Task HandleAsync_ItemNotFound_ReturnsFailure()
    {
        // Arrange
        var inventoryRepo = new Mock<IRepository<PlayerInventoryItem>>();
        var characterRepo = new Mock<IRepository<CharacterSheet>>();
        var itemRepo      = new Mock<IRepository<Item>>();

        characterRepo.Setup(r => r.GetByIdAsync(SamplePlayerId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(BuildCharacterSheet());
        itemRepo.Setup(r => r.GetByIdAsync(SampleItemId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Item?)null);

        var handler = new GiveItemActionHandler(inventoryRepo.Object, characterRepo.Object, itemRepo.Object);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeFalse();
        result.ErrorMessage.ShouldNotBeNullOrWhiteSpace();
        inventoryRepo.Verify(r => r.AddAsync(It.IsAny<PlayerInventoryItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
