namespace DungeonMaster.Core.Narrative;

/// <summary>Context for generating NPC dialogue.</summary>
/// <param name="NpcName">The NPC's name.</param>
/// <param name="NpcRole">The NPC's role or occupation.</param>
/// <param name="CampaignContext">Current campaign context.</param>
/// <param name="ConversationHistory">Recent conversation turns.</param>
public sealed record NpcContext(
    string NpcName,
    string NpcRole,
    string CampaignContext,
    IReadOnlyList<string> ConversationHistory);
