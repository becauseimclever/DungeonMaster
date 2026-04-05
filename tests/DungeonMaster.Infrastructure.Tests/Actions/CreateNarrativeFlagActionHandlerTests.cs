using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Actions;
using Moq;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Actions;

/// <summary>
/// Unit tests for CreateNarrativeFlagActionHandler — verifies flag creation, upsert behaviour,
/// and campaign scope enforcement.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class CreateNarrativeFlagActionHandlerTests
{
    private const string FlagName = "boss_chamber_unlocked";
    private const bool FlagValue = true;

    private static readonly Guid SampleCampaignId = new("e1000000-0000-0000-0000-000000000001");

    // ── HandleAsync_NewFlag_CreatesFlagRecord ─────────────────────────────────
    [Fact]
    public async Task HandleAsync_NewFlag_CreatesFlagRecord()
    {
        // Arrange
        var flagRepo = new Mock<IRepository<NarrativeFlag>>();

        flagRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        flagRepo.Setup(r => r.AddAsync(It.IsAny<NarrativeFlag>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((NarrativeFlag f, CancellationToken _) => f);

        var handler = new CreateNarrativeFlagActionHandler(flagRepo.Object);
        var action = new CreateNarrativeFlagAction(SampleCampaignId, FlagName, FlagValue);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeTrue();
        flagRepo.Verify(
            r => r.AddAsync(
                It.Is<NarrativeFlag>(f => f.FlagName == FlagName && f.Value == FlagValue),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ── HandleAsync_ExistingFlag_UpdatesFlagValue ─────────────────────────────
    [Fact]
    public async Task HandleAsync_ExistingFlag_UpdatesFlagValue()
    {
        // Arrange
        var existingFlag = new NarrativeFlag
        {
            CampaignId = SampleCampaignId,
            FlagName = FlagName,
            Value = false,
        };

        var flagRepo = new Mock<IRepository<NarrativeFlag>>();

        flagRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([existingFlag]);
        flagRepo.Setup(r => r.UpdateAsync(It.IsAny<NarrativeFlag>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((NarrativeFlag f, CancellationToken _) => f);

        var handler = new CreateNarrativeFlagActionHandler(flagRepo.Object);
        var action = new CreateNarrativeFlagAction(SampleCampaignId, FlagName, Value: true);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert — handler must update, not insert, when flag already exists
        result.Success.ShouldBeTrue();
        flagRepo.Verify(
            r => r.UpdateAsync(
                It.Is<NarrativeFlag>(f => f.FlagName == FlagName && f.Value),
                It.IsAny<CancellationToken>()),
            Times.Once);
        flagRepo.Verify(
            r => r.AddAsync(It.IsAny<NarrativeFlag>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // ── HandleAsync_FlagIsCampaignScoped_NotGlobal ────────────────────────────
    [Fact]
    public async Task HandleAsync_FlagIsCampaignScoped_NotGlobal()
    {
        // Arrange
        NarrativeFlag? capturedFlag = null;

        var flagRepo = new Mock<IRepository<NarrativeFlag>>();

        flagRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        flagRepo.Setup(r => r.AddAsync(It.IsAny<NarrativeFlag>(), It.IsAny<CancellationToken>()))
            .Callback<NarrativeFlag, CancellationToken>((f, _) => capturedFlag = f)
            .ReturnsAsync((NarrativeFlag f, CancellationToken _) => f);

        var handler = new CreateNarrativeFlagActionHandler(flagRepo.Object);
        var action = new CreateNarrativeFlagAction(SampleCampaignId, FlagName, FlagValue);

        // Act
        await handler.HandleAsync(action);

        // Assert — the flag must be tied to the campaign, not a global scope
        capturedFlag.ShouldNotBeNull();
        capturedFlag!.CampaignId.ShouldBe(SampleCampaignId);
    }
}
