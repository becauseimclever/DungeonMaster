namespace DungeonMaster.Core.Entities;

/// <summary>Represents a character stat modification.</summary>
public sealed class CharacterStatOverride : BaseEntity
{
    /// <summary>Gets or sets the character sheet identifier.</summary>
    public Guid CharacterSheetId { get; set; }

    /// <summary>Gets or sets the stat name.</summary>
    public string StatName { get; set; } = string.Empty;

    /// <summary>Gets or sets the stat delta value.</summary>
    public int Delta { get; set; }

    /// <summary>Gets or sets the last modified timestamp.</summary>
    public DateTime LastModifiedAtUtc { get; set; }
}
