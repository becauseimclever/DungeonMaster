namespace DungeonMaster.Core.Dice;

/// <summary>Represents a simplified dice roll result for action handlers.</summary>
public sealed record DiceRollResult(
    DiceExpression Expression,
    IReadOnlyList<int> IndividualResults,
    int Total,
    int EffectiveTotal,
    DateTime RolledAtUtc);
