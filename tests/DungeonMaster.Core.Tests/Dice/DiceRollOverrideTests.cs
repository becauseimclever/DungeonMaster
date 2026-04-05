using DungeonMaster.Core.Dice;
using Shouldly;

namespace DungeonMaster.Core.Tests.Dice;

public class DiceRollOverrideTests
{
    private readonly IDiceService _sut;
    private readonly Guid _campaignId = Guid.NewGuid();

    public DiceRollOverrideTests()
    {
        _sut = new DiceService();
    }

    [Fact]
    public async Task Override_PreservesOriginalRoll()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D20, 0, RollMode.Normal);
        var originalRoll = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);
        var originalTotal = originalRoll.Total;

        // Act
        var overriddenRoll = originalRoll.WithOverride(DiceTestConstants.OverrideValue, DiceTestConstants.OverrideReason);

        // Assert
        overriddenRoll.OriginalTotal.ShouldBe(originalTotal);
    }

    [Fact]
    public async Task Override_SetsNewTotalValue()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D20, 0, RollMode.Normal);
        var originalRoll = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Act
        var overriddenRoll = originalRoll.WithOverride(DiceTestConstants.OverrideValue, DiceTestConstants.OverrideReason);

        // Assert
        overriddenRoll.OverrideValue.ShouldBe(DiceTestConstants.OverrideValue);
    }

    [Fact]
    public async Task Override_RecordsOverrideReason()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D20, 0, RollMode.Normal);
        var originalRoll = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Act
        var overriddenRoll = originalRoll.WithOverride(DiceTestConstants.OverrideValue, DiceTestConstants.OverrideReason);

        // Assert
        overriddenRoll.OverrideReason.ShouldBe(DiceTestConstants.OverrideReason);
    }

    [Fact]
    public async Task Override_OriginalRollRemainsImmutable()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D20, 0, RollMode.Normal);
        var originalRoll = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);
        var originalTotal = originalRoll.Total;
        var originalIndividualResults = originalRoll.IndividualResults.ToList();

        // Act
        _ = originalRoll.WithOverride(DiceTestConstants.OverrideValue, DiceTestConstants.OverrideReason);

        // Assert — original roll is unchanged
        originalRoll.Total.ShouldBe(originalTotal);
        originalRoll.IndividualResults.SequenceEqual(originalIndividualResults).ShouldBeTrue();
        originalRoll.OverrideValue.ShouldBeNull();
    }
}
