using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="Item"/>.</summary>
internal sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(i => i.Description).HasMaxLength(4000);

        builder.Property(i => i.ItemType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.Rarity)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.Weight).HasPrecision(18, 2);
        builder.Property(i => i.Value).HasPrecision(18, 2);
        builder.Property(i => i.IsAvailable).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.ImageId);
        builder.Property(i => i.RulesetId);
        builder.Property(i => i.CreatedAt).IsRequired();
        builder.Property(i => i.UpdatedAt).IsRequired();

        builder.HasDiscriminator(i => i.ItemType)
            .HasValue<Item>(ItemType.Generic.ToString())
            .HasValue<Weapon>(ItemType.Weapon.ToString())
            .HasValue<Armor>(ItemType.Armor.ToString())
            .HasValue<Spell>(ItemType.Spell.ToString());
    }
}
