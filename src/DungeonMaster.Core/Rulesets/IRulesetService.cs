namespace DungeonMaster.Core.Rulesets;

/// <summary>Provides ruleset management operations.</summary>
public interface IRulesetService
{
    /// <summary>Creates a new ruleset.</summary>
    /// <param name="command">The creation command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created ruleset.</returns>
    Task<RulesetDto> CreateRulesetAsync(CreateRulesetCommand command, CancellationToken cancellationToken = default);

    /// <summary>Gets a ruleset by its identifier.</summary>
    /// <param name="id">Ruleset identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ruleset or <c>null</c> if not found.</returns>
    Task<RulesetDto?> GetRulesetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Gets all rulesets.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of rulesets.</returns>
    Task<IReadOnlyList<RulesetDto>> GetAllRulesetsAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds a custom rule to a ruleset.</summary>
    /// <param name="command">The custom rule command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created custom rule.</returns>
    Task<CustomRuleDto?> AddCustomRuleAsync(AddCustomRuleCommand command, CancellationToken cancellationToken = default);

    /// <summary>Updates a custom rule.</summary>
    /// <param name="command">The update command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated custom rule.</returns>
    Task<CustomRuleDto?> UpdateCustomRuleAsync(UpdateCustomRuleCommand command, CancellationToken cancellationToken = default);

    /// <summary>Deletes a custom rule.</summary>
    /// <param name="rulesetId">The ruleset identifier.</param>
    /// <param name="ruleId">The custom rule identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task DeleteCustomRuleAsync(Guid rulesetId, Guid ruleId, CancellationToken cancellationToken = default);
}
