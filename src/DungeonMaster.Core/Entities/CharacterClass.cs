namespace DungeonMaster.Core.Entities;

/// <summary>Represents a playable character class (e.g. Fighter, Wizard).</summary>
public class CharacterClass : BaseEntity
{
    /// <summary>Gets or sets the class name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the class description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the hit die value (e.g. 10 for d10).</summary>
    public int HitDie { get; set; }

    /// <summary>Gets or sets a value indicating whether this class is available for selection.</summary>
    public bool IsAvailable { get; set; } = true;
}
