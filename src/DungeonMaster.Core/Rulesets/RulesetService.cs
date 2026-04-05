using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Core.Rulesets;

/// <summary>Ruleset management service implementation.</summary>
public sealed class RulesetService : IRulesetService
{
    private readonly IRepository<Ruleset> _rulesetRepository;
    private readonly IRepository<CustomRule>? _customRuleRepository;

    /// <summary>Initializes a new instance of the <see cref="RulesetService"/> class.</summary>
    /// <param name="rulesetRepository">Ruleset repository.</param>
    /// <param name="customRuleRepository">Custom rule repository.</param>
    public RulesetService(
        IRepository<Ruleset> rulesetRepository,
        IRepository<CustomRule>? customRuleRepository = null)
    {
        _rulesetRepository = rulesetRepository;
        _customRuleRepository = customRuleRepository;
    }

    /// <inheritdoc/>
    public async Task<RulesetDto> CreateRulesetAsync(CreateRulesetCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var normalizedName = command.Name?.Trim() ?? string.Empty;
        var existing = await _rulesetRepository.GetByNameAsync(normalizedName, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Ruleset '{normalizedName}' already exists.");
        }

        var ruleset = new Ruleset
        {
            Name = normalizedName,
            Description = command.Description,
            IsDefault = false,
        };

        var created = await _rulesetRepository.AddAsync(ruleset, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<RulesetDto?> GetRulesetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ruleset = await _rulesetRepository.GetByIdAsync(id, cancellationToken);
        return ruleset is null ? null : MapToDto(ruleset);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<RulesetDto>> GetAllRulesetsAsync(CancellationToken cancellationToken = default)
    {
        var rulesets = await _rulesetRepository.GetAllAsync(cancellationToken);
        return rulesets.Select(MapToDto).ToList();
    }

    /// <inheritdoc/>
    public async Task<CustomRuleDto?> AddCustomRuleAsync(AddCustomRuleCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var ruleset = await _rulesetRepository.GetByIdAsync(command.RulesetId, cancellationToken);
        if (ruleset is null)
        {
            return null;
        }

        var rule = new CustomRule
        {
            Name = command.Name,
            Description = command.Description,
            RuleText = command.RuleText,
            Priority = command.Priority,
            RulesetId = command.RulesetId,
        };

        ruleset.CustomRules ??= new List<CustomRule>();
        ruleset.CustomRules.Add(rule);

        await _rulesetRepository.UpdateAsync(ruleset, cancellationToken);
        return MapToDto(rule);
    }

    /// <inheritdoc/>
    public async Task<CustomRuleDto?> UpdateCustomRuleAsync(UpdateCustomRuleCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var ruleset = await _rulesetRepository.GetByIdAsync(command.RulesetId, cancellationToken);
        if (ruleset is null)
        {
            return null;
        }

        var rule = ruleset.CustomRules?.FirstOrDefault(r => r.Id == command.Id);
        if (rule is null && _customRuleRepository is not null)
        {
            rule = await _customRuleRepository.GetByIdAsync(command.Id, cancellationToken);
        }

        if (rule is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(command.Name))
        {
            rule.Name = command.Name;
        }

        if (command.Description is not null)
        {
            rule.Description = command.Description;
        }

        if (command.RuleText is not null)
        {
            rule.RuleText = command.RuleText;
        }

        if (command.Priority.HasValue)
        {
            rule.Priority = command.Priority.Value;
        }

        await _rulesetRepository.UpdateAsync(ruleset, cancellationToken);
        return MapToDto(rule);
    }

    /// <inheritdoc/>
    public async Task DeleteCustomRuleAsync(Guid rulesetId, Guid ruleId, CancellationToken cancellationToken = default)
    {
        var ruleset = await _rulesetRepository.GetByIdAsync(rulesetId, cancellationToken);
        if (ruleset is null)
        {
            return;
        }

        var rule = ruleset.CustomRules?.FirstOrDefault(r => r.Id == ruleId);
        if (rule is null)
        {
            return;
        }

        if (ruleset.CustomRules is null)
        {
            return;
        }

        ruleset.CustomRules.Remove(rule);
        await _rulesetRepository.UpdateAsync(ruleset, cancellationToken);
    }

    private static RulesetDto MapToDto(Ruleset ruleset) =>
        new()
        {
            Id = ruleset.Id,
            Name = ruleset.Name,
            Description = ruleset.Description,
            IsDefault = ruleset.IsDefault,
            RuleCount = ruleset.Rules?.Count ?? 0,
            CustomRuleCount = ruleset.CustomRules?.Count ?? 0,
        };

    private static CustomRuleDto MapToDto(CustomRule rule) =>
        new()
        {
            Id = rule.Id,
            RulesetId = rule.RulesetId,
            Name = rule.Name,
            Description = rule.Description,
            RuleText = rule.RuleText,
            Priority = rule.Priority,
        };
}
