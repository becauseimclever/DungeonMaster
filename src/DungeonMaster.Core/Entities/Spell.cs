namespace DungeonMaster.Core.Entities;

/// <summary>Represents a spell item.</summary>
public class Spell : Item
{
    /// <summary>Initializes a new instance of the <see cref="Spell"/> class.</summary>
    public Spell() => ItemType = global::DungeonMaster.Core.Entities.ItemType.Spell.ToString();

    /// <summary>Gets or sets the spell level (0-9).</summary>
    public int Level { get; set; }

    /// <summary>Gets or sets the spell school.</summary>
    public string? School { get; set; }

    /// <summary>Gets or sets the casting time.</summary>
    public string? CastingTime { get; set; }

    /// <summary>Gets or sets the spell range.</summary>
    public string? Range { get; set; }

    /// <summary>Gets or sets the spell components.</summary>
    public string? Components { get; set; }

    /// <summary>Gets or sets the spell duration.</summary>
    public string? Duration { get; set; }
}
