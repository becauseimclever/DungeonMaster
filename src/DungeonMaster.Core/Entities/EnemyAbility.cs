namespace DungeonMaster.Core.Entities;

/// <summary>Represents a combat ability for an enemy.</summary>
public class EnemyAbility : BaseEntity
{
    /// <summary>Gets or sets the owning enemy identifier.</summary>
    public Guid EnemyId { get; set; }

    /// <summary>Gets or sets the ability name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the ability description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional attack bonus.</summary>
    public int? AttackBonus { get; set; }

    /// <summary>Gets or sets the optional damage expression.</summary>
    public string? DamageExpression { get; set; }

    /// <summary>Gets or sets the optional damage type.</summary>
    public string? DamageType { get; set; }

    /// <summary>Gets or sets a value indicating whether this ability is passive.</summary>
    public bool IsPassive { get; set; }
}
