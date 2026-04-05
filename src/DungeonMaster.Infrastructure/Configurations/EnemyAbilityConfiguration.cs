using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="EnemyAbility"/>.</summary>
internal sealed class EnemyAbilityConfiguration : IEntityTypeConfiguration<EnemyAbility>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EnemyAbility> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.EnemyId).IsRequired();
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(4000);
        builder.Property(e => e.AttackBonus);
        builder.Property(e => e.DamageExpression).HasMaxLength(100);
        builder.Property(e => e.DamageType).HasMaxLength(100);
        builder.Property(e => e.IsPassive).HasDefaultValue(false);
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();
    }
}
