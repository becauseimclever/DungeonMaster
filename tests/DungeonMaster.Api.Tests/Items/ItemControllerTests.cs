using DungeonMaster.Api.Controllers;
using DungeonMaster.Core.Items;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shouldly;

namespace DungeonMaster.Api.Tests.Items;

public class ItemControllerTests
{
    private readonly Mock<IItemService> _itemService;
    private readonly ItemController _controller;

    public ItemControllerTests()
    {
        _itemService = new Mock<IItemService>();
        _controller = new ItemController(_itemService.Object);
    }

    [Fact]
    public async Task GetItem_ExistingId_Returns200WithItemDto()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var itemDto = new ItemDto
        {
            Id = itemId,
            Name = "Flame Tongue Longsword",
            Description = "A magical sword",
        };

        _itemService.Setup(s => s.GetItemAsync(itemId))
            .ReturnsAsync(itemDto);

        // Act
        var result = await _controller.GetItem(itemId);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returnedDto = okResult.Value.ShouldBeOfType<ItemDto>();
        returnedDto.Id.ShouldBe(itemId);
    }

    [Fact]
    public async Task GetItem_NonExistingId_Returns404()
    {
        // Arrange
        var itemId = Guid.NewGuid();

        _itemService.Setup(s => s.GetItemAsync(itemId))
            .ReturnsAsync((ItemDto?)null);

        // Act
        var result = await _controller.GetItem(itemId);

        // Assert
        result.ShouldBeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task GetItems_ByType_Returns200WithFilteredList()
    {
        // Arrange
        var itemType = "Weapon";
        var items = new List<ItemDto>
        {
            new ItemDto { Id = Guid.NewGuid(), Name = "Longsword", ItemType = itemType },
            new ItemDto { Id = Guid.NewGuid(), Name = "Dagger", ItemType = itemType },
        };

        _itemService.Setup(s => s.GetItemsByTypeAsync(itemType))
            .ReturnsAsync(items);

        // Act
        var result = await _controller.GetItems(itemType);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returnedItems = okResult.Value.ShouldBeOfType<List<ItemDto>>();
        returnedItems.Count.ShouldBe(2);
    }

    [Fact]
    public async Task CreateItem_ValidCommand_Returns201()
    {
        // Arrange
        var command = new CreateItemCommand
        {
            Name = "Flame Tongue Longsword",
            Description = "A magical sword",
        };

        var itemDto = new ItemDto
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Description = command.Description,
        };

        _itemService.Setup(s => s.CreateItemAsync(command))
            .ReturnsAsync(itemDto);

        // Act
        var result = await _controller.CreateItem(command);

        // Assert
        var createdResult = result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.StatusCode.ShouldBe(201);
        createdResult.ActionName.ShouldBe(nameof(ItemController.GetItem));
        createdResult.RouteValues.ShouldNotBeNull();
        createdResult.RouteValues["id"].ShouldBe(itemDto.Id);
    }

    [Fact]
    public async Task CreateItem_InvalidCommand_Returns400()
    {
        // Arrange
        var command = new CreateItemCommand
        {
            Name = string.Empty,
            Description = "Invalid item",
        };

        _controller.ModelState.AddModelError("Name", "Name is required");

        // Act
        var result = await _controller.CreateItem(command);

        // Assert
        result.ShouldBeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UpdateItem_ValidChanges_Returns204()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var command = new UpdateItemCommand
        {
            Id = itemId,
            Description = "Updated description",
        };

        var itemDto = new ItemDto
        {
            Id = itemId,
            Name = "Flame Tongue Longsword",
            Description = command.Description,
        };

        _itemService.Setup(s => s.UpdateItemAsync(command))
            .ReturnsAsync(itemDto);

        // Act
        var result = await _controller.UpdateItem(itemId, command);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteItem_ExistingId_Returns204()
    {
        // Arrange
        var itemId = Guid.NewGuid();

        _itemService.Setup(s => s.DeleteItemAsync(itemId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteItem(itemId);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }
}
