namespace DungeonMaster.Core.Narrative;

/// <summary>Human DM decision on AI-generated narrative proposals.</summary>
public enum HumanDecision
{
    /// <summary>Human DM approved the AI proposal.</summary>
    Approved,

    /// <summary>Human DM edited the AI proposal.</summary>
    Edited,

    /// <summary>Human DM rejected the AI proposal.</summary>
    Rejected,

    /// <summary>Human DM overrode with custom text.</summary>
    Overridden,
}
