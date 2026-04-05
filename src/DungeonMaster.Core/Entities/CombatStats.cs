namespace DungeonMaster.Core.Entities;

/// <summary>Represents combat ability scores for an enemy.</summary>
public sealed class CombatStats
{
    /// <summary>Gets or sets the strength score.</summary>
    public int Strength { get; set; }

    /// <summary>Gets or sets the dexterity score.</summary>
    public int Dexterity { get; set; }

    /// <summary>Gets or sets the constitution score.</summary>
    public int Constitution { get; set; }

    /// <summary>Gets or sets the intelligence score.</summary>
    public int Intelligence { get; set; }

    /// <summary>Gets or sets the wisdom score.</summary>
    public int Wisdom { get; set; }

    /// <summary>Gets or sets the charisma score.</summary>
    public int Charisma { get; set; }
}
