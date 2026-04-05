using DungeonMaster.Core.Dice;
using Shouldly;

namespace DungeonMaster.Core.Tests.Dice;

public class DiceServiceTests
{
    private readonly IDiceService _sut;
    private readonly Guid _campaignId = Guid.NewGuid();

    public DiceServiceTests()
    {
        _sut = new DiceService();
    }

    [Fact]
    public async Task Roll_SingleD20_ReturnsValueBetween1And20()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D20, 0, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.Total.ShouldBeInRange(DiceTestConstants.MinD20, DiceTestConstants.MaxD20);
    }

    [Fact]
    public async Task Roll_MultipleD6_ReturnsSumWithinExpectedRange()
    {
        // Arrange
        var expression = new DiceExpression(3, DieType.D6, 0, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.Total.ShouldBeInRange(DiceTestConstants.ThreeDiceSumMin, DiceTestConstants.ThreeDiceSumMax);
    }

    [Fact]
    public async Task Roll_WithPositiveModifier_AddsModifierToTotal()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D6, DiceTestConstants.PositiveModifier, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.EffectiveTotal.ShouldBeInRange(DiceTestConstants.D6PlusThreeMin, DiceTestConstants.D6PlusThreeMax);
    }

    [Fact]
    public async Task Roll_WithNegativeModifier_SubtractsModifierFromTotal()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D6, -1, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.EffectiveTotal.ShouldBeInRange(DiceTestConstants.D6MinusOneMin, DiceTestConstants.D6MinusOneMax);
    }

    [Fact]
    public async Task Roll_Result_PreservesIndividualDieValues()
    {
        // Arrange
        const int diceCount = 3;
        var expression = new DiceExpression(diceCount, DieType.D6, 0, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.IndividualResults.Count.ShouldBe(diceCount);
    }

    [Fact]
    public async Task Roll_Result_TotalEqualsIndividualSumPlusModifier()
    {
        // Arrange
        const int modifier = 3;
        var expression = new DiceExpression(3, DieType.D6, modifier, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        var expectedTotal = result.IndividualResults.Sum();
        result.Total.ShouldBe(expectedTotal);
        result.EffectiveTotal.ShouldBe(expectedTotal + modifier);
    }

    [Fact]
    public async Task Roll_Result_ExpressionMatchesInput()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D20, 5, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.Expression.ShouldBe(expression);
    }

    [Fact]
    public async Task Roll_Result_RolledAtIsUtc()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D20, 0, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.RolledAtUtc.Kind.ShouldBe(DateTimeKind.Utc);
    }

    [Fact]
    public async Task Roll_D100_ReturnsValueBetween1And100()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D100, 0, RollMode.Normal);

        // Act
        var result = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.Total.ShouldBeInRange(DiceTestConstants.MinD100, DiceTestConstants.MaxD100);
    }

    [Fact]
    public async Task RollAdvantage_ReturnsTwoResultsAndHigherValue()
    {
        // Arrange / Act
        var result = await _sut.RollAdvantageAsync(DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.IndividualResults.Count.ShouldBe(2);
        result.Total.ShouldBe(result.IndividualResults.Max());
    }

    [Fact]
    public async Task RollDisadvantage_ReturnsTwoResultsAndLowerValue()
    {
        // Arrange / Act
        var result = await _sut.RollDisadvantageAsync(DiceTestConstants.RolledBy, _campaignId);

        // Assert
        result.IndividualResults.Count.ShouldBe(2);
        result.Total.ShouldBe(result.IndividualResults.Min());
    }

    [Fact]
    public async Task Roll_CryptographicRandomness_DistributionIsUniform()
    {
        // Arrange
        var expression = new DiceExpression(1, DieType.D6, 0, RollMode.Normal);
        var faceCounts = new Dictionary<int, int> { [1] = 0, [2] = 0, [3] = 0, [4] = 0, [5] = 0, [6] = 0 };

        // Act
        for (int i = 0; i < DiceTestConstants.RollIterationsForDistributionTest; i++)
        {
            var roll = await _sut.RollAsync(expression, DiceTestConstants.RolledBy, _campaignId);
            faceCounts[roll.Total]++;
        }

        // Assert — each face should appear within tolerance of expected frequency
        foreach (var count in faceCounts.Values)
        {
            var actualFrequency = (double)count / DiceTestConstants.RollIterationsForDistributionTest;
            actualFrequency.ShouldBeInRange(
                DiceTestConstants.ExpectedFaceFrequency - DiceTestConstants.DistributionTolerance,
                DiceTestConstants.ExpectedFaceFrequency + DiceTestConstants.DistributionTolerance);
        }
    }
}
