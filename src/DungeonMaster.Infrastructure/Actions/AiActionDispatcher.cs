using DungeonMaster.Core.Actions;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.Infrastructure.Actions;

/// <summary>Dispatches AI actions to their respective handlers.</summary>
public sealed class AiActionDispatcher : IAiActionDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>Initializes a new instance of the <see cref="AiActionDispatcher"/> class.</summary>
    /// <param name="serviceProvider">Service provider for resolving handlers.</param>
    public AiActionDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<AiActionResult>> DispatchAsync(
        IReadOnlyList<IAiAction> actions,
        bool autopilotEnabled,
        CancellationToken ct = default)
    {
        if (actions is null)
        {
            throw new ArgumentNullException(nameof(actions));
        }

        if (!autopilotEnabled)
        {
            return actions.Select(_ => AiActionResult.PendingApproval()).ToList().AsReadOnly();
        }

        var results = new List<AiActionResult>();

        foreach (var action in actions)
        {
            try
            {
                var result = await DispatchSingleAsync(action, ct);
                results.Add(result);
            }
            catch (InvalidOperationException ex)
            {
                results.Add(AiActionResult.Failed($"No handler registered for action type '{action.GetType().Name}'. {ex.Message}"));
            }
            catch (Exception ex)
            {
                results.Add(AiActionResult.Failed(ex.Message));
            }
        }

        return results.AsReadOnly();
    }

    private async Task<AiActionResult> DispatchSingleAsync(IAiAction action, CancellationToken ct)
    {
        var actionType = action.GetType();
        var handlerType = typeof(IAiActionHandler<>).MakeGenericType(actionType);

        var handler = _serviceProvider.GetService(handlerType)
            ?? throw new InvalidOperationException($"No handler registered for '{actionType.Name}'.");

        var handleMethod = handlerType.GetMethod(nameof(IAiActionHandler<IAiAction>.HandleAsync))
            ?? throw new InvalidOperationException($"HandleAsync method not found on handler for '{actionType.Name}'.");

        var task = (Task<AiActionResult>)handleMethod.Invoke(handler, [action, ct])!;
        return await task;
    }
}
