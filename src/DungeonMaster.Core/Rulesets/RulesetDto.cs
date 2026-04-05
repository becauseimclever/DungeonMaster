namespace DungeonMaster.Core.Rulesets;

/// <summary>Represents a ruleset summary.</summary>
public sealed record RulesetDto
{
    /// <summary>Gets the ruleset identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ruleset name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the ruleset description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets a value indicating whether this ruleset is the default.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the base rule count.</summary>
    public int RuleCount { get; init; }

    /// <summary>Gets the custom rule count.</summary>
    public int CustomRuleCount { get; init; }
}
