using DungeonMaster.Core.Actions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.Actions;

/// <summary>
/// Contract tests for IAiActionDispatcher — verifies the dispatcher's expected behaviour
/// using mocked handlers registered in a test service collection.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class AiActionDispatcherContractTests
{
    private static readonly Guid SamplePlayerId = new("b1000000-0000-0000-0000-000000000001");
    private static readonly Guid SampleItemId   = new("b1000000-0000-0000-0000-000000000002");
    private const int DefaultQuantity = 1;

    // ── Helpers ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Minimal dispatcher test double that resolves typed handlers from a service provider
    /// and honours the autopilotEnabled flag. Documents the contract AiActionDispatcher
    /// (Infrastructure) must honour.
    /// </summary>
    private sealed class TestAiActionDispatcher : IAiActionDispatcher
    {
        private readonly IServiceProvider _sp;

        public TestAiActionDispatcher(IServiceProvider sp) => _sp = sp;

        public async Task<IReadOnlyList<AiActionResult>> DispatchAsync(
            IReadOnlyList<IAiAction> actions,
            bool autopilotEnabled,
            CancellationToken ct = default)
        {
            if (actions is null)
                throw new ArgumentNullException(nameof(actions));

            if (!autopilotEnabled)
                return actions.Select(_ => AiActionResult.PendingApproval()).ToList().AsReadOnly();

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
            if (action is GiveItemAction giveItem)
            {
                var handler = _sp.GetRequiredService<IAiActionHandler<GiveItemAction>>();
                return await handler.HandleAsync(giveItem, ct);
            }

            throw new InvalidOperationException($"No handler registered for '{action.GetType().Name}'.");
        }
    }

    private static IAiActionDispatcher BuildDispatcher(IServiceProvider sp) =>
        new TestAiActionDispatcher(sp);

    // ── DispatchAsync_KnownActionType_InvokesCorrectHandler ───────────────────

    [Fact]
    public async Task DispatchAsync_KnownActionType_InvokesCorrectHandler()
    {
        // Arrange
        var handlerMock = new Mock<IAiActionHandler<GiveItemAction>>();
        handlerMock.Setup(h => h.HandleAsync(It.IsAny<GiveItemAction>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(AiActionResult.Succeeded());

        var sp = new ServiceCollection()
            .AddSingleton(handlerMock.Object)
            .BuildServiceProvider();

        var dispatcher = BuildDispatcher(sp);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        await dispatcher.DispatchAsync([action], autopilotEnabled: true);

        // Assert
        handlerMock.Verify(h => h.HandleAsync(It.IsAny<GiveItemAction>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── DispatchAsync_UnknownActionType_ReturnsFailureResult ──────────────────

    [Fact]
    public async Task DispatchAsync_UnknownActionType_ReturnsFailureResult()
    {
        // Arrange — no handler registered for TriggerEncounterAction in this service collection
        var sp = new ServiceCollection().BuildServiceProvider();
        var dispatcher = BuildDispatcher(sp);
        var unknownAction = new TriggerEncounterAction(EncounterType: "Ambush", Notes: null);

        // Act
        var results = await dispatcher.DispatchAsync([unknownAction], autopilotEnabled: true);

        // Assert
        results.ShouldHaveSingleItem();
        results[0].Success.ShouldBeFalse();
    }

    // ── DispatchAsync_HandlerThrows_ReturnsFailureResultWithMessage ───────────

    [Fact]
    public async Task DispatchAsync_HandlerThrows_ReturnsFailureResultWithMessage()
    {
        // Arrange
        const string ExceptionMessage = "Database unavailable.";
        var handlerMock = new Mock<IAiActionHandler<GiveItemAction>>();
        handlerMock.Setup(h => h.HandleAsync(It.IsAny<GiveItemAction>(), It.IsAny<CancellationToken>()))
                   .ThrowsAsync(new InvalidOperationException(ExceptionMessage));

        var sp = new ServiceCollection()
            .AddSingleton(handlerMock.Object)
            .BuildServiceProvider();

        var dispatcher = BuildDispatcher(sp);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        var results = await dispatcher.DispatchAsync([action], autopilotEnabled: true);

        // Assert
        results.ShouldHaveSingleItem();
        results[0].Success.ShouldBeFalse();
        results[0].ErrorMessage.ShouldContain(ExceptionMessage);
    }

    // ── DispatchAsync_NullAction_ThrowsArgumentNullException ─────────────────

    [Fact]
    public async Task DispatchAsync_NullAction_ThrowsArgumentNullException()
    {
        // Arrange
        var sp = new ServiceCollection().BuildServiceProvider();
        var dispatcher = BuildDispatcher(sp);

        // Act & Assert
        await Should.ThrowAsync<ArgumentNullException>(
            () => dispatcher.DispatchAsync(null!, autopilotEnabled: true));
    }

    // ── DispatchAsync_GiveItemAction_ReturnsSuccessResult ─────────────────────

    [Fact]
    public async Task DispatchAsync_GiveItemAction_ReturnsSuccessResult()
    {
        // Arrange
        var handlerMock = new Mock<IAiActionHandler<GiveItemAction>>();
        handlerMock.Setup(h => h.HandleAsync(It.IsAny<GiveItemAction>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(AiActionResult.Succeeded());

        var sp = new ServiceCollection()
            .AddSingleton(handlerMock.Object)
            .BuildServiceProvider();

        var dispatcher = BuildDispatcher(sp);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        var results = await dispatcher.DispatchAsync([action], autopilotEnabled: true);

        // Assert
        results.ShouldHaveSingleItem();
        results[0].Success.ShouldBeTrue();
    }

    // ── DispatchAsync_AutopilotEnabled_BypassesApprovalGate ──────────────────

    [Fact]
    public async Task DispatchAsync_AutopilotEnabled_BypassesApprovalGate()
    {
        // Arrange — autopilot on means handlers execute immediately without approval
        var handlerMock = new Mock<IAiActionHandler<GiveItemAction>>();
        handlerMock.Setup(h => h.HandleAsync(It.IsAny<GiveItemAction>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(AiActionResult.Succeeded());

        var sp = new ServiceCollection()
            .AddSingleton(handlerMock.Object)
            .BuildServiceProvider();

        var dispatcher = BuildDispatcher(sp);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        var results = await dispatcher.DispatchAsync([action], autopilotEnabled: true);

        // Assert — handler was invoked (not gated behind approval)
        results[0].RequiresApproval.ShouldBeFalse();
        handlerMock.Verify(h => h.HandleAsync(It.IsAny<GiveItemAction>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── DispatchAsync_AutopilotDisabled_RequiresApproval ─────────────────────

    [Fact]
    public async Task DispatchAsync_AutopilotDisabled_RequiresApproval()
    {
        // Arrange — autopilot off means no handler executes until Human DM approves
        var handlerMock = new Mock<IAiActionHandler<GiveItemAction>>();

        var sp = new ServiceCollection()
            .AddSingleton(handlerMock.Object)
            .BuildServiceProvider();

        var dispatcher = BuildDispatcher(sp);
        var action = new GiveItemAction(SamplePlayerId, SampleItemId, DefaultQuantity);

        // Act
        var results = await dispatcher.DispatchAsync([action], autopilotEnabled: false);

        // Assert — handler must NOT be invoked; result indicates approval is pending
        results[0].RequiresApproval.ShouldBeTrue();
        handlerMock.Verify(h => h.HandleAsync(It.IsAny<GiveItemAction>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
