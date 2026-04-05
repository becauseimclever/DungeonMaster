namespace DungeonMaster.Core.Narrative;

/// <summary>Generates narrative content for various game situations.</summary>
public interface INarrativeEngine
{
    /// <summary>Generates a scene description narrative.</summary>
    /// <param name="context">The scene context.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A narrative response.</returns>
    Task<NarrativeResponse> GenerateSceneDescriptionAsync(SceneContext context, CancellationToken ct = default);

    /// <summary>Generates NPC dialogue narrative.</summary>
    /// <param name="context">The NPC context.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A narrative response.</returns>
    Task<NarrativeResponse> GenerateNpcDialogueAsync(NpcContext context, CancellationToken ct = default);

    /// <summary>Generates encounter narration.</summary>
    /// <param name="context">The encounter context.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A narrative response.</returns>
    Task<NarrativeResponse> GenerateEncounterNarrationAsync(EncounterContext context, CancellationToken ct = default);

    /// <summary>Generates a location description narrative.</summary>
    /// <param name="context">The location context.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A narrative response.</returns>
    Task<NarrativeResponse> GenerateLocationDescriptionAsync(LocationContext context, CancellationToken ct = default);

    /// <summary>Responds to a player action with narrative.</summary>
    /// <param name="context">The player action context.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A narrative response.</returns>
    Task<NarrativeResponse> RespondToPlayerActionAsync(PlayerActionContext context, CancellationToken ct = default);
}
