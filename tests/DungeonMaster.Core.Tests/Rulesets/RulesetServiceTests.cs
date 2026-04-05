using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Core.Rulesets;
using DungeonMaster.Core.Tests.Helpers;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.Rulesets;

public class RulesetServiceTests
{
    private readonly Mock<IRepository<Ruleset>> _rulesetRepository;
    private readonly IRulesetService _rulesetService;

    public RulesetServiceTests()
    {
        _rulesetRepository = new Mock<IRepository<Ruleset>>();
        _rulesetService = new RulesetService(_rulesetRepository.Object);
    }

    [Fact]
    public async Task CreateRulesetAsync_ValidCommand_ReturnsRulesetDto()
    {
        // Arrange
        var command = new CreateRulesetCommand
        {
            Name = "Hardcore Campaign",
            Description = "Difficult ruleset for experienced players",
            BaseRulesetId = Guid.NewGuid(),
        };

        _rulesetRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ruleset?)null);

        _rulesetRepository.Setup(r => r.AddAsync(It.IsAny<Ruleset>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ruleset rs, CancellationToken ct) => rs);

        // Act
        var result = await _rulesetService.CreateRulesetAsync(command);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe(command.Name);
        result.Description.ShouldBe(command.Description);
    }

    [Fact]
    public async Task CreateRulesetAsync_DuplicateName_ThrowsDomainException()
    {
        // Arrange
        var existingRuleset = new Ruleset
        {
            Id = Guid.NewGuid(),
            Name = "Hardcore Campaign",
        };

        var command = new CreateRulesetCommand
        {
            Name = "Hardcore Campaign",
            Description = "Duplicate ruleset",
        };

        _rulesetRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingRuleset);

        // Act & Assert
        await DomainExceptionAssertions.ShouldThrowDomainExceptionAsync(
            () => _rulesetService.CreateRulesetAsync(command),
            "already exists");
    }

    [Fact]
    public async Task GetRulesetAsync_ExistingId_ReturnsRulesetDto()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();
        var ruleset = new Ruleset
        {
            Id = rulesetId,
            Name = "Hardcore Campaign",
            Description = "Difficult ruleset",
        };

        _rulesetRepository.Setup(r => r.GetByIdAsync(rulesetId))
            .ReturnsAsync(ruleset);

        // Act
        var result = await _rulesetService.GetRulesetAsync(rulesetId);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(rulesetId);
        result.Name.ShouldBe(ruleset.Name);
    }

    [Fact]
    public async Task AddCustomRuleAsync_ValidRule_AddsToRuleset()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();
        var ruleset = new Ruleset
        {
            Id = rulesetId,
            Name = "Hardcore Campaign",
            CustomRules = new List<CustomRule>(),
        };

        var ruleCommand = new AddCustomRuleCommand
        {
            RulesetId = rulesetId,
            Name = "Critical Fumbles",
            Description = "Rolling a 1 causes weapon damage to self",
            RuleText = "On a natural 1 attack roll, the attacker takes weapon damage.",
        };

        _rulesetRepository.Setup(r => r.GetByIdAsync(rulesetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ruleset);

        _rulesetRepository.Setup(r => r.UpdateAsync(It.IsAny<Ruleset>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ruleset rs, CancellationToken ct) => rs);

        // Act
        var result = await _rulesetService.AddCustomRuleAsync(ruleCommand);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe(ruleCommand.Name);
        result.RulesetId.ShouldBe(rulesetId);
        _rulesetRepository.Verify(r => r.UpdateAsync(It.IsAny<Ruleset>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateCustomRuleAsync_ValidChanges_PersistsChanges()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();
        var ruleId = Guid.NewGuid();
        var rule = new CustomRule
        {
            Id = ruleId,
            RulesetId = rulesetId,
            Name = "Critical Fumbles",
            Description = "Old description",
        };

        var ruleset = new Ruleset
        {
            Id = rulesetId,
            Name = "Hardcore Campaign",
            CustomRules = new List<CustomRule> { rule },
        };

        var updateCommand = new UpdateCustomRuleCommand
        {
            Id = ruleId,
            RulesetId = rulesetId,
            Description = "New description",
            RuleText = "Updated rule text",
        };

        _rulesetRepository.Setup(r => r.GetByIdAsync(rulesetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ruleset);

        _rulesetRepository.Setup(r => r.UpdateAsync(It.IsAny<Ruleset>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ruleset rs, CancellationToken ct) => rs);

        // Act
        var result = await _rulesetService.UpdateCustomRuleAsync(updateCommand);

        // Assert
        result.ShouldNotBeNull();
        result.Description.ShouldBe(updateCommand.Description);
        _rulesetRepository.Verify(r => r.UpdateAsync(It.IsAny<Ruleset>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteCustomRuleAsync_ExistingRule_RemovesFromRuleset()
    {
        // Arrange
        var rulesetId = Guid.NewGuid();
        var ruleId = Guid.NewGuid();
        var rule = new CustomRule
        {
            Id = ruleId,
            RulesetId = rulesetId,
            Name = "Critical Fumbles",
        };

        var ruleset = new Ruleset
        {
            Id = rulesetId,
            Name = "Hardcore Campaign",
            CustomRules = new List<CustomRule> { rule },
        };

        _rulesetRepository.Setup(r => r.GetByIdAsync(rulesetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ruleset);

        _rulesetRepository.Setup(r => r.UpdateAsync(It.IsAny<Ruleset>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ruleset rs, CancellationToken ct) => rs);

        // Act
        await _rulesetService.DeleteCustomRuleAsync(rulesetId, ruleId);

        // Assert
        _rulesetRepository.Verify(r => r.UpdateAsync(It.IsAny<Ruleset>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllRulesetsAsync_ReturnsAll()
    {
        // Arrange
        var rulesets = new List<Ruleset>
        {
            new Ruleset { Id = Guid.NewGuid(), Name = "Hardcore Campaign" },
            new Ruleset { Id = Guid.NewGuid(), Name = "Easy Mode" },
            new Ruleset { Id = Guid.NewGuid(), Name = "Standard 5e" },
        };

        _rulesetRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(rulesets);

        // Act
        var result = await _rulesetService.GetAllRulesetsAsync();

        // Assert
        result.ShouldNotBeNull();
        result.Count().ShouldBe(3);
    }
}
