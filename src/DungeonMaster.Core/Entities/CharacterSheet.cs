namespace DungeonMaster.Core.Entities;

/// <summary>Represents a player character sheet.</summary>
public sealed class CharacterSheet : BaseEntity
{
    /// <summary>Gets or sets the player identifier.</summary>
    public Guid PlayerId { get; set; }
}
