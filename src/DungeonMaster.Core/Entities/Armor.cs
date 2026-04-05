namespace DungeonMaster.Core.Entities;

/// <summary>Represents an armor item.</summary>
public class Armor : Item
{
    /// <summary>Initializes a new instance of the <see cref="Armor"/> class.</summary>
    public Armor() => ItemType = global::DungeonMaster.Core.Entities.ItemType.Armor.ToString();

    /// <summary>Gets or sets the armor class value.</summary>
    public int ArmorClass { get; set; }

    /// <summary>Gets or sets the armor type.</summary>
    public string? ArmorType { get; set; }

    /// <summary>Gets or sets a value indicating whether stealth checks have disadvantage.</summary>
    public bool StealthDisadvantage { get; set; }
}
