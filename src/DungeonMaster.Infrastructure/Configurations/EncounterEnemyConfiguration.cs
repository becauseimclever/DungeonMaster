using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="EncounterEnemy"/>.</summary>
internal sealed class EncounterEnemyConfiguration : IEntityTypeConfiguration<EncounterEnemy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EncounterEnemy> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.EncounterId).IsRequired();
        builder.Property(e => e.EnemyId).IsRequired();
        builder.Property(e => e.CurrentHitPoints).IsRequired();
        builder.Property(e => e.IsDefeated).HasDefaultValue(false);
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();
    }
}
