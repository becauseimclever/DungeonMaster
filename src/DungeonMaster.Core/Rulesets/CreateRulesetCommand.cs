namespace DungeonMaster.Core.Rulesets;

/// <summary>Represents a ruleset creation request.</summary>
public sealed record CreateRulesetCommand
{
    /// <summary>Gets the ruleset name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the ruleset description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the base ruleset identifier.</summary>
    public Guid? BaseRulesetId { get; init; }
}
