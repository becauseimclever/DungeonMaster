namespace DungeonMaster.Core.Actions;

/// <summary>Handles AI action execution.</summary>
/// <typeparam name="TAction">The action type.</typeparam>
public interface IAiActionHandler<in TAction>
    where TAction : IAiAction
{
    /// <summary>Handles an action.</summary>
    /// <param name="action">The action to handle.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The action result.</returns>
    Task<AiActionResult> HandleAsync(TAction action, CancellationToken cancellationToken = default);
}
