using DungeonMaster.Core.Actions;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Infrastructure.Actions;

/// <summary>Handles CreateNarrativeFlagAction with upsert semantics.</summary>
public sealed class CreateNarrativeFlagActionHandler : IAiActionHandler<CreateNarrativeFlagAction>
{
    private readonly IRepository<NarrativeFlag> _flagRepository;

    /// <summary>Initializes a new instance of the <see cref="CreateNarrativeFlagActionHandler"/> class.</summary>
    /// <param name="flagRepository">Flag repository.</param>
    public CreateNarrativeFlagActionHandler(IRepository<NarrativeFlag> flagRepository)
    {
        _flagRepository = flagRepository;
    }

    /// <inheritdoc />
    public async Task<AiActionResult> HandleAsync(CreateNarrativeFlagAction action, CancellationToken cancellationToken = default)
    {
        var allFlags = await _flagRepository.GetAllAsync(cancellationToken);
        var existingFlag = allFlags.FirstOrDefault(f =>
            f.CampaignId == action.CampaignId && f.FlagName == action.FlagName);

        if (existingFlag is not null)
        {
            existingFlag.Value = action.Value;
            existingFlag.SetAtUtc = DateTime.UtcNow;
            await _flagRepository.UpdateAsync(existingFlag, cancellationToken);
            return AiActionResult.Succeeded($"Updated flag '{action.FlagName}' to {action.Value}.");
        }

        var newFlag = new NarrativeFlag
        {
            Id = Guid.NewGuid(),
            CampaignId = action.CampaignId,
            FlagName = action.FlagName,
            Value = action.Value,
            SetAtUtc = DateTime.UtcNow,
        };

        await _flagRepository.AddAsync(newFlag, cancellationToken);
        return AiActionResult.Succeeded($"Created flag '{action.FlagName}' with value {action.Value}.");
    }
}
