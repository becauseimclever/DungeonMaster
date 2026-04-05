# TDD Kickoff: Spec #19 Enemy System

**Author:** Danny  
**Date:** 2026-04-08  
**Status:** TDD Complete — Ready for Implementation

---

## Tests Created

### Core.Tests: EnemyServiceTests.cs (8 tests)

1. **CreateEnemyAsync_ValidCommand_ReturnsEnemy**
2. **CreateEnemyAsync_DuplicateName_ThrowsDomainException**
3. **GetEnemyAsync_ExistingId_ReturnsEnemy**
4. **GetEnemyAsync_UnknownId_ReturnsNull**
5. **SetEnemyImageAsync_ValidEnemy_UpdatesImageId**
6. **UpdateLootTableAsync_ValidEntries_PersistsLootTable**
7. **GetEnemiesAsync_ReturnsAllEnemies**
8. **DeleteEnemyAsync_ExistingEnemy_Removes**

### Core.Tests: EncounterServiceTests.cs (7 tests)

1. **StartEncounterAsync_ValidCampaignAndEnemies_CreatesEncounter**
2. **StartEncounterAsync_NoCampaign_ThrowsDomainException**
3. **GetActiveEncounterAsync_ActiveExists_ReturnsEncounter**
4. **GetActiveEncounterAsync_NoneActive_ReturnsNull**
5. **DefeatEnemyAsync_ValidEncounterEnemy_MarksDefeated**
6. **EndEncounterAsync_ActiveEncounter_SetsCompleted**
7. **RollLootAsync_DefeatedEnemies_ReturnsLootResults**

### Api.Tests: EnemyControllerTests.cs (6 tests)

1. **GetEnemies_Returns200WithList**
2. **CreateEnemy_DungeonMasterRole_Returns201**
3. **CreateEnemy_PlayerRole_Returns403** (placeholder, auth policy)
4. **GetEnemy_ExistingId_Returns200**
5. **GetEnemy_UnknownId_Returns404**
6. **DeleteEnemy_DungeonMasterRole_Returns204**

### Api.Tests: EncounterControllerTests.cs (5 tests)

1. **StartEncounter_DungeonMasterRole_Returns201**
2. **GetActiveEncounter_PlayerRole_Returns200**
3. **DefeatEnemy_DungeonMasterRole_Returns204**
4. **EndEncounter_DungeonMasterRole_Returns204**
5. **RollLoot_DungeonMasterRole_Returns200WithLoot**

---

## Anticipated Entities

### Enemy
```csharp
public class Enemy : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal ChallengeRating { get; set; }
    public int MaxHitPoints { get; set; }
    public int ArmorClass { get; set; }
    public int Speed { get; set; }
    public Guid? ImageId { get; set; }
    public CombatStats CombatStats { get; set; }
    public ICollection<EnemyAbility> Abilities { get; set; }
    public LootTable LootTable { get; set; }
}
```

### CombatStats (owned value object)
```csharp
public class CombatStats
{
    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public int Constitution { get; set; }
    public int Intelligence { get; set; }
    public int Wisdom { get; set; }
    public int Charisma { get; set; }
}
```

### EnemyAbility
```csharp
public class EnemyAbility : BaseEntity
{
    public Guid EnemyId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int? AttackBonus { get; set; }
    public string? DamageExpression { get; set; }
    public string? DamageType { get; set; }
    public bool IsPassive { get; set; }
}
```

### LootTable / LootEntry
```csharp
public class LootTable : BaseEntity
{
    public Guid EnemyId { get; set; }
    public ICollection<LootEntry> Entries { get; set; }
}

public class LootEntry : BaseEntity
{
    public Guid LootTableId { get; set; }
    public Guid ItemId { get; set; }
    public decimal DropChance { get; set; }
    public int MinQuantity { get; set; }
    public int MaxQuantity { get; set; }
}
```

### Encounter / EncounterEnemy
```csharp
public class Encounter : BaseEntity
{
    public Guid CampaignId { get; set; }
    public Guid? LocationNodeId { get; set; }
    public EncounterStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public ICollection<EncounterEnemy> Enemies { get; set; }
}

public class EncounterEnemy : BaseEntity
{
    public Guid EncounterId { get; set; }
    public Guid EnemyId { get; set; }
    public int CurrentHitPoints { get; set; }
    public bool IsDefeated { get; set; }
}
```

### EncounterStatus enum + LootResult record
```csharp
public enum EncounterStatus
{
    Pending,
    Active,
    Completed,
    Fled,
}

public record LootResult(Guid ItemId, string ItemName, int Quantity);
```

---

## Service Layer

```csharp
public interface IEnemyService
{
    Task<IReadOnlyList<Enemy>> GetEnemiesAsync(CancellationToken ct = default);
    Task<Enemy?> GetEnemyAsync(Guid id, CancellationToken ct = default);
    Task<Enemy> CreateEnemyAsync(CreateEnemyCommand command, CancellationToken ct = default);
    Task<Enemy> UpdateEnemyAsync(Enemy enemy, CancellationToken ct = default);
    Task DeleteEnemyAsync(Guid id, CancellationToken ct = default);
    Task<Enemy?> SetEnemyImageAsync(Guid enemyId, Guid imageId, CancellationToken ct = default);
    Task<Enemy?> UpdateLootTableAsync(Guid enemyId, IReadOnlyList<LootEntry> entries, CancellationToken ct = default);
}

public interface IEncounterService
{
    Task<Encounter> StartEncounterAsync(Guid campaignId, IReadOnlyList<Guid> enemyIds, CancellationToken ct = default);
    Task<Encounter?> GetActiveEncounterAsync(Guid campaignId, CancellationToken ct = default);
    Task DefeatEnemyAsync(Guid encounterId, Guid enemyId, CancellationToken ct = default);
    Task EndEncounterAsync(Guid encounterId, CancellationToken ct = default);
    Task<IReadOnlyList<LootResult>> RollLootAsync(Guid encounterId, CancellationToken ct = default);
}
```

### Command Records
```csharp
public record CreateEnemyCommand
{
    public string Name { get; init; }
    public string Description { get; init; }
    public decimal ChallengeRating { get; init; }
    public int MaxHitPoints { get; init; }
    public int ArmorClass { get; init; }
    public int Speed { get; init; }
    public CombatStats CombatStats { get; init; }
    public IReadOnlyList<EnemyAbility> Abilities { get; init; }
}

public record StartEncounterCommand
{
    public Guid CampaignId { get; init; }
    public IReadOnlyList<Guid> EnemyIds { get; init; }
}
```

---

## Controller Design (Expected)

### EnemyController
- `GET /api/enemies` (RequirePlayer)
- `POST /api/enemies` (RequireDungeonMaster)
- `GET /api/enemies/{id}` (RequirePlayer)
- `DELETE /api/enemies/{id}` (RequireDungeonMaster)
- `PUT /api/enemies/{id}/loot-table` (RequireDungeonMaster)

### EncounterController
- `POST /api/encounters` (RequireDungeonMaster)
- `GET /api/encounters/{campaignId}/active` (RequirePlayer)
- `POST /api/encounters/{id}/defeat-enemy/{enemyId}` (RequireDungeonMaster)
- `POST /api/encounters/{id}/end` (RequireDungeonMaster)
- `POST /api/encounters/{id}/loot` (RequireDungeonMaster)

---

## Test Execution

```bash
# Core tests
dotnet test tests/DungeonMaster.Core.Tests/Enemies/EnemyServiceTests.cs
dotnet test tests/DungeonMaster.Core.Tests/Encounters/EncounterServiceTests.cs

# API tests
dotnet test tests/DungeonMaster.Api.Tests/Enemies/EnemyControllerTests.cs
dotnet test tests/DungeonMaster.Api.Tests/Encounters/EncounterControllerTests.cs

# Full filter
dotnet test --filter "FullyQualifiedName~Enemies|FullyQualifiedName~Encounters"
```

Expected result: **26 tests FAIL** (types don't exist yet) — correct TDD.

---

## Next Steps

1. Rory implements Enemy/Encounter entities, services, and API controllers
2. Danny verifies all 26 tests pass
3. AI Action handlers integrate `EnemyBehaviorAction` + `DefeatEnemyAction`

---

**TDD Gate Status:** 🔴 RED (26 tests failing as expected) → Ready for GREEN phase
