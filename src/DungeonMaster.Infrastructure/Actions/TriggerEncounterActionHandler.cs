using DungeonMaster.Core.Actions;
using Microsoft.Extensions.Logging;

namespace DungeonMaster.Infrastructure.Actions;

/// <summary>Handles TriggerEncounterAction as a documented no-op stub.</summary>
public sealed class TriggerEncounterActionHandler : IAiActionHandler<TriggerEncounterAction>
{
    private readonly ILogger<TriggerEncounterActionHandler> _logger;

    /// <summary>Initializes a new instance of the <see cref="TriggerEncounterActionHandler"/> class.</summary>
    /// <param name="logger">Logger.</param>
    public TriggerEncounterActionHandler(ILogger<TriggerEncounterActionHandler> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public Task<AiActionResult> HandleAsync(TriggerEncounterAction action, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Encounter triggered: Type={EncounterType}, Notes={Notes}. Battle system not yet implemented.",
            action.EncounterType,
            action.Notes);

        return Task.FromResult(AiActionResult.Succeeded("Encounter logged (battle system pending)."));
    }
}
