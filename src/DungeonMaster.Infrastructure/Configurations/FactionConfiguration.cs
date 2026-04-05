using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="Faction"/>.</summary>
internal sealed class FactionConfiguration : IEntityTypeConfiguration<Faction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Faction> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedOnAdd();

        builder.Property(f => f.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.Description).HasColumnType("text");
        builder.Property(f => f.AlignmentTendency).HasMaxLength(100);
        builder.Property(f => f.WorldId).IsRequired();
        builder.Property(f => f.CreatedAt).IsRequired();
        builder.Property(f => f.UpdatedAt).IsRequired();
    }
}
