using DungeonMaster.Api.Controllers;
using DungeonMaster.Core.Rulesets;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shouldly;

namespace DungeonMaster.Api.Tests.Rulesets;

public class RulesetControllerTests
{
    private readonly Mock<IRulesetService> _rulesetService;
    private readonly RulesetController _controller;

    public RulesetControllerTests()
    {
        _rulesetService = new Mock<IRulesetService>();
        _controller = new RulesetController(_rulesetService.Object);
    }

    [Fact]
    public async Task GetRuleset_ExistingId_Returns200()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();
        var rulesetDto = new RulesetDto
        {
            Id = rulesetId,
            Name = "Hardcore Campaign",
            Description = "Difficult ruleset",
        };

        _rulesetService.Setup(s => s.GetRulesetAsync(rulesetId))
            .ReturnsAsync(rulesetDto);

        // Act
        var result = await _controller.GetRuleset(rulesetId);

        // Assert
        var okResult = result.ShouldBeOfType<OkObjectResult>();
        okResult.StatusCode.ShouldBe(200);
        var returnedDto = okResult.Value.ShouldBeOfType<RulesetDto>();
        returnedDto.Id.ShouldBe(rulesetId);
    }

    [Fact]
    public async Task GetRuleset_NonExistingId_Returns404()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();

        _rulesetService.Setup(s => s.GetRulesetAsync(rulesetId))
            .ReturnsAsync((RulesetDto?)null);

        // Act
        var result = await _controller.GetRuleset(rulesetId);

        // Assert
        result.ShouldBeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task CreateRuleset_ValidCommand_Returns201()
    {
        // Arrange
        var command = new CreateRulesetCommand
        {
            Name = "Hardcore Campaign",
            Description = "Difficult ruleset",
        };

        var rulesetDto = new RulesetDto
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Description = command.Description,
        };

        _rulesetService.Setup(s => s.CreateRulesetAsync(command))
            .ReturnsAsync(rulesetDto);

        // Act
        var result = await _controller.CreateRuleset(command);

        // Assert
        var createdResult = result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.StatusCode.ShouldBe(201);
        createdResult.ActionName.ShouldBe(nameof(RulesetController.GetRuleset));
        createdResult.RouteValues.ShouldNotBeNull();
        createdResult.RouteValues["id"].ShouldBe(rulesetDto.Id);
    }

    [Fact]
    public async Task CreateRuleset_InvalidCommand_Returns400()
    {
        // Arrange
        var command = new CreateRulesetCommand
        {
            Name = string.Empty,
            Description = "Invalid ruleset",
        };

        _controller.ModelState.AddModelError("Name", "Name is required");

        // Act
        var result = await _controller.CreateRuleset(command);

        // Assert
        result.ShouldBeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task AddCustomRule_ValidRule_Returns201()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();
        var command = new AddCustomRuleCommand
        {
            RulesetId = rulesetId,
            Name = "Critical Fumbles",
            Description = "Rolling a 1 causes weapon damage to self",
        };

        var ruleDto = new CustomRuleDto
        {
            Id = Guid.NewGuid(),
            RulesetId = rulesetId,
            Name = command.Name,
            Description = command.Description,
        };

        _rulesetService.Setup(s => s.AddCustomRuleAsync(command))
            .ReturnsAsync(ruleDto);

        // Act
        var result = await _controller.AddCustomRule(rulesetId, command);

        // Assert
        var createdResult = result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.StatusCode.ShouldBe(201);
    }

    [Fact]
    public async Task DeleteCustomRule_ExistingId_Returns204()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();
        var ruleId = Guid.NewGuid();

        _rulesetService.Setup(s => s.DeleteCustomRuleAsync(rulesetId, ruleId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteCustomRule(rulesetId, ruleId);

        // Assert
        result.ShouldBeOfType<NoContentResult>();
    }
}
