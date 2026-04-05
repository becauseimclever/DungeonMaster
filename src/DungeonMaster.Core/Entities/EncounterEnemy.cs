namespace DungeonMaster.Core.Entities;

/// <summary>Represents an enemy instance in an encounter.</summary>
public class EncounterEnemy : BaseEntity
{
    /// <summary>Gets or sets the encounter identifier.</summary>
    public Guid EncounterId { get; set; }

    /// <summary>Gets or sets the enemy identifier.</summary>
    public Guid EnemyId { get; set; }

    /// <summary>Gets or sets the enemy navigation.</summary>
    public Enemy? Enemy { get; set; }

    /// <summary>Gets or sets the current hit points.</summary>
    public int CurrentHitPoints { get; set; }

    /// <summary>Gets or sets a value indicating whether the enemy is defeated.</summary>
    public bool IsDefeated { get; set; }
}
