using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Actions;
using Moq;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Actions;

/// <summary>
/// Unit tests for AwardExperienceActionHandler — verifies XP accumulation via
/// CharacterStatOverride, and failure when a character cannot be found.
/// All types referenced here do not yet exist; compile failure is expected and intentional.
/// </summary>
public sealed class AwardExperienceActionHandlerTests
{
    private static readonly Guid SamplePlayerId    = new("d1000000-0000-0000-0000-000000000001");
    private static readonly Guid SampleCharacterId = new("d1000000-0000-0000-0000-000000000002");
    private const int AwardedXp   = 50;
    private const int ExistingXp  = 200;
    private const int AccumulatedXp = ExistingXp + AwardedXp;
    private const string XpStatName = "ExperiencePoints";

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static CharacterSheet BuildCharacterSheet() =>
        new() { Id = SampleCharacterId, PlayerId = SamplePlayerId };

    // ── HandleAsync_ValidAction_CreatesCharacterStatOverride ─────────────────

    [Fact]
    public async Task HandleAsync_ValidAction_CreatesCharacterStatOverride()
    {
        // Arrange
        var statOverrideRepo = new Mock<IRepository<CharacterStatOverride>>();
        var characterRepo    = new Mock<IRepository<CharacterSheet>>();

        characterRepo.Setup(r => r.GetByIdAsync(SamplePlayerId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(BuildCharacterSheet());
        statOverrideRepo.Setup(r => r.AddAsync(It.IsAny<CharacterStatOverride>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync((CharacterStatOverride s, CancellationToken _) => s);

        var handler = new AwardExperienceActionHandler(statOverrideRepo.Object, characterRepo.Object);
        var action  = new AwardExperienceAction(PlayerIds: [SamplePlayerId], Amount: AwardedXp);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeTrue();
        statOverrideRepo.Verify(r => r.AddAsync(
            It.Is<CharacterStatOverride>(s => s.StatName == XpStatName),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── HandleAsync_ExistingXp_AccumulatesCorrectly ───────────────────────────

    [Fact]
    public async Task HandleAsync_ExistingXp_AccumulatesCorrectly()
    {
        // Arrange
        CharacterStatOverride? capturedOverride = null;

        var statOverrideRepo = new Mock<IRepository<CharacterStatOverride>>();
        var characterRepo    = new Mock<IRepository<CharacterSheet>>();

        var existingOverride = new CharacterStatOverride
        {
            CharacterSheetId = SampleCharacterId,
            StatName         = XpStatName,
            Delta            = ExistingXp,
        };

        characterRepo.Setup(r => r.GetByIdAsync(SamplePlayerId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(BuildCharacterSheet());

        // Existing XP override is already on the character
        statOverrideRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                        .ReturnsAsync([existingOverride]);

        statOverrideRepo.Setup(r => r.AddAsync(It.IsAny<CharacterStatOverride>(), It.IsAny<CancellationToken>()))
                        .Callback<CharacterStatOverride, CancellationToken>((s, _) => capturedOverride = s)
                        .ReturnsAsync((CharacterStatOverride s, CancellationToken _) => s);

        var handler = new AwardExperienceActionHandler(statOverrideRepo.Object, characterRepo.Object);
        var action  = new AwardExperienceAction(PlayerIds: [SamplePlayerId], Amount: AwardedXp);

        // Act
        await handler.HandleAsync(action);

        // Assert — new override must carry only the delta, not the accumulated total
        capturedOverride.ShouldNotBeNull();
        capturedOverride!.Delta.ShouldBe(AwardedXp);
    }

    // ── HandleAsync_CharacterNotFound_ReturnsFailure ──────────────────────────

    [Fact]
    public async Task HandleAsync_CharacterNotFound_ReturnsFailure()
    {
        // Arrange
        var statOverrideRepo = new Mock<IRepository<CharacterStatOverride>>();
        var characterRepo    = new Mock<IRepository<CharacterSheet>>();

        characterRepo.Setup(r => r.GetByIdAsync(SamplePlayerId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync((CharacterSheet?)null);

        var handler = new AwardExperienceActionHandler(statOverrideRepo.Object, characterRepo.Object);
        var action  = new AwardExperienceAction(PlayerIds: [SamplePlayerId], Amount: AwardedXp);

        // Act
        var result = await handler.HandleAsync(action);

        // Assert
        result.Success.ShouldBeFalse();
        result.ErrorMessage.ShouldNotBeNullOrWhiteSpace();
        statOverrideRepo.Verify(r => r.AddAsync(It.IsAny<CharacterStatOverride>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
