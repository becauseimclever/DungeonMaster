using DungeonMaster.Core.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="CampaignLocation"/>.</summary>
internal sealed class CampaignLocationConfiguration : IEntityTypeConfiguration<CampaignLocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CampaignLocation> builder)
    {
        builder.HasKey(cl => cl.CampaignId);

        builder.Property(cl => cl.CampaignId).IsRequired();
        builder.Property(cl => cl.CurrentLocationNodeId);
        builder.Property(cl => cl.CurrentSettlementId);
        builder.Property(cl => cl.CurrentRegionId);
        builder.Property(cl => cl.LastMovedAt).IsRequired();

        builder.Property(cl => cl.CreatedAt).IsRequired();
        builder.Property(cl => cl.UpdatedAt).IsRequired();

        builder.HasOne(cl => cl.CurrentLocationNode)
            .WithMany()
            .HasForeignKey(cl => cl.CurrentLocationNodeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(cl => cl.Id);
    }
}
