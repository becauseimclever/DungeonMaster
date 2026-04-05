namespace DungeonMaster.Core.Dice;

/// <summary>Provides dice roll services.</summary>
public interface IDiceService
{
    /// <summary>Rolls dice according to a parsed expression.</summary>
    /// <param name="expression">The dice expression.</param>
    /// <param name="rolledBy">The identity of who rolled.</param>
    /// <param name="campaignId">The campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dice roll result.</returns>
    Task<DiceRoll> RollAsync(
        DiceExpression expression,
        string rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default);

    /// <summary>Parses a dice expression string.</summary>
    /// <param name="expression">The expression to parse.</param>
    /// <returns>The parsed expression or an error.</returns>
    Result<DiceExpression, string> ParseExpression(string expression);

    /// <summary>Rolls a d20 with advantage.</summary>
    /// <param name="rolledBy">The identity of who rolled.</param>
    /// <param name="campaignId">The campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dice roll result.</returns>
    Task<DiceRoll> RollAdvantageAsync(
        string rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default);

    /// <summary>Rolls a d20 with disadvantage.</summary>
    /// <param name="rolledBy">The identity of who rolled.</param>
    /// <param name="campaignId">The campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dice roll result.</returns>
    Task<DiceRoll> RollDisadvantageAsync(
        string rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default);

    /// <summary>Parses a dice expression and rolls it.</summary>
    /// <param name="expression">The expression string to parse.</param>
    /// <param name="rolledBy">The identity of who rolled.</param>
    /// <param name="campaignId">The campaign identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dice roll result.</returns>
    Task<DiceRollResult> ParseAndRollAsync(
        string expression,
        Guid rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default);
}
