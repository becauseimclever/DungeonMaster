namespace DungeonMaster.Core.Entities;

/// <summary>Represents a weapon item.</summary>
public class Weapon : Item
{
    /// <summary>Initializes a new instance of the <see cref="Weapon"/> class.</summary>
    public Weapon() => ItemType = global::DungeonMaster.Core.Entities.ItemType.Weapon.ToString();

    /// <summary>Gets or sets the damage expression (e.g. 1d6).</summary>
    public string? DamageExpression { get; set; }

    /// <summary>Gets or sets the damage type.</summary>
    public string? DamageType { get; set; }

    /// <summary>Gets or sets the weapon properties as a JSON array string.</summary>
    public string? WeaponProperties { get; set; }
}
