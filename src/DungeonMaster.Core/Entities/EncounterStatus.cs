namespace DungeonMaster.Core.Entities;

/// <summary>Represents encounter lifecycle states.</summary>
public enum EncounterStatus
{
    /// <summary>Encounter is pending.</summary>
    Pending,

    /// <summary>Encounter is active.</summary>
    Active,

    /// <summary>Encounter has completed.</summary>
    Completed,

    /// <summary>Encounter ended due to fleeing.</summary>
    Fled,
}
