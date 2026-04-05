using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>EF Core configuration for <see cref="NarrativeLog"/>.</summary>
public sealed class NarrativeLogConfiguration : IEntityTypeConfiguration<NarrativeLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NarrativeLog> builder)
    {
        builder.ToTable("NarrativeLogs");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.CampaignId).IsRequired();
        builder.Property(n => n.DiscordChannelId).IsRequired();
        builder.Property(n => n.NarrativeType).IsRequired();
        builder.Property(n => n.PromptContext).IsRequired();
        builder.Property(n => n.AiProposal).IsRequired();
        builder.Property(n => n.HumanDecision).IsRequired(false);
        builder.Property(n => n.FinalText).IsRequired(false);
        builder.Property(n => n.CreatedAt).IsRequired();
        builder.Property(n => n.UpdatedAt).IsRequired();
        builder.Property(n => n.ResolvedAt).IsRequired(false);

        builder.HasIndex(n => n.CampaignId);
        builder.HasIndex(n => new { n.CampaignId, n.NarrativeType });
    }
}
