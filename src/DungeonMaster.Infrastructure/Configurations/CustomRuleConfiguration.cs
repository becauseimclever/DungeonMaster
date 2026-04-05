using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="CustomRule"/>.</summary>
internal sealed class CustomRuleConfiguration : IEntityTypeConfiguration<CustomRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomRule> builder)
    {
        builder.ToTable("CustomRules");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.Description).HasMaxLength(2000);
        builder.Property(r => r.RuleText).HasColumnType("text");
        builder.Property(r => r.Priority).IsRequired();
        builder.Property(r => r.RulesetId).IsRequired();
        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.UpdatedAt).IsRequired();
    }
}
