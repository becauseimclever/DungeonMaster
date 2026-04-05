namespace DungeonMaster.Core.Entities;

/// <summary>Represents a ruleset definition for a campaign.</summary>
public class Ruleset : BaseEntity
{
    /// <summary>Gets or sets the ruleset name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the ruleset description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets a value indicating whether this ruleset is the default.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets the base rules.</summary>
    public ICollection<Rule> Rules { get; set; } = new List<Rule>();

    /// <summary>Gets or sets the custom rules.</summary>
    public ICollection<CustomRule> CustomRules { get; set; } = new List<CustomRule>();
}
