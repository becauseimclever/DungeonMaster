using DungeonMaster.Core.Dice;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Core.Encounters;

/// <summary>Encounter management service implementation.</summary>
public sealed class EncounterService : IEncounterService
{
    private readonly IRepository<Encounter> _encounterRepository;
    private readonly IRepository<Enemy> _enemyRepository;
    private readonly IRepository<Campaign> _campaignRepository;
    private readonly IRepository<LootEntry> _lootEntryRepository;
    private readonly IDiceService _diceService;

    /// <summary>Initializes a new instance of the <see cref="EncounterService"/> class.</summary>
    /// <param name="encounterRepository">Encounter repository.</param>
    /// <param name="enemyRepository">Enemy repository.</param>
    /// <param name="campaignRepository">Campaign repository.</param>
    /// <param name="lootEntryRepository">Loot entry repository.</param>
    /// <param name="diceService">Dice service.</param>
    public EncounterService(
        IRepository<Encounter> encounterRepository,
        IRepository<Enemy> enemyRepository,
        IRepository<Campaign> campaignRepository,
        IRepository<LootEntry> lootEntryRepository,
        IDiceService diceService)
    {
        _encounterRepository = encounterRepository;
        _enemyRepository = enemyRepository;
        _campaignRepository = campaignRepository;
        _lootEntryRepository = lootEntryRepository;
        _diceService = diceService;
    }

    /// <inheritdoc/>
    public async Task<Encounter> StartEncounterAsync(
        Guid campaignId,
        IReadOnlyList<Guid> enemyIds,
        CancellationToken cancellationToken = default)
    {
        var campaign = await _campaignRepository.GetByIdAsync(campaignId, cancellationToken);
        if (campaign is null)
        {
            throw new DomainException("Campaign not found.");
        }

        var encounterEnemies = new List<EncounterEnemy>();
        foreach (var enemyId in enemyIds)
        {
            var enemy = await _enemyRepository.GetByIdAsync(enemyId, cancellationToken);
            if (enemy is null)
            {
                throw new DomainException("Enemy not found.");
            }

            encounterEnemies.Add(new EncounterEnemy
            {
                EnemyId = enemyId,
                CurrentHitPoints = Math.Max(1, enemy.MaxHitPoints),
                IsDefeated = false,
            });
        }

        var encounter = new Encounter
        {
            CampaignId = campaignId,
            Status = EncounterStatus.Active,
            StartedAt = DateTime.UtcNow,
            Enemies = encounterEnemies,
        };

        return await _encounterRepository.AddAsync(encounter, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Encounter?> GetActiveEncounterAsync(Guid campaignId, CancellationToken cancellationToken = default) =>
        await _encounterRepository.FindAsync(
            encounter => encounter.CampaignId == campaignId && encounter.Status == EncounterStatus.Active,
            cancellationToken);

    /// <inheritdoc/>
    public async Task DefeatEnemyAsync(Guid encounterId, Guid enemyId, CancellationToken cancellationToken = default)
    {
        var encounter = await _encounterRepository.FindAsync(
            candidate => candidate.Id == encounterId,
            cancellationToken);
        if (encounter is null)
        {
            return;
        }

        var enemy = encounter.Enemies.FirstOrDefault(e => e.EnemyId == enemyId);
        if (enemy is null)
        {
            return;
        }

        enemy.IsDefeated = true;
        enemy.CurrentHitPoints = 0;
        await _encounterRepository.UpdateAsync(encounter, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task EndEncounterAsync(Guid encounterId, CancellationToken cancellationToken = default)
    {
        var encounter = await _encounterRepository.GetByIdAsync(encounterId, cancellationToken);
        if (encounter is null)
        {
            return;
        }

        encounter.Status = EncounterStatus.Completed;
        encounter.EndedAt = DateTime.UtcNow;
        await _encounterRepository.UpdateAsync(encounter, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<LootResult>> RollLootAsync(
        Guid encounterId,
        CancellationToken cancellationToken = default)
    {
        var encounter = await _encounterRepository.GetByIdAsync(encounterId, cancellationToken);
        if (encounter is null)
        {
            return Array.Empty<LootResult>();
        }

        if (_lootEntryRepository is null)
        {
            return Array.Empty<LootResult>();
        }

        var results = new List<LootResult>();
        var defeatedEnemies = encounter.Enemies?.Where(e => e.IsDefeated).ToList()
            ?? new List<EncounterEnemy>();

        foreach (var encounterEnemy in defeatedEnemies)
        {
            var enemy = await _enemyRepository.GetByIdAsync(encounterEnemy.EnemyId, cancellationToken);
            if (enemy?.LootTable?.Entries is null)
            {
                continue;
            }

            foreach (var entry in enemy.LootTable.Entries)
            {
                var roll = await _diceService.ParseAndRollAsync(
                    "1d100",
                    encounterEnemy.EnemyId,
                    encounter.CampaignId,
                    cancellationToken);

                var threshold = entry.DropChance * 100m;
                if (roll.Total > threshold)
                {
                    continue;
                }

                var quantity = ResolveQuantity(entry);
                results.Add(new LootResult(entry.ItemId, string.Empty, quantity));
            }
        }

        return results;
    }

    private static int ResolveQuantity(LootEntry entry)
    {
        var min = entry.MinQuantity < 1 ? 1 : entry.MinQuantity;
        var max = entry.MaxQuantity < min ? min : entry.MaxQuantity;
        return min == max ? min : Random.Shared.Next(min, max + 1);
    }
}
