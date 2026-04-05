using DungeonMaster.Core.Actions;
using DungeonMaster.Infrastructure.Actions;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Actions;

/// <summary>
/// Unit tests for TriggerEncounterActionHandler — verifies it is an intentional no-op stub
/// that succeeds silently and logs the trigger attempt.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class TriggerEncounterActionHandlerTests
{
    private const string EncounterTypeAmbush = "Ambush";
    private const string EncounterNotes      = "Three goblins emerge from the shadows.";

    // ── HandleAsync_Always_ReturnsSuccessWithoutSideEffects ───────────────────

    [Fact]
    public async Task HandleAsync_Always_ReturnsSuccessWithoutSideEffects()
    {
        // Arrange — no repositories; handler is a no-op stub
        var logger  = new Mock<ILogger<TriggerEncounterActionHandler>>();
        var handler = new TriggerEncounterActionHandler(logger.Object);
        var action  = new TriggerEncounterAction(EncounterType: EncounterTypeAmbush, Notes: EncounterNotes);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert — no-op stub MUST succeed, not throw, and have zero game-state side effects
        result.Success.ShouldBeTrue();
        result.ErrorMessage.ShouldBeNull();
    }

    // ── HandleAsync_LogsEncounterTriggerAttempt ───────────────────────────────

    [Fact]
    public async Task HandleAsync_LogsEncounterTriggerAttempt()
    {
        // Arrange
        var logger  = new Mock<ILogger<TriggerEncounterActionHandler>>();
        var handler = new TriggerEncounterActionHandler(logger.Object);
        var action  = new TriggerEncounterAction(EncounterType: EncounterTypeAmbush, Notes: null);

        // Act
        await handler.HandleAsync(action);

        // Assert — handler must log the trigger attempt so it is auditable even as a stub
        logger.Verify(
            l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Encounter triggered")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
