using DungeonMaster.Core.Entities;
using DungeonMaster.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DungeonMaster.Infrastructure.Data;

/// <summary>EF Core DbContext for the DungeonMaster application.</summary>
public class DungeonMasterDbContext : DbContext
{
    /// <summary>Initializes a new instance of the <see cref="DungeonMasterDbContext"/> class.</summary>
    /// <param name="options">The DbContext options.</param>
    public DungeonMasterDbContext(DbContextOptions<DungeonMasterDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets the character classes DbSet.</summary>
    public DbSet<CharacterClass> CharacterClasses => Set<CharacterClass>();

    /// <summary>Gets the character races DbSet.</summary>
    public DbSet<CharacterRace> CharacterRaces => Set<CharacterRace>();

    /// <summary>Gets the narrative logs DbSet.</summary>
    public DbSet<NarrativeLog> NarrativeLogs => Set<NarrativeLog>();

    /// <inheritdoc/>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
            }

            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new CharacterClassConfiguration());
        modelBuilder.ApplyConfiguration(new CharacterRaceConfiguration());
        modelBuilder.ApplyConfiguration(new NarrativeLogConfiguration());
    }
}
