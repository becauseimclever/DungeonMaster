namespace DungeonMaster.Core.Entities;

/// <summary>Represents a fantasy world definition used by the Dungeon Master.</summary>
public class World : BaseEntity
{
    /// <summary>Gets or sets the world name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the world description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the tone and mood descriptors.</summary>
    public string? ToneMood { get; set; }

    /// <summary>Gets or sets the creation lore in markdown.</summary>
    public string? CreationLore { get; set; }

    /// <summary>Gets or sets the regions belonging to this world.</summary>
    public ICollection<Region> Regions { get; set; } = new List<Region>();

    /// <summary>Gets or sets the factions belonging to this world.</summary>
    public ICollection<Faction> Factions { get; set; } = new List<Faction>();

    /// <summary>Gets or sets the lore entries belonging to this world.</summary>
    public ICollection<Lore> Lores { get; set; } = new List<Lore>();
}
