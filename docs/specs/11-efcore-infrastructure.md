# Feature Spec: EF Core Infrastructure & DbContext

> **Filename convention:** `{issue-number}-{feature-slug}.md` (e.g., `11-efcore-infrastructure.md`)

| Field | Value |
|---|---|
| **Feature** | EF Core Infrastructure & DbContext |
| **Issue** | [#11](https://github.com/becauseimclever/DungeonMaster/issues/11) |
| **Status** | Draft |
| **Author** | The Doctor |
| **Date** | 2026-04-06 |

---

## Overview

### What it does
Establishes the `DungeonMasterDbContext`, the generic repository pattern, entity configurations via EF Core Fluent API, and the first database migrations (schema + seed data) for all domain entities.

### Why it's needed
Every implementation spec (#3–#9) touches the database. Without a `DbContext`, configured entity mappings, and an `IRepository<T>` abstraction, none of the feature layers can be built. This is the **single most blocking spec in the project** — it unblocks all seven pending implementation specs in parallel.

### Out of scope
- Application-level services or command handlers (those belong in feature specs #3–#9)
- Any UI components or Blazor pages
- Discord bot commands or handlers
- Ollama / AI narrative integration
- Authentication / authorization (spec #12)
- Any entity not listed in the scope below

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [ ] `DungeonMaster.Api` — `AddInfrastructure` extension method wired into `Program.cs`; migrations run at startup in development
- [ ] `DungeonMaster.Web` — none
- [ ] `DungeonMaster.Bot` — none
- [x] `DungeonMaster.Core` — `IRepository<T>`, domain-specific repository interfaces, domain entity models (no EF attributes)
- [x] `DungeonMaster.Infrastructure` — `DungeonMasterDbContext`, `EfRepository<T>`, entity configurations (Fluent API), migrations, `AddInfrastructure` extension
- [ ] `DungeonMaster.Shared` — none

### Layer dependency rules — **NON-NEGOTIABLE**

```
DungeonMaster.Core         → NO EF Core references whatsoever
DungeonMaster.Infrastructure → references DungeonMaster.Core only
DungeonMaster.Api          → references Infrastructure (for DI registration only)
                             → NEVER use EF types directly in controllers
```

Any PR that adds an EF Core namespace to `DungeonMaster.Core` must be rejected immediately.

### New interfaces in `DungeonMaster.Core`

- `IRepository<T>` — generic CRUD interface: `GetByIdAsync`, `GetAllAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`
- `IWorldRepository` — world-specific queries (singleton access pattern)
- `IHouseRuleRepository` — house rule queries
- `ICharacterClassRepository` — lookup: `GetAvailableAsync()`
- `ICharacterRaceRepository` — lookup: `GetAvailableAsync()`
- `IPlayerCharacterRepository` — player character queries
- `ICampaignRepository` — campaign-specific queries (e.g., `GetByChannelIdAsync`)
- `ICampaignPlayerRepository` — enrollment queries
- `ICharacterSheetRepository` — sheet queries
- `IItemRepository` — base item queries; specialised interfaces per type (see spec #6)

### Data flow

```
API Controller
  → Command/Query Handler (Core)
    → IRepository<T> (Core interface)
      → EfRepository<T> (Infrastructure implementation)
        → DungeonMasterDbContext
          → PostgreSQL
```

### Integration points with existing systems

- **PostgreSQL** (Docker Compose, local and Pi): Npgsql provider connects via `DATABASE_URL` env var
- **Existing domain entities** in `DungeonMaster.Core` (specs #3–#9): all entities gain proper Fluent API configuration and FK constraints here
- **CI/CD** (spec #2): migrations must apply cleanly in the GitHub Actions workflow; `dotnet ef` CLI must be available

---

## API Contract *(Rory)*

> This spec does not introduce API endpoints. It provides the data access layer consumed by all feature specs. Endpoint contracts are defined in specs #3–#9.

### Database schema changes

#### Entity: `World`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | `gen_random_uuid()` default |
| `Name` | `varchar(200)` | N | |
| `CreationLore` | `text` | Y | Markdown |
| `CreatedAt` | `timestamptz` | N | UTC; set by SaveChanges override |
| `UpdatedAt` | `timestamptz` | N | UTC; updated by SaveChanges override |

#### Entity: `HouseRule`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `Title` | `varchar(200)` | N | |
| `Description` | `text` | Y | Markdown |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

#### Entity: `CharacterClass`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `Name` | `varchar(100)` | N | Unique |
| `IsAvailable` | `boolean` | N | Default `true` |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

#### Entity: `CharacterRace`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `Name` | `varchar(100)` | N | Unique |
| `IsAvailable` | `boolean` | N | Default `true` |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

#### Entity: `PlayerCharacter`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `Name` | `varchar(200)` | N | |
| `Backstory` | `text` | Y | Markdown |
| `CharacterClassId` | `uuid` | N | FK → `CharacterClass` |
| `CharacterRaceId` | `uuid` | N | FK → `CharacterRace` |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

#### Entity: `Campaign`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `Name` | `varchar(200)` | N | |
| `WorldId` | `uuid` | N | FK → `World` |
| `DiscordChannelId` | `varchar(20)` | Y | Mutable; partial unique index on active campaigns |
| `Status` | `varchar(20)` | N | Enum string: Draft/Active/Paused/Completed |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

#### Entity: `CampaignPlayer`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `CampaignId` | `uuid` | N | FK → `Campaign` |
| `PlayerCharacterId` | `uuid` | N | FK → `PlayerCharacter` |
| `DiscordUserId` | `varchar(20)` | N | |
| `EnrollmentStatus` | `varchar(20)` | N | Enum string: Invited/Accepted/Declined/Removed |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

#### Entity: `CharacterSheet`
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `PlayerCharacterId` | `uuid` | N | FK → `PlayerCharacter`, unique |
| `Level` | `integer` | N | |
| `HitPoints` | `integer` | N | |
| `MaxHitPoints` | `integer` | N | |
| `ArmorClass` | `integer` | N | |
| `AbilityScores_Strength` | `integer` | N | EF Core owned entity prefix |
| `AbilityScores_Dexterity` | `integer` | N | |
| `AbilityScores_Constitution` | `integer` | N | |
| `AbilityScores_Intelligence` | `integer` | N | |
| `AbilityScores_Wisdom` | `integer` | N | |
| `AbilityScores_Charisma` | `integer` | N | |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

#### Entity: `Item` (TPH base — all subtypes share one table)
| Column | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | `uuid` | N | |
| `ItemType` | `varchar(20)` | N | Discriminator: Weapon/Armor/Spell/Misc |
| `Name` | `varchar(200)` | N | |
| `Description` | `text` | Y | |
| `Rarity` | `varchar(20)` | N | Enum: Common/Uncommon/Rare/VeryRare/Legendary/Artifact |
| `IsAvailable` | `boolean` | N | Default `true` |
| `DamageRoll` | `varchar(20)` | Y | Weapon only |
| `DamageType` | `varchar(50)` | Y | Weapon only |
| `ArmorClass` | `integer` | Y | Armor only |
| `SpellLevel` | `integer` | Y | Spell only |
| `CastingTime` | `varchar(100)` | Y | Spell only |
| `SpellRange` | `varchar(100)` | Y | Spell only |
| `CreatedAt` | `timestamptz` | N | |
| `UpdatedAt` | `timestamptz` | N | |

**Migration names:**
- `InitialCreate` — all entity tables + indexes + FK constraints
- `SeedReferenceData` — `CharacterClass` and `CharacterRace` seed rows

### Service interface signatures

```csharp
// In DungeonMaster.Core — no EF Core namespaces

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
}

public interface ICharacterClassRepository : IRepository<CharacterClass>
{
    Task<IReadOnlyList<CharacterClass>> GetAvailableAsync(CancellationToken ct = default);
}

public interface ICharacterRaceRepository : IRepository<CharacterRace>
{
    Task<IReadOnlyList<CharacterRace>> GetAvailableAsync(CancellationToken ct = default);
}

public interface ICampaignRepository : IRepository<Campaign>
{
    Task<Campaign?> GetByChannelIdAsync(string discordChannelId, CancellationToken ct = default);
    Task<IReadOnlyList<Campaign>> GetActiveAsync(CancellationToken ct = default);
}

public interface ICharacterSheetRepository : IRepository<CharacterSheet>
{
    Task<CharacterSheet?> GetByPlayerCharacterIdAsync(Guid playerCharacterId, CancellationToken ct = default);
}
```

```csharp
// In DungeonMaster.Infrastructure

public class DungeonMasterDbContext : DbContext
{
    public DbSet<World> Worlds { get; set; }
    public DbSet<HouseRule> HouseRules { get; set; }
    public DbSet<CharacterClass> CharacterClasses { get; set; }
    public DbSet<CharacterRace> CharacterRaces { get; set; }
    public DbSet<PlayerCharacter> PlayerCharacters { get; set; }
    public DbSet<Campaign> Campaigns { get; set; }
    public DbSet<CampaignPlayer> CampaignPlayers { get; set; }
    public DbSet<CharacterSheet> CharacterSheets { get; set; }
    public DbSet<Item> Items { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) { ... }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default) { ... }
    // SaveChanges override sets CreatedAt on add, UpdatedAt on add/modify
}

public class EfRepository<T> : IRepository<T> where T : class
{
    public EfRepository(DungeonMasterDbContext context) { ... }
}

// DI extension in DungeonMaster.Infrastructure
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration) { ... }
    // Reads DATABASE_URL; registers DbContext as Scoped;
    // registers all IRepository<T> implementations as Scoped
}
```

---

## UI Specification *(Clara)*

> Not applicable — this is a data layer spec with no UI components.

---

## NLP / AI Behaviour *(Missy)*

> Not applicable.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a `DungeonMasterDbContext` configured with a SQLite in-memory provider  
   **When** `DbContext.Database.EnsureCreatedAsync()` is called  
   **Then** all entity tables exist in the schema with the correct columns

2. **Given** a new `CharacterClass` entity  
   **When** `ICharacterClassRepository.AddAsync(entity)` is called  
   **Then** the entity is persisted with a non-empty `Id`, `CreatedAt`, and `UpdatedAt`

3. **Given** a persisted `CharacterClass` entity  
   **When** `ICharacterClassRepository.GetByIdAsync(entity.Id)` is called  
   **Then** the entity is returned with matching fields

4. **Given** a persisted `CharacterClass` entity  
   **When** the entity's `Name` is modified and `ICharacterClassRepository.UpdateAsync(entity)` is called  
   **Then** the change is persisted and `UpdatedAt` is greater than the original value

5. **Given** a persisted `CharacterClass` entity  
   **When** `ICharacterClassRepository.DeleteAsync(entity)` is called  
   **Then** `GetByIdAsync(entity.Id)` returns `null`

6. **Given** the `SeedReferenceData` migration has been applied  
   **When** `ICharacterClassRepository.GetAllAsync()` is called  
   **Then** Fighter, Wizard, Rogue, Cleric, and Ranger are all present with `IsAvailable = true`

7. **Given** the `SeedReferenceData` migration has been applied  
   **When** `ICharacterRaceRepository.GetAllAsync()` is called  
   **Then** Human, Elf, Dwarf, Halfling, and Half-Orc are all present with `IsAvailable = true`

8. **Given** a `Weapon` entity is saved via the base `IItemRepository`  
   **When** queried as `IQueryable<Item>` from `DbContext.Items`  
   **Then** the `ItemType` discriminator column is `"Weapon"` and derived fields are populated

9. **Given** a `Weapon`, `Armor`, `Spell`, and `Misc` item are saved  
   **When** queried as `DbContext.Items.OfType<Weapon>()`  
   **Then** only the `Weapon` entity is returned

### Edge cases

1. **Given** a `PlayerCharacter` entity referencing a non-existent `CharacterClassId`  
   **When** `AddAsync` is called and `SaveChangesAsync` is invoked  
   **Then** a database FK constraint violation exception is thrown

2. **Given** two `CharacterClass` entities with the same `Name`  
   **When** both are persisted  
   **Then** a unique constraint violation exception is thrown

3. **Given** an entity is added and `SaveChangesAsync` is called  
   **When** `UpdatedAt` is inspected immediately after a subsequent update  
   **Then** `UpdatedAt` is strictly greater than `CreatedAt`

4. **Given** a `CharacterSheet` linked to a `PlayerCharacter`  
   **When** a second `CharacterSheet` for the same `PlayerCharacter` is inserted  
   **Then** a unique constraint violation is thrown (one sheet per character)

### Error / failure cases

1. **Given** `DATABASE_URL` is not configured  
   **When** `AddInfrastructure` is called  
   **Then** an `InvalidOperationException` (or equivalent) is thrown at startup before any request is served

2. **Given** a `Campaign` with at least one `CampaignPlayer` with `EnrollmentStatus = Accepted`  
   **When** `DeleteAsync` is called on the campaign  
   **Then** the repository throws (or the FK cascade is configured to prevent orphaned `CampaignPlayer` rows — behaviour must be documented and tested)

---

## Acceptance Criteria

### Functional
- [ ] `dotnet ef migrations add InitialCreate` produces a valid migration covering all entities listed in scope
- [ ] `dotnet ef migrations add SeedReferenceData` produces seed inserts for `CharacterClass` (Fighter/Wizard/Rogue/Cleric/Ranger) and `CharacterRace` (Human/Elf/Dwarf/Halfling/Half-Orc), all `IsAvailable = true`
- [ ] All entities have correct FK constraints and database-level indexes
- [ ] `DungeonMaster.Core` has zero references to any EF Core NuGet package (verified by `dotnet build` output and package audit)
- [ ] `AddInfrastructure` registers `DbContext` as Scoped and all repository implementations as Scoped
- [ ] `MigrateAsync()` is called at startup in `Development` environment; a comment in `Program.cs` marks the manual-only gate for `Production`
- [ ] `UpdatedAt` is automatically updated by the `SaveChanges` override without callers needing to set it
- [ ] Danny's tests all pass

### Non-functional
- [ ] Response time: repository operations complete in < 100 ms on SQLite in-memory (test environment)
- [ ] Security: connection string sourced from `DATABASE_URL` env var — never hardcoded in source
- [ ] No `[Column]`, `[Table]`, `[Key]`, or other EF data annotation attributes on any entity in `DungeonMaster.Core`

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios (SQLite in-memory) | Spec approved |
| Rory | Implement `DungeonMasterDbContext`, `EfRepository<T>`, entity configs, migrations, `AddInfrastructure` | Danny's tests |
| Clara | N/A | — |
| Missy | N/A | — |
| River | Verify `DATABASE_URL` wiring in Docker Compose; confirm migration strategy in prod docs | Rory's implementation |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values (connection strings, magic GUIDs, table names)
- [ ] SOLID principles respected — `EfRepository<T>` is thin; entity configs are in separate `IEntityTypeConfiguration<T>` classes
- [ ] `DungeonMaster.Core` has zero EF Core references
- [ ] EF Core migrations created and tested
- [ ] GitHub issue closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
| Variable | Description | Example value |
|---|---|---|
| `DATABASE_URL` | PostgreSQL connection string | `Host=localhost;Database=dungeonmaster;Username=dm;Password=secret` |

### Docker / Compose changes
- Add `DATABASE_URL` environment variable to the `api` service in `docker-compose.pi.yml`
- Ensure the `postgres` service (or external Postgres instance) is reachable from the `api` container before startup

### Migration strategy
- **Development:** `MigrateAsync()` called at startup in `Program.cs` under `if (app.Environment.IsDevelopment())` guard
- **Production (Pi 5):** Migrations are applied manually via `dotnet ef database update` before deploying a new image. A CI job should output a diff of pending migrations to the PR description to prompt the operator. **Never run `MigrateAsync()` automatically in Production.**
