using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Dice;

namespace DungeonMaster.Infrastructure.Actions;

/// <summary>Handles RollDiceAction by parsing and rolling dice expressions.</summary>
public sealed class RollDiceActionHandler : IAiActionHandler<RollDiceAction>
{
    private readonly IDiceService _diceService;
    private readonly bool _autopilotEnabled;

    /// <summary>Initializes a new instance of the <see cref="RollDiceActionHandler"/> class.</summary>
    /// <param name="diceService">Dice service.</param>
    /// <param name="autopilotEnabled">Whether autopilot is enabled.</param>
    public RollDiceActionHandler(IDiceService diceService, bool autopilotEnabled = true)
    {
        _diceService = diceService;
        _autopilotEnabled = autopilotEnabled;
    }

    /// <inheritdoc />
    public async Task<AiActionResult> HandleAsync(RollDiceAction action, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _diceService.ParseAndRollAsync(
                action.Expression,
                action.RolledBy,
                action.CampaignId,
                cancellationToken);

            var payload = $"Rolled {action.Expression}: {result.EffectiveTotal}";

            if (_autopilotEnabled)
            {
                return AiActionResult.Succeeded(payload);
            }

            var pendingResult = AiActionResult.Succeeded(payload);
            return pendingResult with { RequiresApproval = true };
        }
        catch (DiceExpressionParseException ex)
        {
            return AiActionResult.Failed(ex.Message);
        }
    }
}
