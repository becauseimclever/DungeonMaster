using DungeonMaster.Core.Actions;
using Shouldly;

namespace DungeonMaster.Core.Tests.Actions;

/// <summary>
/// Tests for the AiActionResult value object — verifies success/failure semantics and payload support.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class AiActionResultTests
{
    private const string SampleErrorMessage = "Character not found in campaign.";
    private const string SamplePayload = "Item awarded: Sword of Flames";

    // ── AiActionResult_Success_IsSuccessTrue ──────────────────────────────────

    [Fact]
    public void AiActionResult_Success_IsSuccessTrue()
    {
        // Arrange / Act
        var result = AiActionResult.Succeeded();

        // Assert
        result.Success.ShouldBeTrue();
    }

    // ── AiActionResult_Failure_IsSuccessFalse ─────────────────────────────────

    [Fact]
    public void AiActionResult_Failure_IsSuccessFalse()
    {
        // Arrange / Act
        var result = AiActionResult.Failed(SampleErrorMessage);

        // Assert
        result.Success.ShouldBeFalse();
    }

    // ── AiActionResult_Failure_ContainsErrorMessage ───────────────────────────

    [Fact]
    public void AiActionResult_Failure_ContainsErrorMessage()
    {
        // Arrange / Act
        var result = AiActionResult.Failed(SampleErrorMessage);

        // Assert
        result.ErrorMessage.ShouldBe(SampleErrorMessage);
    }

    // ── AiActionResult_Success_CanContainPayload ──────────────────────────────

    [Fact]
    public void AiActionResult_Success_CanContainPayload()
    {
        // Arrange / Act
        var result = AiActionResult.Succeeded(SamplePayload);

        // Assert
        result.Success.ShouldBeTrue();
        result.Payload.ShouldBe(SamplePayload);
    }
}
