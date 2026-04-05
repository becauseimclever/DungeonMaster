namespace DungeonMaster.Core.Entities;

/// <summary>Represents a custom rule override within a ruleset.</summary>
public class CustomRule : BaseEntity
{
    /// <summary>Gets or sets the rule name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the rule description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the rule text.</summary>
    public string? RuleText { get; set; }

    /// <summary>Gets or sets the rule priority.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets the owning ruleset identifier.</summary>
    public Guid RulesetId { get; set; }

    /// <summary>Gets or sets the owning ruleset.</summary>
    public Ruleset? Ruleset { get; set; }
}
