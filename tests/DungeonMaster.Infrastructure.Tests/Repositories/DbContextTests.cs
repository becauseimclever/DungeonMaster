using DungeonMaster.Core.Entities;
using DungeonMaster.Infrastructure.Data;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Repositories;

public sealed class DbContextTests : IDisposable
{
    private const int ExpectedClassCount = 5;
    private const int ExpectedRaceCount = 5;

    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<DungeonMasterDbContext> _options;

    public DbContextTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<DungeonMasterDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new DungeonMasterDbContext(_options);
        context.Database.EnsureCreated();
    }

    public void Dispose() => _connection.Dispose();

    [Fact]
    public async Task SaveChanges_NewEntity_SetsCreatedAtUtc()
    {
        // Arrange
        await using var context = new DungeonMasterDbContext(_options);
        var entity = new CharacterClass { Name = "TestClass_CreatedAt" };

        // Act
        context.CharacterClasses.Add(entity);
        await context.SaveChangesAsync();

        // Assert
        entity.CreatedAt.ShouldNotBe(default);
        entity.CreatedAt.Kind.ShouldBe(DateTimeKind.Utc);
    }

    [Fact]
    public async Task SaveChanges_UpdatedEntity_SetsUpdatedAtUtc()
    {
        // Arrange
        await using var arrangeContext = new DungeonMasterDbContext(_options);
        var entity = new CharacterClass { Name = "TestClass_UpdatedAt" };
        arrangeContext.CharacterClasses.Add(entity);
        await arrangeContext.SaveChangesAsync();
        var originalUpdatedAt = entity.UpdatedAt;

        await Task.Delay(10); // ensure time advances between saves

        // Act
        await using var actContext = new DungeonMasterDbContext(_options);
        var toUpdate = await actContext.CharacterClasses.FindAsync(entity.Id);
        toUpdate!.Name = "TestClass_UpdatedAt_Modified";
        await actContext.SaveChangesAsync();

        // Assert
        toUpdate.UpdatedAt.ShouldBeGreaterThan(originalUpdatedAt);
    }

    [Fact]
    public async Task SaveChanges_NewEntity_GeneratesGuidId()
    {
        // Arrange
        await using var context = new DungeonMasterDbContext(_options);
        var entity = new CharacterClass { Name = "TestClass_GuidId" };

        // Act
        context.CharacterClasses.Add(entity);
        await context.SaveChangesAsync();

        // Assert
        entity.Id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public async Task CharacterClass_SeedData_ContainsFiveClasses()
    {
        // Arrange
        await using var context = new DungeonMasterDbContext(_options);

        // Act
        var classes = await context.CharacterClasses.ToListAsync();

        // Assert
        classes.Count.ShouldBe(ExpectedClassCount);
    }

    [Fact]
    public async Task CharacterRace_SeedData_ContainsFiveRaces()
    {
        // Arrange
        await using var context = new DungeonMasterDbContext(_options);

        // Act
        var races = await context.CharacterRaces.ToListAsync();

        // Assert
        races.Count.ShouldBe(ExpectedRaceCount);
    }

    [Fact]
    public async Task CharacterClass_SeedData_AllAvailable()
    {
        // Arrange
        await using var context = new DungeonMasterDbContext(_options);

        // Act
        var classes = await context.CharacterClasses.ToListAsync();

        // Assert
        classes.ShouldAllBe(c => c.IsAvailable);
    }
}
