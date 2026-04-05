namespace DungeonMaster.Core.Entities;

/// <summary>Represents a playable character race (e.g. Human, Elf).</summary>
public class CharacterRace : BaseEntity
{
    /// <summary>Gets or sets the race name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the race description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets a value indicating whether this race is available for selection.</summary>
    public bool IsAvailable { get; set; } = true;
}
