using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="Encounter"/>.</summary>
internal sealed class EncounterConfiguration : IEntityTypeConfiguration<Encounter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Encounter> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.CampaignId).IsRequired();
        builder.Property(e => e.LocationNodeId);
        builder.Property(e => e.Status).IsRequired().HasDefaultValue(EncounterStatus.Pending);
        builder.Property(e => e.StartedAt).IsRequired();
        builder.Property(e => e.EndedAt);
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();

        builder.HasMany(e => e.Enemies)
            .WithOne()
            .HasForeignKey(e => e.EncounterId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
