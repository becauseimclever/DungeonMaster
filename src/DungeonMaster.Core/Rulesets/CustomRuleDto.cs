namespace DungeonMaster.Core.Rulesets;

/// <summary>Represents a custom rule summary.</summary>
public sealed record CustomRuleDto
{
    /// <summary>Gets the custom rule identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ruleset identifier.</summary>
    public Guid RulesetId { get; init; }

    /// <summary>Gets the rule name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the rule description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the rule text.</summary>
    public string? RuleText { get; init; }

    /// <summary>Gets the rule priority.</summary>
    public int Priority { get; init; }
}
