# Feature Spec: Enemy System

| Field | Value |
|---|---|
| **Feature** | Enemy System |
| **Issue** | [#19](https://github.com/becauseimclever/DungeonMaster/issues/19) |
| **Status** | Draft |
| **Author** | The Doctor |
| **Date** | 2026-04-05 |

---

## Overview

### What it does
Creates the Enemy System for Gallanthia: a catalog of enemies with combat stats, abilities, and loot tables, plus encounter orchestration in campaigns. The AI DM can spawn encounters via Spec #15 actions, while the Human DM retains full override authority. Autopilot mode allows AI to resolve enemy turns automatically; when off, each enemy turn requires Human DM approval. Integrates with Spec #6 (items/loot), Spec #13 (narrative), Spec #15 (AI actions), and Spec #16 (dice for attack/damage rolls).

### Why it's needed
Campaigns need structured adversaries, encounter tracking, and loot outcomes that are consistent across the bot, API, and UI. This spec defines the core entities, interfaces, and endpoints to make encounters repeatable, auditable, and Human DM controllable.

### Out of scope
- Player attack rolls, turn order, and action economy (Spec #21 Battle System)
- Player HP tracking and character sheet state (Spec #9 Character Sheet)
- Initiative system (Spec #21 Battle System)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Core` — Enemy, Encounter entities; CQRS interfaces
- [x] `DungeonMaster.Infrastructure` — EF Core mappings, repositories, migrations
- [x] `DungeonMaster.Api` — enemy/encounter endpoints
- [x] `DungeonMaster.Bot` — `/encounter` commands
- [x] `DungeonMaster.Web` — enemy catalog and encounter monitoring UI

### Integration points
- **Spec #6 (Item Catalog):** `LootEntry.ItemId` FK references `Item.Id`
- **Spec #13 (Narrative Engine):** encounter narration and AI proposals
- **Spec #15 (AI Action System):** SpawnEncounterAction fulfillment + new EnemyBehavior/DefeatEnemy actions
- **Spec #16 (Dice Engine):** attack and damage rolls use DiceExpression
- **Spec #14 (Location Engine):** `Encounter.LocationNodeId` optional FK
- **Spec #17 (Image Management):** `Enemy.ImageId` stub for stored image

---

## Domain Model

### BaseEntity
All entities inherit `BaseEntity` with `Id`, `CreatedAt`, and `UpdatedAt`.

### Entities

#### `Enemy`
- `Name` (string, required)
- `Description` (string, markdown, required)
- `ChallengeRating` (decimal, required)
- `MaxHitPoints` (int, required)
- `ArmorClass` (int, required)
- `Speed` (int, required)
- `ImageId` (Guid?, nullable, Spec #17)
- `CombatStats` (owned value object)
- `Abilities` (ICollection<EnemyAbility>)
- `LootTable` (LootTable navigation)

#### `CombatStats` *(owned value object — no separate table)*
- `Strength` (int, 1–20)
- `Dexterity` (int, 1–20)
- `Constitution` (int, 1–20)
- `Intelligence` (int, 1–20)
- `Wisdom` (int, 1–20)
- `Charisma` (int, 1–20)

#### `EnemyAbility`
- `EnemyId` (Guid FK)
- `Name` (string, required)
- `Description` (string, markdown, required)
- `AttackBonus` (int?, optional)
- `DamageExpression` (string?, DiceExpression format from Spec #16)
- `DamageType` (string?, optional)
- `IsPassive` (bool)

#### `LootTable`
- `EnemyId` (Guid FK, unique)
- `Entries` (ICollection<LootEntry>)

#### `LootEntry`
- `LootTableId` (Guid FK)
- `ItemId` (Guid FK to Items)
- `DropChance` (decimal 0.0–1.0)
- `MinQuantity` (int, default 1)
- `MaxQuantity` (int, default 1)

#### `Encounter`
- `CampaignId` (Guid FK)
- `LocationNodeId` (Guid? FK, optional)
- `Status` (EncounterStatus enum)
- `StartedAt` (DateTime UTC)
- `EndedAt` (DateTime? UTC)
- `Enemies` (ICollection<EncounterEnemy>)

#### `EncounterEnemy`
- `EncounterId` (Guid FK)
- `EnemyId` (Guid FK)
- `CurrentHitPoints` (int)
- `IsDefeated` (bool, default false)

### Enums

#### `EncounterStatus`
- `Pending`
- `Active`
- `Completed`
- `Fled`

### Records

```csharp
public record LootResult(Guid ItemId, string ItemName, int Quantity);
```

---

## AI Action System Extension *(Spec #15 fulfillment)*

### SpawnEncounterAction
- **Handler behavior:**
  1. Create `Encounter` and `EncounterEnemy` rows.
  2. Set `Encounter.Status = Active`, `StartedAt = UtcNow`.
  3. Post Discord encounter message (enemy list, HP, AC, location).

### New action types
- `EnemyBehaviorAction` — AI decides enemy turn and proposed action.
- `DefeatEnemyAction` — mark defeated and trigger loot roll.

### Autopilot mode
- **On:** AI resolves all enemy turns automatically; results posted to Discord.
- **Off:** Each enemy turn is proposed and requires Human DM approval before execution.

---

## Service Interfaces (CQRS)

```csharp
public interface IEnemyService
{
    Task<IReadOnlyList<Enemy>> GetEnemiesAsync(CancellationToken ct = default);
    Task<Enemy?> GetEnemyAsync(Guid id, CancellationToken ct = default);
    Task<Enemy> CreateEnemyAsync(Enemy enemy, CancellationToken ct = default);
    Task<Enemy> UpdateEnemyAsync(Enemy enemy, CancellationToken ct = default);
    Task DeleteEnemyAsync(Guid id, CancellationToken ct = default);
    Task SetEnemyImageAsync(Guid enemyId, Guid imageId, CancellationToken ct = default);
}

public interface IEncounterService
{
    Task<Encounter> StartEncounterAsync(Guid campaignId, IReadOnlyList<Guid> enemyIds, CancellationToken ct = default);
    Task<Encounter?> GetActiveEncounterAsync(Guid campaignId, CancellationToken ct = default);
    Task DefeatEnemyAsync(Guid encounterEnemyId, CancellationToken ct = default);
    Task EndEncounterAsync(Guid encounterId, CancellationToken ct = default);
    Task<IReadOnlyList<LootResult>> RollLootAsync(Guid encounterId, CancellationToken ct = default);
}
```

---

## API Contract *(Rory)*

### Endpoints

- `GET /api/enemies` — **RequirePlayer**
- `POST /api/enemies` — **RequireDungeonMaster**
- `PUT /api/enemies/{id}` — **RequireDungeonMaster**
- `DELETE /api/enemies/{id}` — **RequireDungeonMaster**

- `GET /api/enemies/{id}/loot-table` — **RequireDungeonMaster**
- `PUT /api/enemies/{id}/loot-table` — **RequireDungeonMaster**

- `POST /api/encounters` — **RequireDungeonMaster**
- `GET /api/encounters/{campaignId}/active` — **RequirePlayer**
- `POST /api/encounters/{id}/defeat-enemy/{enemyId}` — **RequireDungeonMaster**
- `POST /api/encounters/{id}/end` — **RequireDungeonMaster**

### Notes
- Only one active encounter per campaign. Creating a new encounter while one is active returns `409 Conflict`.
- `POST /api/encounters/{id}/defeat-enemy/{enemyId}` triggers `DefeatEnemyAsync` and loot roll.
- `POST /api/encounters/{id}/end` sets `Status = Fled` and `EndedAt = UtcNow`.

---

## Discord Commands *(Rory — Bot Layer)*

### `/encounter start`
- **Auth:** RequireDungeonMaster
- **Behavior:** Starts encounter at current location with named enemies or random selection from location defaults. Posts encounter summary.

### `/encounter status`
- **Auth:** RequirePlayer
- **Behavior:** Shows active encounter enemy list with HP bars and defeated markers.

### `/encounter flee`
- **Auth:** RequireDungeonMaster
- **Behavior:** Ends encounter immediately with `Fled` status and posts narrative message.

---

## Management UI (Blazor) *(Clara)*

### Enemy catalog page
- List, create, edit enemies.
- Image picker integrates with Spec #17.

### Loot table builder
- Drag/drop item list.
- Drop chance sliders and quantity range fields.

### Campaign dashboard
- Active encounter panel (read-only monitor): enemy list, HP bars, status.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

1. **Enemy CRUD:** Create enemy with valid CombatStats and abilities; fetch returns same values.
2. **Loot roll:** LootTable with DropChance=1.0 always yields items; DropChance=0.0 never yields items.
3. **SpawnEncounterAction:** Dispatch action creates Active encounter with EncounterEnemies at MaxHitPoints.
4. **DefeatEnemyAction:** Marks EncounterEnemy defeated and returns LootResult list.
5. **Autopilot off:** EnemyBehaviorAction requires DM approval before execution.
6. **Flee:** `/encounter flee` ends encounter with Status=Fled and EndedAt set.
