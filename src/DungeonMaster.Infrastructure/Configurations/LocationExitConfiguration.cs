using DungeonMaster.Core.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="LocationExit"/>.</summary>
internal sealed class LocationExitConfiguration : IEntityTypeConfiguration<LocationExit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LocationExit> builder)
    {
        builder.HasKey(le => le.Id);
        builder.Property(le => le.Id).ValueGeneratedOnAdd();

        builder.Property(le => le.FromNodeId).IsRequired();
        builder.Property(le => le.ToNodeId).IsRequired();

        builder.Property(le => le.Direction)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(le => le.IsLocked)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(le => le.IsHidden)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(le => le.RequiredKeyItemId);

        builder.Property(le => le.CreatedAt).IsRequired();
        builder.Property(le => le.UpdatedAt).IsRequired();

        // From relationship
        builder.HasOne(le => le.FromNode)
            .WithMany(ln => ln.ExitsFrom)
            .HasForeignKey(le => le.FromNodeId)
            .OnDelete(DeleteBehavior.Cascade);

        // To relationship
        builder.HasOne(le => le.ToNode)
            .WithMany(ln => ln.ExitsTo)
            .HasForeignKey(le => le.ToNodeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
