namespace DungeonMaster.Core.Actions;

/// <summary>Dispatches AI actions to their handlers.</summary>
public interface IAiActionDispatcher
{
    /// <summary>Dispatches actions for handling.</summary>
    /// <param name="actions">The actions to dispatch.</param>
    /// <param name="autopilotEnabled">Whether autopilot is enabled.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The action results.</returns>
    Task<IReadOnlyList<AiActionResult>> DispatchAsync(
        IReadOnlyList<IAiAction> actions,
        bool autopilotEnabled,
        CancellationToken ct = default);
}
