namespace DungeonMaster.Core.Narrative;

/// <summary>Context for generating scene descriptions.</summary>
/// <param name="CampaignId">The campaign identifier.</param>
/// <param name="WorldDescription">Markdown description of the world.</param>
/// <param name="ActiveHouseRules">Active house rules for the campaign.</param>
/// <param name="CurrentLocation">Current location name.</param>
/// <param name="PlayerCharacters">List of player character names.</param>
/// <param name="RecentEvents">Recent events in the campaign.</param>
public sealed record SceneContext(
    Guid CampaignId,
    string WorldDescription,
    IReadOnlyList<string> ActiveHouseRules,
    string CurrentLocation,
    IReadOnlyList<string> PlayerCharacters,
    IReadOnlyList<string> RecentEvents);
