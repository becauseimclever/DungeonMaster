using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="Ruleset"/>.</summary>
internal sealed class RulesetConfiguration : IEntityTypeConfiguration<Ruleset>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Ruleset> builder)
    {
        builder.ToTable("Rulesets");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(r => r.Name).IsUnique();

        builder.Property(r => r.Description).HasColumnType("text");
        builder.Property(r => r.IsDefault).IsRequired().HasDefaultValue(false);
        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.UpdatedAt).IsRequired();

        builder.HasMany(r => r.Rules)
            .WithOne(rule => rule.Ruleset)
            .HasForeignKey(rule => rule.RulesetId);

        builder.HasMany(r => r.CustomRules)
            .WithOne(rule => rule.Ruleset)
            .HasForeignKey(rule => rule.RulesetId);
    }
}
