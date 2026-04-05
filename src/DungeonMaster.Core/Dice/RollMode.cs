namespace DungeonMaster.Core.Dice;

/// <summary>Roll mode for dice evaluation.</summary>
public enum RollMode
{
    /// <summary>Standard roll evaluation.</summary>
    Normal,

    /// <summary>Roll twice and take the higher value.</summary>
    Advantage,

    /// <summary>Roll twice and take the lower value.</summary>
    Disadvantage,
}
