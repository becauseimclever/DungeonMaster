using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="Campaign"/>.</summary>
internal sealed class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ToTable("Campaigns");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.ChannelId)
            .IsRequired()
            .HasConversion<long>();

        builder.Property(c => c.GuildId)
            .IsRequired()
            .HasConversion<long>();

        builder.Property(c => c.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(c => c.AutopilotEnabled).IsRequired().HasDefaultValue(false);
        builder.Property(c => c.Status).IsRequired().HasDefaultValue(CampaignStatus.Initializing);
        builder.Property(c => c.WorldId).IsRequired();
        builder.Property(c => c.RulesetId).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt).IsRequired();

        builder.HasOne(c => c.World)
            .WithMany()
            .HasForeignKey(c => c.WorldId);

        builder.HasOne(c => c.Ruleset)
            .WithMany()
            .HasForeignKey(c => c.RulesetId);

        builder.HasMany(c => c.Players)
            .WithOne(p => p.Campaign)
            .HasForeignKey(p => p.CampaignId);
    }
}
