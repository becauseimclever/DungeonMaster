using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="CampaignPlayer"/>.</summary>
internal sealed class CampaignPlayerConfiguration : IEntityTypeConfiguration<CampaignPlayer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CampaignPlayer> builder)
    {
        builder.ToTable("CampaignPlayers");

        builder.HasKey(cp => cp.Id);
        builder.Property(cp => cp.Id).ValueGeneratedOnAdd();

        builder.Property(cp => cp.CampaignId).IsRequired();
        builder.Property(cp => cp.DiscordUserId)
            .IsRequired()
            .HasConversion<long>();
        builder.Property(cp => cp.JoinedAt).IsRequired();
        builder.Property(cp => cp.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(cp => cp.CreatedAt).IsRequired();
        builder.Property(cp => cp.UpdatedAt).IsRequired();

        builder.HasOne(cp => cp.Campaign)
            .WithMany(c => c.Players)
            .HasForeignKey(cp => cp.CampaignId);
    }
}
