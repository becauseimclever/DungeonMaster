using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Infrastructure.Actions;

/// <summary>Handles AwardExperienceAction by creating stat overrides.</summary>
public sealed class AwardExperienceActionHandler : IAiActionHandler<AwardExperienceAction>
{
    private const string XpStatName = "ExperiencePoints";
    private readonly IRepository<CharacterStatOverride> _statOverrideRepository;
    private readonly IRepository<CharacterSheet> _characterRepository;

    /// <summary>Initializes a new instance of the <see cref="AwardExperienceActionHandler"/> class.</summary>
    /// <param name="statOverrideRepository">Stat override repository.</param>
    /// <param name="characterRepository">Character repository.</param>
    public AwardExperienceActionHandler(
        IRepository<CharacterStatOverride> statOverrideRepository,
        IRepository<CharacterSheet> characterRepository)
    {
        _statOverrideRepository = statOverrideRepository;
        _characterRepository = characterRepository;
    }

    /// <inheritdoc />
    public async Task<AiActionResult> HandleAsync(AwardExperienceAction action, CancellationToken cancellationToken = default)
    {
        foreach (var playerId in action.PlayerIds)
        {
            var character = await _characterRepository.GetByIdAsync(playerId, cancellationToken);
            if (character is null)
            {
                return AiActionResult.Failed($"Character with ID '{playerId}' not found.");
            }

            var statOverride = new CharacterStatOverride
            {
                Id = Guid.NewGuid(),
                CharacterSheetId = character.Id,
                StatName = XpStatName,
                Delta = action.Amount,
                LastModifiedAtUtc = DateTime.UtcNow,
            };

            await _statOverrideRepository.AddAsync(statOverride, cancellationToken);
        }

        return AiActionResult.Succeeded($"Awarded {action.Amount} XP to {action.PlayerIds.Count} player(s).");
    }
}
