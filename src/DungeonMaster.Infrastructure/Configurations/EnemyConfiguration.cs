using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="Enemy"/>.</summary>
internal sealed class EnemyConfiguration : IEntityTypeConfiguration<Enemy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Enemy> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(e => e.ChallengeRating)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(e => e.MaxHitPoints).IsRequired();
        builder.Property(e => e.ArmorClass).IsRequired();
        builder.Property(e => e.Speed).IsRequired();
        builder.Property(e => e.ImageId);
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();

        builder.OwnsOne(e => e.CombatStats, stats =>
        {
            stats.Property(s => s.Strength).IsRequired().HasColumnName("CombatStats_Strength");
            stats.Property(s => s.Dexterity).IsRequired().HasColumnName("CombatStats_Dexterity");
            stats.Property(s => s.Constitution).IsRequired().HasColumnName("CombatStats_Constitution");
            stats.Property(s => s.Intelligence).IsRequired().HasColumnName("CombatStats_Intelligence");
            stats.Property(s => s.Wisdom).IsRequired().HasColumnName("CombatStats_Wisdom");
            stats.Property(s => s.Charisma).IsRequired().HasColumnName("CombatStats_Charisma");
        });

        builder.Navigation(e => e.CombatStats).IsRequired();

        builder.HasMany(e => e.Abilities)
            .WithOne()
            .HasForeignKey(a => a.EnemyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.LootTable)
            .WithOne(t => t.Enemy)
            .HasForeignKey<LootTable>(t => t.EnemyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
