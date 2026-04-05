using DungeonMaster.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DungeonMaster.Infrastructure.Configurations;

/// <summary>Fluent API configuration for <see cref="CharacterRace"/>.</summary>
internal sealed class CharacterRaceConfiguration : IEntityTypeConfiguration<CharacterRace>
{
    private static readonly DateTime SeedTimestamp = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CharacterRace> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(r => r.Name).IsUnique();

        builder.Property(r => r.Description).HasMaxLength(2000);
        builder.Property(r => r.IsAvailable).IsRequired().HasDefaultValue(true);
        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.UpdatedAt).IsRequired();

        builder.HasData(
            new CharacterRace { Id = new Guid("20000000-0000-0000-0000-000000000001"), Name = "Human", IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterRace { Id = new Guid("20000000-0000-0000-0000-000000000002"), Name = "Elf", IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterRace { Id = new Guid("20000000-0000-0000-0000-000000000003"), Name = "Dwarf", IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterRace { Id = new Guid("20000000-0000-0000-0000-000000000004"), Name = "Halfling", IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp },
            new CharacterRace { Id = new Guid("20000000-0000-0000-0000-000000000005"), Name = "Half-Orc", IsAvailable = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp });
    }
}
