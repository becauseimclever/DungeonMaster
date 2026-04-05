namespace DungeonMaster.Core.Dice;

/// <summary>Represents the result of a dice roll.</summary>
public sealed record DiceRoll
{
    /// <summary>Gets the roll expression.</summary>
    public DiceExpression Expression { get; init; } = null!;

    /// <summary>Gets the individual die results.</summary>
    public IReadOnlyList<int> IndividualResults { get; init; } = Array.Empty<int>();

    /// <summary>Gets the sum of the individual die results.</summary>
    public int Total { get; init; }

    /// <summary>Gets the modifier applied after rolling.</summary>
    public int Modifier { get; init; }

    /// <summary>Gets the roll mode.</summary>
    public RollMode RollMode { get; init; }

    /// <summary>Gets the UTC timestamp when the roll occurred.</summary>
    public DateTime RolledAtUtc { get; init; }

    /// <summary>Gets the campaign identifier associated with the roll.</summary>
    public Guid CampaignId { get; init; }

    /// <summary>Gets the identity of who rolled.</summary>
    public string RolledBy { get; init; } = string.Empty;

    /// <summary>Gets the original total before any override.</summary>
    public int OriginalTotal { get; init; }

    /// <summary>Gets the override value, if set.</summary>
    public int? OverrideValue { get; init; }

    /// <summary>Gets the override reason, if set.</summary>
    public string? OverrideReason { get; init; }

    /// <summary>Gets the total including modifier or override.</summary>
    public int EffectiveTotal => OverrideValue ?? (Total + Modifier);

    /// <summary>Returns a copy of the roll with an override applied.</summary>
    /// <param name="newValue">The overridden total value.</param>
    /// <param name="reason">The reason for the override.</param>
    /// <returns>The roll with override metadata applied.</returns>
    public DiceRoll WithOverride(int newValue, string reason)
    {
        var originalTotal = OriginalTotal == 0 ? Total : OriginalTotal;
        return this with { OverrideValue = newValue, OverrideReason = reason, OriginalTotal = originalTotal };
    }
}
