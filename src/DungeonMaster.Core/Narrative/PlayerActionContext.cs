namespace DungeonMaster.Core.Narrative;

/// <summary>Context for responding to player actions.</summary>
/// <param name="PlayerId">The player identifier.</param>
/// <param name="ActionText">The player's action text.</param>
/// <param name="CurrentSceneContext">The current scene context.</param>
/// <param name="CommandType">The type of command issued.</param>
public sealed record PlayerActionContext(
    Guid PlayerId,
    string ActionText,
    SceneContext CurrentSceneContext,
    string CommandType);
