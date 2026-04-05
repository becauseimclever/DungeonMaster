using DungeonMaster.Core.AiConfig;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Images;
using DungeonMaster.Core.Locations;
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

    /// <summary>Gets the rulesets DbSet.</summary>
    public DbSet<Ruleset> Rulesets => Set<Ruleset>();

    /// <summary>Gets the rules DbSet.</summary>
    public DbSet<Rule> Rules => Set<Rule>();

    /// <summary>Gets the custom rules DbSet.</summary>
    public DbSet<CustomRule> CustomRules => Set<CustomRule>();

    /// <summary>Gets the items DbSet.</summary>
    public DbSet<Item> Items => Set<Item>();

    /// <summary>Gets the worlds DbSet.</summary>
    public DbSet<World> Worlds => Set<World>();

    /// <summary>Gets the regions DbSet.</summary>
    public DbSet<Region> Regions => Set<Region>();

    /// <summary>Gets the settlements DbSet.</summary>
    public DbSet<Settlement> Settlements => Set<Settlement>();

    /// <summary>Gets the factions DbSet.</summary>
    public DbSet<Faction> Factions => Set<Faction>();

    /// <summary>Gets the lore entries DbSet.</summary>
    public DbSet<Lore> Lores => Set<Lore>();

    /// <summary>Gets the location nodes DbSet.</summary>
    public DbSet<LocationNode> LocationNodes => Set<LocationNode>();

    /// <summary>Gets the location exits DbSet.</summary>
    public DbSet<LocationExit> LocationExits => Set<LocationExit>();

    /// <summary>Gets the campaign locations DbSet.</summary>
    public DbSet<CampaignLocation> CampaignLocations => Set<CampaignLocation>();

    /// <summary>Gets the location discoveries DbSet.</summary>
    public DbSet<LocationDiscovery> LocationDiscoveries => Set<LocationDiscovery>();

    /// <summary>Gets the campaigns DbSet.</summary>
    public DbSet<Campaign> Campaigns => Set<Campaign>();

    /// <summary>Gets the campaign players DbSet.</summary>
    public DbSet<CampaignPlayer> CampaignPlayers => Set<CampaignPlayer>();

    /// <summary>Gets the AI model configurations DbSet.</summary>
    public DbSet<AiModelConfiguration> AiModelConfigurations => Set<AiModelConfiguration>();

    /// <summary>Gets the stored images DbSet.</summary>
    public DbSet<StoredImage> StoredImages => Set<StoredImage>();

    /// <summary>Gets the enemies DbSet.</summary>
    public DbSet<Enemy> Enemies => Set<Enemy>();

    /// <summary>Gets the enemy abilities DbSet.</summary>
    public DbSet<EnemyAbility> EnemyAbilities => Set<EnemyAbility>();

    /// <summary>Gets the loot tables DbSet.</summary>
    public DbSet<LootTable> LootTables => Set<LootTable>();

    /// <summary>Gets the loot entries DbSet.</summary>
    public DbSet<LootEntry> LootEntries => Set<LootEntry>();

    /// <summary>Gets the encounters DbSet.</summary>
    public DbSet<Encounter> Encounters => Set<Encounter>();

    /// <summary>Gets the encounter enemies DbSet.</summary>
    public DbSet<EncounterEnemy> EncounterEnemies => Set<EncounterEnemy>();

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
        modelBuilder.ApplyConfiguration(new CustomRuleConfiguration());
        modelBuilder.ApplyConfiguration(new NarrativeLogConfiguration());
        modelBuilder.ApplyConfiguration(new RuleConfiguration());
        modelBuilder.ApplyConfiguration(new RulesetConfiguration());
        modelBuilder.ApplyConfiguration(new ItemConfiguration());
        modelBuilder.ApplyConfiguration(new WorldConfiguration());
        modelBuilder.ApplyConfiguration(new RegionConfiguration());
        modelBuilder.ApplyConfiguration(new SettlementConfiguration());
        modelBuilder.ApplyConfiguration(new FactionConfiguration());
        modelBuilder.ApplyConfiguration(new LoreConfiguration());
        modelBuilder.ApplyConfiguration(new LocationNodeConfiguration());
        modelBuilder.ApplyConfiguration(new LocationExitConfiguration());
        modelBuilder.ApplyConfiguration(new CampaignLocationConfiguration());
        modelBuilder.ApplyConfiguration(new LocationDiscoveryConfiguration());
        modelBuilder.ApplyConfiguration(new CampaignConfiguration());
        modelBuilder.ApplyConfiguration(new CampaignPlayerConfiguration());
        modelBuilder.ApplyConfiguration(new AiModelConfigurationConfiguration());
        modelBuilder.ApplyConfiguration(new StoredImageConfiguration());
        modelBuilder.ApplyConfiguration(new EnemyConfiguration());
        modelBuilder.ApplyConfiguration(new EnemyAbilityConfiguration());
        modelBuilder.ApplyConfiguration(new LootTableConfiguration());
        modelBuilder.ApplyConfiguration(new LootEntryConfiguration());
        modelBuilder.ApplyConfiguration(new EncounterConfiguration());
        modelBuilder.ApplyConfiguration(new EncounterEnemyConfiguration());
    }
}
