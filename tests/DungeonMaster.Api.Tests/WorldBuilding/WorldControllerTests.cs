using DungeonMaster.Api.Controllers;
using DungeonMaster.Core.WorldBuilding;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shouldly;

namespace DungeonMaster.Api.Tests.WorldBuilding;

public class WorldControllerTests
{
    private readonly Mock<IWorldService> _worldService;
    private readonly WorldController _controller;

    public WorldControllerTests()
    {
        _worldService = new Mock<IWorldService>();
        _controller = new WorldController(_worldService.Object);
    }

    [Fact]
    public async Task GetWorld_ExistingId_Returns200WithWorldDto()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var worldDto = new WorldDto
        {
            Id = worldId,
            Name = "Gallanthia",
            Description = "A world of magic and wonder",
        };

        _worldService.Setup(s => s.GetWorldAsync(worldId))
            .ReturnsAsync(worldDto);

        // Act
        var result = await _controller.GetWorld(worldId);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returnedDto = okResult.Value.ShouldBeOfType<WorldDto>();
        returnedDto.Id.ShouldBe(worldId);
    }

    [Fact]
    public async Task GetWorld_NonExistingId_Returns404()
    {
        // Arrange
        var worldId = Guid.NewGuid();

        _worldService.Setup(s => s.GetWorldAsync(worldId))
            .ReturnsAsync((WorldDto?)null);

        // Act
        var result = await _controller.GetWorld(worldId);

        // Assert
        result.ShouldBeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task CreateWorld_ValidCommand_Returns201WithLocation()
    {
        // Arrange
        var command = new CreateWorldCommand
        {
            Name = "Gallanthia",
            Description = "A world of magic and wonder",
        };

        var worldDto = new WorldDto
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Description = command.Description,
        };

        _worldService.Setup(s => s.CreateWorldAsync(command))
            .ReturnsAsync(worldDto);

        // Act
        var result = await _controller.CreateWorld(command);

        // Assert
        var createdResult = result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.StatusCode.ShouldBe(201);
        createdResult.ActionName.ShouldBe(nameof(WorldController.GetWorld));
        createdResult.RouteValues.ShouldNotBeNull();
        createdResult.RouteValues["id"].ShouldBe(worldDto.Id);
    }

    [Fact]
    public async Task CreateWorld_InvalidCommand_Returns400()
    {
        // Arrange
        var command = new CreateWorldCommand
        {
            Name = string.Empty,
            Description = "Invalid world",
        };

        _controller.ModelState.AddModelError("Name", "Name is required");

        // Act
        var result = await _controller.CreateWorld(command);

        // Assert
        result.ShouldBeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UpdateWorld_ExistingId_Returns204()
    {
        // Arrange
        var worldId = Guid.NewGuid();
        var command = new UpdateWorldCommand
        {
            Id = worldId,
            Description = "Updated description",
        };

        var worldDto = new WorldDto
        {
            Id = worldId,
            Name = "Gallanthia",
            Description = command.Description,
        };

        _worldService.Setup(s => s.UpdateWorldAsync(command))
            .ReturnsAsync(worldDto);

        // Act
        var result = await _controller.UpdateWorld(worldId, command);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteWorld_ExistingId_Returns204()
    {
        // Arrange
        var worldId = Guid.NewGuid();

        _worldService.Setup(s => s.DeleteWorldAsync(worldId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteWorld(worldId);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteWorld_NonExistingId_Returns404()
    {
        // Arrange
        var worldId = Guid.NewGuid();

        _worldService.Setup(s => s.DeleteWorldAsync(worldId))
            .ThrowsAsync(new KeyNotFoundException());

        // Act
        var result = await _controller.DeleteWorld(worldId);

        // Assert
        result.ShouldBeOfType<NotFoundResult>();
    }
}
