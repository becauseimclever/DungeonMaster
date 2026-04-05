using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="LootTable"/>.</summary>
internal sealed class LootTableConfiguration : IEntityTypeConfiguration<LootTable>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LootTable> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedOnAdd();

        builder.Property(t => t.EnemyId).IsRequired();
        builder.HasIndex(t => t.EnemyId).IsUnique();

        builder.HasMany(t => t.Entries)
            .WithOne()
            .HasForeignKey(e => e.LootTableId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(t => t.CreatedAt).IsRequired();
        builder.Property(t => t.UpdatedAt).IsRequired();
    }
}
