using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="World"/>.</summary>
internal sealed class WorldConfiguration : IEntityTypeConfiguration<World>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<World> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).ValueGeneratedOnAdd();

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(w => w.Name).IsUnique();

        builder.Property(w => w.Description).HasColumnType("text");
        builder.Property(w => w.ToneMood).HasMaxLength(500);
        builder.Property(w => w.CreationLore).HasColumnType("text");
        builder.Property(w => w.CreatedAt).IsRequired();
        builder.Property(w => w.UpdatedAt).IsRequired();

        builder.HasMany(w => w.Regions)
            .WithOne(r => r.World)
            .HasForeignKey(r => r.WorldId);

        builder.HasMany(w => w.Factions)
            .WithOne(f => f.World)
            .HasForeignKey(f => f.WorldId);

        builder.HasMany(w => w.Lores)
            .WithOne(l => l.World)
            .HasForeignKey(l => l.WorldId);
    }
}
