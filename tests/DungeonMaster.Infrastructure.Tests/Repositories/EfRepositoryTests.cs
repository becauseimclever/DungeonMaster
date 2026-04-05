using DungeonMaster.Core.Entities;
using DungeonMaster.Infrastructure.Data;
using DungeonMaster.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Repositories;

public sealed class EfRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<DungeonMasterDbContext> _options;

    public EfRepositoryTests()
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
    public async Task GetByIdAsync_ExistingId_ReturnsEntity()
    {
        // Arrange
        await using var arrangeContext = new DungeonMasterDbContext(_options);
        var entity = new CharacterClass { Name = "Fighter" };
        arrangeContext.CharacterClasses.Add(entity);
        await arrangeContext.SaveChangesAsync();
        var entityId = entity.Id;

        // Act
        await using var actContext = new DungeonMasterDbContext(_options);
        var repo = new EfRepository<CharacterClass>(actContext);
        var result = await repo.GetByIdAsync(entityId);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(entityId);
        result.Name.ShouldBe("Fighter");
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        await using var context = new DungeonMasterDbContext(_options);
        var repo = new EfRepository<CharacterClass>(context);
        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await repo.GetByIdAsync(nonExistingId);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task AddAsync_ValidEntity_EntityPersistedWithGeneratedId()
    {
        // Arrange
        await using var context = new DungeonMasterDbContext(_options);
        var repo = new EfRepository<CharacterClass>(context);
        var entity = new CharacterClass { Name = "Wizard" };

        // Act
        await repo.AddAsync(entity);

        // Assert
        entity.Id.ShouldNotBe(Guid.Empty);

        await using var verifyContext = new DungeonMasterDbContext(_options);
        var persisted = await verifyContext.CharacterClasses.FindAsync(entity.Id);
        persisted.ShouldNotBeNull();
        persisted.Name.ShouldBe("Wizard");
    }

    [Fact]
    public async Task UpdateAsync_ExistingEntity_ChangesPersistedToDatabase()
    {
        // Arrange
        await using var arrangeContext = new DungeonMasterDbContext(_options);
        var entity = new CharacterClass { Name = "Rogue" };
        arrangeContext.CharacterClasses.Add(entity);
        await arrangeContext.SaveChangesAsync();
        var entityId = entity.Id;

        // Act
        await using var actContext = new DungeonMasterDbContext(_options);
        var repo = new EfRepository<CharacterClass>(actContext);
        var toUpdate = await actContext.CharacterClasses.FindAsync(entityId);
        toUpdate!.Name = "Rogue Updated";
        await repo.UpdateAsync(toUpdate);

        // Assert
        await using var verifyContext = new DungeonMasterDbContext(_options);
        var updated = await verifyContext.CharacterClasses.FindAsync(entityId);
        updated.ShouldNotBeNull();
        updated.Name.ShouldBe("Rogue Updated");
    }

    [Fact]
    public async Task DeleteAsync_ExistingEntity_EntityRemovedFromDatabase()
    {
        // Arrange
        await using var arrangeContext = new DungeonMasterDbContext(_options);
        var entity = new CharacterClass { Name = "Cleric" };
        arrangeContext.CharacterClasses.Add(entity);
        await arrangeContext.SaveChangesAsync();
        var entityId = entity.Id;

        // Act
        await using var actContext = new DungeonMasterDbContext(_options);
        var repo = new EfRepository<CharacterClass>(actContext);
        var toDelete = await actContext.CharacterClasses.FindAsync(entityId);
        await repo.DeleteAsync(toDelete!);

        // Assert
        await using var verifyContext = new DungeonMasterDbContext(_options);
        var deleted = await verifyContext.CharacterClasses.FindAsync(entityId);
        deleted.ShouldBeNull();
    }

    [Fact]
    public async Task GetAllAsync_MultipleEntities_ReturnsAllEntities()
    {
        // Arrange
        const int ExpectedCount = 3;
        await using var arrangeContext = new DungeonMasterDbContext(_options);
        arrangeContext.CharacterClasses.AddRange(
            new CharacterClass { Name = "Ranger_GetAll_1" },
            new CharacterClass { Name = "Paladin_GetAll_2" },
            new CharacterClass { Name = "Bard_GetAll_3" });
        await arrangeContext.SaveChangesAsync();

        // Act
        await using var actContext = new DungeonMasterDbContext(_options);
        var repo = new EfRepository<CharacterClass>(actContext);
        var results = await repo.GetAllAsync();

        // Assert
        results.Count.ShouldBeGreaterThanOrEqualTo(ExpectedCount);
    }
}
