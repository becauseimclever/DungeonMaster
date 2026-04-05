namespace DungeonMaster.Core.Rulesets;

/// <summary>Represents a request to update a custom rule.</summary>
public sealed record UpdateCustomRuleCommand
{
    /// <summary>Gets the rule identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ruleset identifier.</summary>
    public Guid RulesetId { get; init; }

    /// <summary>Gets the updated name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the updated description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the updated rule text.</summary>
    public string? RuleText { get; init; }

    /// <summary>Gets the updated rule priority.</summary>
    public int? Priority { get; init; }
}
