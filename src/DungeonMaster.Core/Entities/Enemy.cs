namespace DungeonMaster.Core.Entities;

/// <summary>Represents an enemy definition.</summary>
public class Enemy : BaseEntity
{
    /// <summary>Gets or sets the enemy name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the enemy description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the challenge rating.</summary>
    public decimal ChallengeRating { get; set; }

    /// <summary>Gets or sets the maximum hit points.</summary>
    public int MaxHitPoints { get; set; }

    /// <summary>Gets or sets the armor class.</summary>
    public int ArmorClass { get; set; }

    /// <summary>Gets or sets the movement speed.</summary>
    public int Speed { get; set; }

    /// <summary>Gets or sets the optional stored image identifier.</summary>
    public Guid? ImageId { get; set; }

    /// <summary>Gets or sets the combat stats.</summary>
    public CombatStats CombatStats { get; set; } = new();

    /// <summary>Gets or sets the enemy abilities.</summary>
    public ICollection<EnemyAbility> Abilities { get; set; } = new List<EnemyAbility>();

    /// <summary>Gets or sets the loot table.</summary>
    public LootTable? LootTable { get; set; }
}
