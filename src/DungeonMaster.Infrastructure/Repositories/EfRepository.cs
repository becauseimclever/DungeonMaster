using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DungeonMaster.Infrastructure.Repositories;

/// <summary>Generic EF Core repository implementation.</summary>
/// <typeparam name="T">The entity type, must derive from <see cref="BaseEntity"/>.</typeparam>
public class EfRepository<T> : IRepository<T>
    where T : BaseEntity
{
    private readonly DungeonMasterDbContext _context;

    /// <summary>Initializes a new instance of the <see cref="EfRepository{T}"/> class.</summary>
    /// <param name="context">The database context.</param>
    public EfRepository(DungeonMasterDbContext context) => _context = context;

    /// <inheritdoc/>
    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Set<T>().FindAsync([id], cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Set<T>().ToListAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task<T?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        => await _context.Set<T>()
            .FirstOrDefaultAsync(entity => EF.Property<string>(entity, "Name") == name, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<T>> GetByTypeAsync(string type, CancellationToken cancellationToken = default)
    {
        var itemTypeProperty = typeof(T).GetProperty("ItemType");
        if (itemTypeProperty is not null)
        {
            return await _context.Set<T>()
                .Where(entity => EF.Property<string>(entity, "ItemType") == type)
                .ToListAsync(cancellationToken);
        }

        var entities = await _context.Set<T>().ToListAsync(cancellationToken);
        return entities
            .Where(entity => string.Equals(entity.GetType().Name, type, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <inheritdoc/>
    public async Task<T?> GetByChannelAsync(
        ulong guildId,
        ulong channelId,
        CancellationToken cancellationToken = default)
    {
        var entityType = typeof(T);
        var guildProperty = entityType.GetProperty("GuildId");
        var channelProperty = entityType.GetProperty("ChannelId");
        if (guildProperty is null || channelProperty is null)
        {
            throw new NotSupportedException($"GetByChannelAsync is not supported for {entityType.Name}.");
        }

        return await _context.Set<T>()
            .FirstOrDefaultAsync(
                entity => EF.Property<ulong>(entity, "GuildId") == guildId
                    && EF.Property<ulong>(entity, "ChannelId") == channelId,
                cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<T>().AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc/>
    public async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<T>().FindAsync([id], cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException($"{typeof(T).Name} with id {id} was not found.");
        }

        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<T?> FindAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => await _context.Set<T>().FirstOrDefaultAsync(predicate, cancellationToken);

    /// <inheritdoc/>
    public async Task<T?> GetByConditionAsync(
        System.Linq.Expressions.Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await _context.Set<T>().FirstOrDefaultAsync(predicate, cancellationToken);
}
