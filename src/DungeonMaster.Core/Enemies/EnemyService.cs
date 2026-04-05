using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;

namespace DungeonMaster.Core.Enemies;

/// <summary>Enemy management service implementation.</summary>
public sealed class EnemyService : IEnemyService
{
    private readonly IRepository<Enemy> _enemyRepository;
    private readonly IRepository<LootEntry> _lootEntryRepository;

    /// <summary>Initializes a new instance of the <see cref="EnemyService"/> class.</summary>
    /// <param name="enemyRepository">Enemy repository.</param>
    /// <param name="lootEntryRepository">Loot entry repository.</param>
    public EnemyService(IRepository<Enemy> enemyRepository, IRepository<LootEntry> lootEntryRepository)
    {
        _enemyRepository = enemyRepository;
        _lootEntryRepository = lootEntryRepository;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Enemy>> GetEnemiesAsync(CancellationToken cancellationToken = default) =>
        await _enemyRepository.GetAllAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task<Enemy?> GetEnemyAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _enemyRepository.GetByIdAsync(id, cancellationToken);

    /// <inheritdoc/>
    public async Task<Enemy> CreateEnemyAsync(CreateEnemyCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var normalizedName = command.Name?.Trim() ?? string.Empty;
        var existing = await _enemyRepository.GetByNameAsync(normalizedName, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Enemy '{normalizedName}' already exists.");
        }

        var enemy = new Enemy
        {
            Name = normalizedName,
            Description = command.Description,
            ChallengeRating = command.ChallengeRating,
            MaxHitPoints = command.MaxHitPoints,
            ArmorClass = command.ArmorClass,
            Speed = command.Speed,
            CombatStats = command.CombatStats,
            Abilities = command.Abilities.ToList(),
        };

        return await _enemyRepository.AddAsync(enemy, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Enemy> UpdateEnemyAsync(Enemy enemy, CancellationToken cancellationToken = default)
    {
        if (enemy is null)
        {
            throw new ArgumentNullException(nameof(enemy));
        }

        return await _enemyRepository.UpdateAsync(enemy, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteEnemyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _enemyRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return;
        }

        await _enemyRepository.DeleteAsync(id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Enemy?> SetEnemyImageAsync(
        Guid enemyId,
        Guid imageId,
        CancellationToken cancellationToken = default)
    {
        var enemy = await _enemyRepository.GetByIdAsync(enemyId, cancellationToken);
        if (enemy is null)
        {
            return null;
        }

        enemy.ImageId = imageId;
        return await _enemyRepository.UpdateAsync(enemy, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Enemy?> UpdateLootTableAsync(
        Guid enemyId,
        IReadOnlyList<LootEntry> entries,
        CancellationToken cancellationToken = default)
    {
        if (entries is null)
        {
            throw new ArgumentNullException(nameof(entries));
        }

        var enemy = await _enemyRepository.GetByIdAsync(enemyId, cancellationToken);
        if (enemy is null)
        {
            return null;
        }

        var lootTable = enemy.LootTable ?? new LootTable
        {
            Id = Guid.NewGuid(),
            EnemyId = enemyId,
        };

        lootTable.Entries = new List<LootEntry>();
        foreach (var entry in entries)
        {
            var newEntry = new LootEntry
            {
                ItemId = entry.ItemId,
                DropChance = entry.DropChance,
                MinQuantity = entry.MinQuantity,
                MaxQuantity = entry.MaxQuantity,
                LootTableId = lootTable.Id,
            };

            lootTable.Entries.Add(newEntry);
            await _lootEntryRepository.AddAsync(newEntry, cancellationToken);
        }

        enemy.LootTable = lootTable;
        return await _enemyRepository.UpdateAsync(enemy, cancellationToken);
    }
}
