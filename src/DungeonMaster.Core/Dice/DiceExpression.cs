namespace DungeonMaster.Core.Dice;

/// <summary>Represents a dice roll expression.</summary>
public sealed record DiceExpression
{
    /// <summary>Initializes a new instance of the <see cref="DiceExpression"/> class.</summary>
    /// <param name="diceCount">The number of dice to roll.</param>
    /// <param name="dieType">The die type.</param>
    /// <param name="modifier">The modifier applied after rolling.</param>
    /// <param name="rollMode">The roll mode.</param>
    public DiceExpression(int diceCount, DieType dieType, int modifier, RollMode rollMode = RollMode.Normal)
    {
        DiceCount = diceCount;
        DieType = dieType;
        Modifier = modifier;
        RollMode = rollMode;
    }

    /// <summary>Gets the number of dice to roll.</summary>
    public int DiceCount { get; init; }

    /// <summary>Gets the number of dice to roll (alias for <see cref="DiceCount"/>).</summary>
    public int Count => DiceCount;

    /// <summary>Gets the die type.</summary>
    public DieType DieType { get; init; }

    /// <summary>Gets the modifier applied after rolling.</summary>
    public int Modifier { get; init; }

    /// <summary>Gets the roll mode.</summary>
    public RollMode RollMode { get; init; }
}
