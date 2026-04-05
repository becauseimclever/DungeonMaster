using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace DungeonMaster.Core.Dice;

/// <summary>Rolls dice using cryptographically secure randomness.</summary>
public sealed class DiceService : IDiceService
{
    private static readonly Regex ExpressionRegex =
        new(@"^(\d+)?d(\d+)([+-]\d+)?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <inheritdoc />
    public Task<DiceRoll> RollAsync(
        DiceExpression expression,
        string rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default)
    {
        var roll = RollInternal(expression, rolledBy, campaignId);
        return Task.FromResult(roll);
    }

    /// <inheritdoc />
    public Result<DiceExpression, string> ParseExpression(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return Result<DiceExpression, string>.Failure("Expression is required.");
        }

        var trimmed = expression.Trim();
        var match = ExpressionRegex.Match(trimmed);
        if (!match.Success)
        {
            return Result<DiceExpression, string>.Failure("Invalid dice expression.");
        }

        var countValue = match.Groups[1].Value;
        var dieValue = match.Groups[2].Value;
        var modifierValue = match.Groups[3].Value;

        var diceCount = 1;
        if (!string.IsNullOrWhiteSpace(countValue) && !int.TryParse(countValue, out diceCount))
        {
            return Result<DiceExpression, string>.Failure("Invalid dice count.");
        }

        if (diceCount < 1)
        {
            return Result<DiceExpression, string>.Failure("Dice count must be at least 1.");
        }

        if (!int.TryParse(dieValue, out var dieFaces))
        {
            return Result<DiceExpression, string>.Failure("Invalid die type.");
        }

        if (!Enum.IsDefined(typeof(DieType), dieFaces))
        {
            return Result<DiceExpression, string>.Failure("Unknown die type.");
        }

        var modifier = 0;
        if (!string.IsNullOrWhiteSpace(modifierValue) && !int.TryParse(modifierValue, out modifier))
        {
            return Result<DiceExpression, string>.Failure("Invalid modifier.");
        }

        var parsedExpression = new DiceExpression(diceCount, (DieType)dieFaces, modifier, RollMode.Normal);
        return Result<DiceExpression, string>.Success(parsedExpression);
    }

    /// <inheritdoc />
    public Task<DiceRoll> RollAdvantageAsync(
        string rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default) =>
        RollAsync(new DiceExpression(2, DieType.D20, 0, RollMode.Advantage), rolledBy, campaignId, cancellationToken);

    /// <inheritdoc />
    public Task<DiceRoll> RollDisadvantageAsync(
        string rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default) =>
        RollAsync(new DiceExpression(2, DieType.D20, 0, RollMode.Disadvantage), rolledBy, campaignId, cancellationToken);

    /// <inheritdoc />
    public Task<DiceRollResult> ParseAndRollAsync(
        string expression,
        Guid rolledBy,
        Guid campaignId,
        CancellationToken cancellationToken = default)
    {
        var parseResult = ParseExpression(expression);
        if (!parseResult.IsOk)
        {
            throw new DiceExpressionParseException($"Cannot parse expression: '{expression}'.");
        }

        var roll = RollInternal(parseResult.Value, rolledBy.ToString(), campaignId);
        var result = new DiceRollResult(
            roll.Expression,
            roll.IndividualResults,
            roll.Total,
            roll.EffectiveTotal,
            roll.RolledAtUtc);

        return Task.FromResult(result);
    }

    private static DiceRoll RollInternal(DiceExpression expression, string rolledBy, Guid campaignId)
    {
        var results = RollResults(expression);
        var total = expression.RollMode switch
        {
            RollMode.Advantage => results.Max(),
            RollMode.Disadvantage => results.Min(),
            _ => results.Sum(),
        };

        return new DiceRoll
        {
            Expression = expression,
            IndividualResults = results,
            Total = total,
            Modifier = expression.Modifier,
            RollMode = expression.RollMode,
            RolledAtUtc = DateTime.UtcNow,
            RolledBy = rolledBy,
            CampaignId = campaignId,
            OriginalTotal = total,
        };
    }

    private static IReadOnlyList<int> RollResults(DiceExpression expression)
    {
        var diceCount = expression.RollMode == RollMode.Normal
            ? Math.Max(1, expression.DiceCount)
            : Math.Max(2, expression.DiceCount);

        var results = new List<int>(diceCount);
        for (var i = 0; i < diceCount; i++)
        {
            results.Add(RollSingle(expression.DieType));
        }

        return results;
    }

    private static int RollSingle(DieType dieType) =>
        RandomNumberGenerator.GetInt32(1, (int)dieType + 1);
}
