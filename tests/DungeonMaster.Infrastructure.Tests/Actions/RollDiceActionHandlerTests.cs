using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Dice;
using DungeonMaster.Infrastructure.Actions;
using Moq;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Actions;

/// <summary>
/// Unit tests for RollDiceActionHandler — verifies dice expression evaluation via IDiceService,
/// invalid expression handling, and autopilot approval gate behaviour.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class RollDiceActionHandlerTests
{
    private const string ValidExpression = "2d6+3";
    private const string InvalidExpression = "zz??##";
    private const int RollTotal = 10;

    private static readonly Guid SampleRolledBy = new("f1000000-0000-0000-0000-000000000001");
    private static readonly Guid SampleCampaignId = new("f1000000-0000-0000-0000-000000000002");

    // ── HandleAsync_ValidExpression_ReturnsRollResult ─────────────────────────
    [Fact]
    public async Task HandleAsync_ValidExpression_ReturnsRollResult()
    {
        // Arrange
        var diceService = new Mock<IDiceService>();
        diceService.Setup(d => d.ParseAndRollAsync(
                ValidExpression,
                SampleRolledBy,
                SampleCampaignId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildDiceRollResult());

        var handler = new RollDiceActionHandler(diceService.Object);
        var action = new RollDiceAction(Expression: ValidExpression, RolledBy: SampleRolledBy, CampaignId: SampleCampaignId);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeTrue();
        result.Payload.ShouldNotBeNull();
    }

    // ── HandleAsync_InvalidExpression_ReturnsFailure ──────────────────────────
    [Fact]
    public async Task HandleAsync_InvalidExpression_ReturnsFailure()
    {
        // Arrange
        var diceService = new Mock<IDiceService>();
        diceService.Setup(d => d.ParseAndRollAsync(
                InvalidExpression,
                SampleRolledBy,
                SampleCampaignId,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DiceExpressionParseException($"Cannot parse expression: '{InvalidExpression}'."));

        var handler = new RollDiceActionHandler(diceService.Object);
        var action = new RollDiceAction(Expression: InvalidExpression, RolledBy: SampleRolledBy, CampaignId: SampleCampaignId);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeFalse();
        result.ErrorMessage.ShouldNotBeNullOrWhiteSpace();
    }

    // ── HandleAsync_AutopilotEnabled_ReturnsResultDirectly ───────────────────
    [Fact]
    public async Task HandleAsync_AutopilotEnabled_ReturnsResultDirectly()
    {
        // Arrange — autopilot on: roll result returned immediately without Human DM approval gate
        var rollResult = BuildDiceRollResult();
        var diceService = new Mock<IDiceService>();
        diceService.Setup(d => d.ParseAndRollAsync(
                ValidExpression,
                SampleRolledBy,
                SampleCampaignId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rollResult);

        var handler = new RollDiceActionHandler(diceService.Object, autopilotEnabled: true);
        var action = new RollDiceAction(Expression: ValidExpression, RolledBy: SampleRolledBy, CampaignId: SampleCampaignId);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert — result is immediately usable, not gated behind approval
        result.Success.ShouldBeTrue();
        result.RequiresApproval.ShouldBeFalse();
    }

    // ── HandleAsync_AutopilotDisabled_MarksResultAsRequiringApproval ──────────
    [Fact]
    public async Task HandleAsync_AutopilotDisabled_MarksResultAsRequiringApproval()
    {
        // Arrange — autopilot off: roll result must be reviewed by Human DM before use
        var rollResult = BuildDiceRollResult();
        var diceService = new Mock<IDiceService>();
        diceService.Setup(d => d.ParseAndRollAsync(
                ValidExpression,
                SampleRolledBy,
                SampleCampaignId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rollResult);

        var handler = new RollDiceActionHandler(diceService.Object, autopilotEnabled: false);
        var action = new RollDiceAction(Expression: ValidExpression, RolledBy: SampleRolledBy, CampaignId: SampleCampaignId);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert — Human DM must review before the roll result affects game state
        result.Success.ShouldBeTrue();
        result.RequiresApproval.ShouldBeTrue();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static DiceRollResult BuildDiceRollResult() =>
        new(
            new DiceExpression(2, DieType.D6, 3, RollMode.Normal),
            [4, 3],
            7,
            RollTotal,
            DateTime.UtcNow);
}
