using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="LootEntry"/>.</summary>
internal sealed class LootEntryConfiguration : IEntityTypeConfiguration<LootEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LootEntry> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.LootTableId).IsRequired();
        builder.Property(e => e.ItemId).IsRequired();
        builder.Property(e => e.DropChance).HasPrecision(18, 4);
        builder.Property(e => e.MinQuantity).HasDefaultValue(1);
        builder.Property(e => e.MaxQuantity).HasDefaultValue(1);
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();
    }
}
