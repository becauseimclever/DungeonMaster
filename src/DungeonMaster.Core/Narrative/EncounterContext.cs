namespace DungeonMaster.Core.Narrative;

/// <summary>Context for generating encounter narration.</summary>
/// <param name="EncounterId">The encounter identifier.</param>
/// <param name="EncounterType">The type of encounter.</param>
/// <param name="Participants">Names of participants in the encounter.</param>
/// <param name="CampaignContext">Current campaign context.</param>
public sealed record EncounterContext(
    Guid EncounterId,
    string EncounterType,
    IReadOnlyList<string> Participants,
    string CampaignContext);
