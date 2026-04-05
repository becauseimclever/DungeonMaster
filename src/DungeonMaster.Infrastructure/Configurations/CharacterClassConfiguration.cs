using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="CharacterClass"/>.</summary>
internal sealed class CharacterClassConfiguration : IEntityTypeConfiguration<CharacterClass>
{
    private static readonly DateTime SeedTimestamp = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CharacterClass> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Description).HasMaxLength(2000);
        builder.Property(c => c.IsAvailable).IsRequired().HasDefaultValue(true);
        builder.Property(c => c.HitDie).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt).IsRequired();

        builder.HasData(
            new CharacterClass { Id = new Guid("10000000-0000-0000-0000-000000000001"), Name = "Fighter", HitDie = 10, IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterClass { Id = new Guid("10000000-0000-0000-0000-000000000002"), Name = "Wizard", HitDie = 6, IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterClass { Id = new Guid("10000000-0000-0000-0000-000000000003"), Name = "Rogue", HitDie = 8, IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterClass { Id = new Guid("10000000-0000-0000-0000-000000000004"), Name = "Cleric", HitDie = 8, IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterClass { Id = new Guid("10000000-0000-0000-0000-000000000005"), Name = "Ranger", HitDie = 10, IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp });
    }
}
