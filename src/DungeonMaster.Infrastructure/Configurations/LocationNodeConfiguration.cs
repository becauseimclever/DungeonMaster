using DungeonMaster.Core.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="LocationNode"/>.</summary>
internal sealed class LocationNodeConfiguration : IEntityTypeConfiguration<LocationNode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LocationNode> builder)
    {
        builder.HasKey(ln => ln.Id);
        builder.Property(ln => ln.Id).ValueGeneratedOnAdd();

        builder.Property(ln => ln.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(ln => ln.Description)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(ln => ln.GeneratedDescription)
            .HasColumnType("text");

        builder.Property(ln => ln.DescriptionEditedByHumanDm)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(ln => ln.LocationNodeType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(ln => ln.ParentLocationId);

        builder.Property(ln => ln.CreatedAt).IsRequired();
        builder.Property(ln => ln.UpdatedAt).IsRequired();

        // Self-referencing relationship
        builder.HasOne(ln => ln.ParentLocation)
            .WithMany(ln => ln.ChildLocations)
            .HasForeignKey(ln => ln.ParentLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Exits relationships configured in LocationExitConfiguration
    }
}
