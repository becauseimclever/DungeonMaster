namespace DungeonMaster.Core.Narrative;

/// <summary>Narrative type classification for AI-generated content.</summary>
public enum NarrativeType
{
    /// <summary>Scene description narrative.</summary>
    SceneDescription,

    /// <summary>NPC dialogue narrative.</summary>
    NpcDialogue,

    /// <summary>Combat or encounter narration.</summary>
    Encounter,

    /// <summary>Location description narrative.</summary>
    Location,

    /// <summary>Player action response narrative.</summary>
    PlayerResponse,
}
