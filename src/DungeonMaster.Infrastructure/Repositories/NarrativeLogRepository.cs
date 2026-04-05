using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Narrative;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DungeonMaster.Infrastructure.Repositories;

/// <summary>EF Core implementation of narrative log repository.</summary>
public sealed class NarrativeLogRepository : INarrativeLogRepository
{
    private readonly DungeonMasterDbContext _context;

    /// <summary>Initializes a new instance of the <see cref="NarrativeLogRepository"/> class.</summary>
    /// <param name="context">The database context.</param>
    public NarrativeLogRepository(DungeonMasterDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<NarrativeLog> CreateAsync(NarrativeLog log, CancellationToken ct = default)
    {
        _context.NarrativeLogs.Add(log);
        await _context.SaveChangesAsync(ct);
        return log;
    }

    /// <inheritdoc/>
    public async Task<NarrativeLog?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.NarrativeLogs.FindAsync([id], ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<NarrativeLog>> GetByCampaignAsync(
        Guid campaignId,
        int page,
        int pageSize,
        NarrativeType? type,
        CancellationToken ct = default)
    {
        var query = _context.NarrativeLogs
            .Where(l => l.CampaignId == campaignId);

        if (type.HasValue)
        {
            query = query.Where(l => l.NarrativeType == type.Value);
        }

        return await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<int> CountByCampaignAsync(Guid campaignId, NarrativeType? type, CancellationToken ct = default)
    {
        var query = _context.NarrativeLogs
            .Where(l => l.CampaignId == campaignId);

        if (type.HasValue)
        {
            query = query.Where(l => l.NarrativeType == type.Value);
        }

        return await query.CountAsync(ct);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(NarrativeLog log, CancellationToken ct = default)
    {
        _context.NarrativeLogs.Update(log);
        await _context.SaveChangesAsync(ct);
    }
}
