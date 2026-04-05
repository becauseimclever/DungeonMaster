using DungeonMaster.Core.Dice;
using Shouldly;

namespace DungeonMaster.Core.Tests.Dice;

public class DiceExpressionParserTests
{
    private readonly IDiceService _sut;

    public DiceExpressionParserTests()
    {
        _sut = new DiceService();
    }

    [Fact]
    public void ParseExpression_SimpleDie_ParsesCorrectly()
    {
        // Arrange
        const string input = DiceTestConstants.SimpleD20Expression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeTrue();
        result.Value.DiceCount.ShouldBe(1);
        result.Value.DieType.ShouldBe(DieType.D20);
        result.Value.Modifier.ShouldBe(0);
    }

    [Fact]
    public void ParseExpression_MultipleDice_ParsesCorrectly()
    {
        // Arrange
        const string input = DiceTestConstants.ThreeD6Expression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeTrue();
        result.Value.DiceCount.ShouldBe(3);
        result.Value.DieType.ShouldBe(DieType.D6);
        result.Value.Modifier.ShouldBe(0);
    }

    [Fact]
    public void ParseExpression_WithPositiveModifier_ParsesCorrectly()
    {
        // Arrange
        const string input = DiceTestConstants.D20PlusFiveExpression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeTrue();
        result.Value.DiceCount.ShouldBe(1);
        result.Value.DieType.ShouldBe(DieType.D20);
        result.Value.Modifier.ShouldBe(5);
    }

    [Fact]
    public void ParseExpression_WithNegativeModifier_ParsesCorrectly()
    {
        // Arrange
        const string input = DiceTestConstants.D8MinusTwoExpression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeTrue();
        result.Value.DiceCount.ShouldBe(1);
        result.Value.DieType.ShouldBe(DieType.D8);
        result.Value.Modifier.ShouldBe(-2);
    }

    [Fact]
    public void ParseExpression_ShorthandSingleDie_ParsesCorrectly()
    {
        // Arrange
        const string input = DiceTestConstants.ShorthandD20Expression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeTrue();
        result.Value.DiceCount.ShouldBe(1);
        result.Value.DieType.ShouldBe(DieType.D20);
        result.Value.Modifier.ShouldBe(0);
    }

    [Fact]
    public void ParseExpression_InvalidExpression_ReturnsError()
    {
        // Arrange
        const string input = DiceTestConstants.InvalidExpression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeFalse();
        result.Error.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public void ParseExpression_ZeroDice_ReturnsError()
    {
        // Arrange
        const string input = DiceTestConstants.ZeroDiceExpression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeFalse();
        result.Error.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public void ParseExpression_NegativeDiceCount_ReturnsError()
    {
        // Arrange
        const string input = DiceTestConstants.NegativeDiceExpression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeFalse();
        result.Error.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public void ParseExpression_UnknownDieType_ReturnsError()
    {
        // Arrange
        const string input = DiceTestConstants.UnknownDieTypeExpression;

        // Act
        var result = _sut.ParseExpression(input);

        // Assert
        result.IsOk.ShouldBeFalse();
        result.Error.ShouldNotBeNullOrEmpty();
    }
}
