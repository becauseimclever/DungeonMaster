namespace DungeonMaster.Core.Entities;

/// <summary>Represents an enemy loot table.</summary>
public class LootTable : BaseEntity
{
    /// <summary>Gets or sets the enemy identifier.</summary>
    public Guid EnemyId { get; set; }

    /// <summary>Gets or sets the enemy navigation.</summary>
    public Enemy? Enemy { get; set; }

    /// <summary>Gets or sets the loot entries.</summary>
    public ICollection<LootEntry> Entries { get; set; } = new List<LootEntry>();
}
