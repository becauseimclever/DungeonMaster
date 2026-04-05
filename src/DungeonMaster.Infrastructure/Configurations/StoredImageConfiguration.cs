using DungeonMaster.Core.Images;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="StoredImage"/>.</summary>
internal sealed class StoredImageConfiguration : IEntityTypeConfiguration<StoredImage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StoredImage> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(i => i.ContentType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.FileSizeBytes).IsRequired();
        builder.Property(i => i.StoredAt).IsRequired();
        builder.Property(i => i.GeneratedByAi).IsRequired();

        builder.Property(i => i.GenerationPrompt)
            .HasMaxLength(2000);

        builder.Property(i => i.AiModelUsed)
            .HasMaxLength(100);

        builder.Property(i => i.CreatedAt).IsRequired();
        builder.Property(i => i.UpdatedAt).IsRequired();
    }
}
