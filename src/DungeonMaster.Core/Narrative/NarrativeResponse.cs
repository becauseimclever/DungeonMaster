namespace DungeonMaster.Core.Narrative;

/// <summary>AI-generated narrative response.</summary>
/// <param name="Text">The generated narrative text.</param>
/// <param name="RequiresHumanReview">Whether this narrative requires Human DM approval.</param>
/// <param name="Type">The type of narrative generated.</param>
public sealed record NarrativeResponse(
    string Text,
    bool RequiresHumanReview,
    NarrativeType Type);
