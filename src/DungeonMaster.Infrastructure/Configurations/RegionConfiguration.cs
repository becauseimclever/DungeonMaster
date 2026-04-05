using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="Region"/>.</summary>
internal sealed class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.Description).HasColumnType("text");
        builder.Property(r => r.TerrainType).HasMaxLength(100);
        builder.Property(r => r.PoliticalStatus).HasMaxLength(100);
        builder.Property(r => r.WorldId).IsRequired();
        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.UpdatedAt).IsRequired();

        builder.HasMany(r => r.Settlements)
            .WithOne(s => s.Region)
            .HasForeignKey(s => s.RegionId);
    }
}
