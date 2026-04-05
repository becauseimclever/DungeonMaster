using DungeonMaster.Core.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="LocationDiscovery"/>.</summary>
internal sealed class LocationDiscoveryConfiguration : IEntityTypeConfiguration<LocationDiscovery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LocationDiscovery> builder)
    {
        builder.HasKey(ld => new { ld.CampaignId, ld.LocationNodeId });

        builder.Property(ld => ld.CampaignId).IsRequired();
        builder.Property(ld => ld.LocationNodeId).IsRequired();
        builder.Property(ld => ld.DiscoveredAt).IsRequired();

        builder.Property(ld => ld.CreatedAt).IsRequired();
        builder.Property(ld => ld.UpdatedAt).IsRequired();

        builder.HasOne(ld => ld.LocationNode)
            .WithMany()
            .HasForeignKey(ld => ld.LocationNodeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(ld => ld.Id);
    }
}
