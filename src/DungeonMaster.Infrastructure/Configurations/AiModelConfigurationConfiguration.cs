using DungeonMaster.Core.AiConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="AiModelConfiguration"/>.</summary>
internal sealed class AiModelConfigurationConfiguration : IEntityTypeConfiguration<AiModelConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiModelConfiguration> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.Capability)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(c => c.ModelName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.IsActive)
            .IsRequired();

        builder.Property(c => c.ConfiguredAt)
            .IsRequired();

        builder.Property(c => c.ConfiguredBy)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .IsRequired();

        builder.HasIndex(c => new { c.Capability, c.IsActive })
            .HasDatabaseName("IX_AiModelConfiguration_Capability_IsActive");
    }
}
