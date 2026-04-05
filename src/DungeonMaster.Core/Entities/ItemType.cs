namespace DungeonMaster.Core.Entities;

/// <summary>Defines supported item categories.</summary>
public enum ItemType
{
    /// <summary>Generic item without a specialized subtype.</summary>
    Generic,

    /// <summary>Weapon item.</summary>
    Weapon,

    /// <summary>Armor item.</summary>
    Armor,

    /// <summary>Spell item.</summary>
    Spell,

    /// <summary>Potion item.</summary>
    Potion,

    /// <summary>Tool item.</summary>
    Tool,

    /// <summary>Treasure item.</summary>
    Treasure,
}
