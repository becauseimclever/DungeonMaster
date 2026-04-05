namespace DungeonMaster.Core.Dice;

/// <summary>Exception thrown when a dice expression cannot be parsed.</summary>
public sealed class DiceExpressionParseException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="DiceExpressionParseException"/> class.</summary>
    /// <param name="message">The exception message.</param>
    public DiceExpressionParseException(string message)
        : base(message)
    {
    }
}
