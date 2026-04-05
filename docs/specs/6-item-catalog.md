# Feature Spec: Item Catalog — Custom Items, Spells, Weapons, and Armor

| Field | Value |
|---|---|
| **Feature** | Item Catalog — Custom Items, Spells, Weapons, and Armor |
| **Issue** | [#6](https://github.com/becauseimclever/DungeonMaster/issues/6) |
| **Status** | Approved |
| **Author** | Fortinbra |
| **Date** | 2025-01-21 |

---

## Overview

### What it does
Provides a management UI and API for creating and managing a library of custom game items: weapons, armor, spells, and miscellaneous items. The human Dungeon Master defines items with type-specific properties. Items marked as `IsAvailable` can be introduced by the AI Dungeon Master during sessions.

### Why it's needed
The AI Dungeon Master needs a curated library of items to introduce as rewards, loot, or shop inventory during gameplay. Without structured item data, Ollama has no context for item properties, rarity, or mechanical effects. This feature establishes the item catalog foundation that enriches the game world with custom gear and magic.

### Out of scope
- Item ownership or inventory management (future Player/NPC inventory spec)
- Item pricing or economy (future enhancement)
- Import/export of item data (potential future enhancement)
- D&D 5e SRD item pre-seeding (manual entry for now, potential future enhancement)
- Attunement tracking (attunement is a property, but tracking which PCs are attuned is future spec)
- Crafting or item modification systems (future enhancement)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — CRUD REST endpoints under `/api/catalog/`
- [x] `DungeonMaster.Web` — list/detail pages for Weapons, Armor, Spells, Misc items
- [ ] `DungeonMaster.Bot` — not touched in this spec
- [x] `DungeonMaster.Core` — domain entities (`CatalogItem` base, `Weapon`, `Armor`, `Spell`, `MiscItem`), repository interfaces, CQRS handlers
- [x] `DungeonMaster.Infrastructure` — EF Core repositories (TPH or TPT pattern), DbContext configuration, migrations
- [x] `DungeonMaster.Shared` — DTOs for all item types

### New interfaces in `DungeonMaster.Core`
- `ICatalogItemRepository<T>` — generic CRUD for all item types
- `IWeaponRepository` — typed interface extending `ICatalogItemRepository<Weapon>`
- `IArmorRepository` — typed interface extending `ICatalogItemRepository<Armor>`
- `ISpellRepository` — typed interface extending `ICatalogItemRepository<Spell>`
- `IMiscItemRepository` — typed interface extending `ICatalogItemRepository<MiscItem>`
- `IAvailableItemsQuery` — read-only query for items with `IsAvailable=true`

### Data flow

```
User creates a Weapon "Flame Tongue Longsword"
  → WeaponDetail.razor.cs SaveAsync()
  → HttpClient POST /api/catalog/weapons { name, rarity, damageDice, damageType, ... }
  → Api WeaponsController.CreateWeapon()
  → Core CreateWeaponCommandHandler.HandleAsync()
  → Core IWeaponRepository.CreateAsync()
  → Infrastructure WeaponRepository → EF Core → Postgres (TPH: single CatalogItems table with Discriminator)
  → 201 Created with WeaponDto
  → UI navigates to detail page with success message
```

AI narrative query (future spec, context only):
```
Player defeats a dragon and receives loot
  → Missy queries GET /api/catalog/available?rarity=rare&type=weapon
  → Retrieves available weapons (IsAvailable=true) with rarity=rare
  → Selects "Flame Tongue Longsword" from results
  → Constructs narrative: "Among the dragon's hoard, you find a Flame Tongue Longsword..."
  → Adds item to player's inventory (future spec)
```

### Integration points with existing systems
- **UI Shell (Spec #3)**: "Item Catalog" section appears in left nav with sub-items (Weapons, Armor, Spells, Misc)
- **Future Ollama Integration**: Missy reads available items and selects appropriate items to introduce as loot or rewards
- **Future Inventory Management**: Items from catalog will be instantiated into player/NPC inventories

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/catalog/weapons`
- **Auth:** Bearer token
- **Query params:** `?rarity=Rare` (optional filter), `?search=flame` (optional name search)
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "weapons": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "rarity": "string — Common/Uncommon/Rare/VeryRare/Legendary/Artifact",
        "lore": "string — flavor text",
        "tags": "string — comma-separated",
        "isAvailable": "boolean",
        "damageDice": "string — e.g., 1d8, 2d6",
        "damageType": "string — e.g., slashing, piercing, fire",
        "properties": "string — comma-separated (e.g., Finesse, Versatile, Two-Handed)",
        "range": "string | null — e.g., 30/120 for ranged weapons",
        "requiresAttunement": "boolean"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/catalog/weapons/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single weapon object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/catalog/weapons`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string",
    "rarity": "string — enum",
    "lore": "string",
    "tags": "string",
    "isAvailable": "boolean",
    "damageDice": "string",
    "damageType": "string",
    "properties": "string",
    "range": "string | null",
    "requiresAttunement": "boolean"
  }
  ```
- **Response body (201):** Created weapon object with assigned `id`
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/catalog/weapons/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated weapon object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/catalog/weapons/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `GET /api/catalog/armor`
- **Auth:** Bearer token
- **Query params:** `?rarity=Uncommon`, `?search=plate`
- **Response body (200):**
  ```json
  {
    "armor": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "rarity": "string — enum",
        "lore": "string",
        "tags": "string",
        "isAvailable": "boolean",
        "armorClassBonus": "integer — e.g., 18 for plate armor",
        "armorType": "string — Light/Medium/Heavy/Shield",
        "maxDexBonus": "integer | null — e.g., 2 for medium armor",
        "stealthDisadvantage": "boolean",
        "requiresAttunement": "boolean"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/catalog/armor/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single armor object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/catalog/armor`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string",
    "rarity": "string",
    "lore": "string",
    "tags": "string",
    "isAvailable": "boolean",
    "armorClassBonus": "integer",
    "armorType": "string",
    "maxDexBonus": "integer | null",
    "stealthDisadvantage": "boolean",
    "requiresAttunement": "boolean"
  }
  ```
- **Response body (201):** Created armor object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/catalog/armor/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated armor object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/catalog/armor/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `GET /api/catalog/spells`
- **Auth:** Bearer token
- **Query params:** `?level=3`, `?school=evocation`, `?search=fireball`
- **Response body (200):**
  ```json
  {
    "spells": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "rarity": "string — enum",
        "lore": "string",
        "tags": "string",
        "isAvailable": "boolean",
        "spellLevel": "integer — 0 to 9",
        "school": "string — e.g., Evocation, Abjuration, Conjuration",
        "castingTime": "string — e.g., 1 action, 1 bonus action, 1 minute",
        "range": "string — e.g., 60 feet, Self, Touch",
        "components": "string — e.g., V, S, M (a pinch of sulfur)",
        "duration": "string — e.g., Instantaneous, 1 minute, Concentration up to 10 minutes",
        "concentration": "boolean",
        "higherLevelScaling": "string — description of effects when cast at higher levels",
        "classes": "string — comma-separated (e.g., Wizard, Sorcerer, Warlock)"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/catalog/spells/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single spell object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/catalog/spells`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string",
    "rarity": "string",
    "lore": "string",
    "tags": "string",
    "isAvailable": "boolean",
    "spellLevel": "integer",
    "school": "string",
    "castingTime": "string",
    "range": "string",
    "components": "string",
    "duration": "string",
    "concentration": "boolean",
    "higherLevelScaling": "string",
    "classes": "string"
  }
  ```
- **Response body (201):** Created spell object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/catalog/spells/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated spell object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/catalog/spells/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `GET /api/catalog/misc`
- **Auth:** Bearer token
- **Query params:** `?rarity=Legendary`, `?itemType=Wondrous`, `?search=bag`
- **Response body (200):**
  ```json
  {
    "miscItems": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "rarity": "string — enum",
        "lore": "string",
        "tags": "string",
        "isAvailable": "boolean",
        "itemType": "string — Wondrous/Consumable/Tool/Other",
        "charges": "integer | null — number of charges if applicable",
        "rechargeRule": "string | null — e.g., recharges 1d6+1 at dawn"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/catalog/misc/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single misc item object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/catalog/misc`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string",
    "rarity": "string",
    "lore": "string",
    "tags": "string",
    "isAvailable": "boolean",
    "itemType": "string",
    "charges": "integer | null",
    "rechargeRule": "string | null"
  }
  ```
- **Response body (201):** Created misc item object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/catalog/misc/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated misc item object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/catalog/misc/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `GET /api/catalog/available`
- **Auth:** Bearer token (used by Ollama integration, future spec)
- **Query params:** `?rarity=Rare`, `?type=weapon` (optional filters)
- **Response body (200):**
  ```json
  {
    "items": [
      {
        "id": "guid",
        "name": "string",
        "itemType": "string — weapon/armor/spell/misc",
        "rarity": "string",
        "description": "string"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

### Database schema changes

EF Core **Table-Per-Hierarchy (TPH)** approach recommended: single `CatalogItems` table with a `Discriminator` column.

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `CatalogItems` | `Id` | `uuid` | N | PK |
| `CatalogItems` | `Discriminator` | `varchar(50)` | N | Weapon/Armor/Spell/MiscItem |
| `CatalogItems` | `Name` | `varchar(200)` | N | |
| `CatalogItems` | `Description` | `text` | Y | |
| `CatalogItems` | `Rarity` | `varchar(50)` | N | Enum: Common/Uncommon/Rare/VeryRare/Legendary/Artifact |
| `CatalogItems` | `Lore` | `text` | Y | Flavor text |
| `CatalogItems` | `Tags` | `varchar(500)` | Y | Comma-separated |
| `CatalogItems` | `IsAvailable` | `boolean` | N | Defaults to true |
| **Weapon-specific columns** | | | | |
| `CatalogItems` | `DamageDice` | `varchar(50)` | Y | e.g., 1d8 |
| `CatalogItems` | `DamageType` | `varchar(50)` | Y | e.g., slashing, fire |
| `CatalogItems` | `Properties` | `varchar(500)` | Y | Comma-separated |
| `CatalogItems` | `Range` | `varchar(50)` | Y | e.g., 30/120 |
| `CatalogItems` | `RequiresAttunement` | `boolean` | Y | |
| **Armor-specific columns** | | | | |
| `CatalogItems` | `ArmorClassBonus` | `integer` | Y | |
| `CatalogItems` | `ArmorType` | `varchar(50)` | Y | Light/Medium/Heavy/Shield |
| `CatalogItems` | `MaxDexBonus` | `integer` | Y | |
| `CatalogItems` | `StealthDisadvantage` | `boolean` | Y | |
| **Spell-specific columns** | | | | |
| `CatalogItems` | `SpellLevel` | `integer` | Y | 0-9 |
| `CatalogItems` | `School` | `varchar(50)` | Y | |
| `CatalogItems` | `CastingTime` | `varchar(100)` | Y | |
| `CatalogItems` | `SpellRange` | `varchar(100)` | Y | |
| `CatalogItems` | `Components` | `varchar(500)` | Y | |
| `CatalogItems` | `Duration` | `varchar(100)` | Y | |
| `CatalogItems` | `Concentration` | `boolean` | Y | |
| `CatalogItems` | `HigherLevelScaling` | `text` | Y | |
| `CatalogItems` | `Classes` | `varchar(500)` | Y | Comma-separated |
| **MiscItem-specific columns** | | | | |
| `CatalogItems` | `ItemType` | `varchar(50)` | Y | Wondrous/Consumable/Tool/Other |
| `CatalogItems` | `Charges` | `integer` | Y | |
| `CatalogItems` | `RechargeRule` | `varchar(500)` | Y | |

**Migration name:** `AddItemCatalog`

**Note on TPH**: All item types share the same table. Type-specific columns are nullable and only populated for the relevant discriminator. EF Core filters queries by discriminator automatically.

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface ICatalogItemRepository<T> where T : CatalogItem
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<T> CreateAsync(T item, CancellationToken ct = default);
    Task<T> UpdateAsync(T item, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IWeaponRepository : ICatalogItemRepository<Weapon>
{
    Task<IReadOnlyList<Weapon>> SearchAsync(string? rarity = null, string? search = null, CancellationToken ct = default);
}

public interface IArmorRepository : ICatalogItemRepository<Armor>
{
    Task<IReadOnlyList<Armor>> SearchAsync(string? rarity = null, string? search = null, CancellationToken ct = default);
}

public interface ISpellRepository : ICatalogItemRepository<Spell>
{
    Task<IReadOnlyList<Spell>> SearchAsync(int? level = null, string? school = null, string? search = null, CancellationToken ct = default);
}

public interface IMiscItemRepository : ICatalogItemRepository<MiscItem>
{
    Task<IReadOnlyList<MiscItem>> SearchAsync(string? rarity = null, string? itemType = null, string? search = null, CancellationToken ct = default);
}

public interface IAvailableItemsQuery
{
    Task<IReadOnlyList<CatalogItemSummary>> GetAvailableItemsAsync(string? rarity = null, string? itemType = null, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **Item Catalog section in NavMenu** (from spec #3) expands to show:
  - Weapons (list + detail)
  - Armor (list + detail)
  - Spells (list + detail)
  - Misc (list + detail)

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `WeaponList` | `Pages/Catalog/WeaponList.razor` / `.razor.cs` | List all weapons with search/filter |
| `WeaponDetail` | `Pages/Catalog/WeaponDetail.razor` / `.razor.cs` | Create/edit weapon |
| `ArmorList` | `Pages/Catalog/ArmorList.razor` / `.razor.cs` | List all armor with search/filter |
| `ArmorDetail` | `Pages/Catalog/ArmorDetail.razor` / `.razor.cs` | Create/edit armor |
| `SpellList` | `Pages/Catalog/SpellList.razor` / `.razor.cs` | List all spells with search/filter |
| `SpellDetail` | `Pages/Catalog/SpellDetail.razor` / `.razor.cs` | Create/edit spell |
| `MiscItemList` | `Pages/Catalog/MiscItemList.razor` / `.razor.cs` | List all misc items with search/filter |
| `MiscItemDetail` | `Pages/Catalog/MiscItemDetail.razor` / `.razor.cs` | Create/edit misc item |
| `RarityBadge` | `Shared/RarityBadge.razor` / `.razor.cs` | Reusable component for displaying rarity with color coding |

### Theme / styling requirements
- Use `var(--color-primary)` for action buttons (Save, Create)
- Use `var(--color-text-muted)` for placeholder text and labels
- Use `var(--spacing-md)` for form field spacing
- Use `var(--border-radius)` for input and card borders
- Use `var(--shadow-sm)` for list item cards
- **Rarity color coding** (via `RarityBadge` component):
  - Common: neutral gray (`var(--color-text-muted)`)
  - Uncommon: green (`var(--color-success)`)
  - Rare: blue (`var(--color-primary)`)
  - Very Rare: purple (custom CSS var `--color-rarity-veryrare`)
  - Legendary: orange (`var(--color-warning)`)
  - Artifact: red (`var(--color-error)`)
- List pages: card-based layout with hover effect, rarity badge in top-right corner
- Detail pages: two-column form layout on desktop, single-column on mobile
- `IsAvailable` toggle: prominent switch in detail page header

### User interaction flow

#### Weapon CRUD Flow
1. User clicks "Item Catalog" → "Weapons" in left nav
2. `WeaponList.razor` loads via `GET /api/catalog/weapons`
3. User uses search box to filter by name or uses rarity dropdown to filter
4. User clicks "Create Weapon" button → navigates to `/catalog/weapons/new`
5. User fills form (name, description, rarity dropdown, lore, tags, damage dice, damage type, properties multi-select, range, requires attunement checkbox, IsAvailable toggle)
6. User clicks Save → `POST /api/catalog/weapons` → navigates back to list with success message
7. User clicks a weapon in the list → navigates to `/catalog/weapons/{id}`
8. User edits fields, clicks Save → `PUT /api/catalog/weapons/{id}` → success message
9. User clicks Delete → confirmation modal → `DELETE /api/catalog/weapons/{id}` → navigates back to list

#### Armor CRUD Flow (same pattern as Weapon)
1. List → Detail → Create/Edit → Delete with confirmation
2. Detail page includes AC bonus number input, armor type dropdown, max Dex bonus number input, stealth disadvantage checkbox, requires attunement checkbox

#### Spell CRUD Flow
1. List with spell level and school filter dropdowns
2. Detail page includes all spell-specific fields: level (0-9 dropdown), school dropdown, casting time input, range input, components input (V/S/M with material description), duration input, concentration checkbox, higher-level scaling textarea, classes multi-select

#### Misc Item CRUD Flow
1. List with item type filter dropdown
2. Detail page includes item type dropdown, charges number input, recharge rule input

#### Bulk IsAvailable Toggle (future enhancement — not in this spec)
Future enhancement: multi-select checkboxes in list view with "Enable Selected" / "Disable Selected" bulk actions. This spec implements only single-item toggle in detail page.

#### Unsaved Changes Warning
1. User edits any field in a detail page
2. User navigates away without saving
3. Browser shows "You have unsaved changes. Are you sure you want to leave?" confirmation dialog

---

## NLP / AI Behaviour *(Missy)* — N/A

No Ollama integration in this spec. Missy will consume item data in a future spec when generating loot or introducing items as rewards.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** no weapons exist  
   **When** a user creates a weapon via `POST /api/catalog/weapons` with `name: "Flame Tongue", damageDice: "1d8", damageType: "slashing", rarity: "Rare"`  
   **Then** the weapon is created with a new `id`, and `GET /api/catalog/weapons` returns it in the list

2. **Given** a weapon exists with `isAvailable: true`  
   **When** a user updates it via `PUT /api/catalog/weapons/{id}` with `isAvailable: false`  
   **Then** the weapon is updated, and `GET /api/catalog/available` does NOT include it

3. **Given** a spell exists with `spellLevel: 3, school: "Evocation"`  
   **When** `GET /api/catalog/spells?level=3&school=Evocation` is called  
   **Then** the spell is included in the results

4. **Given** an armor exists with `rarity: "Legendary"`  
   **When** `GET /api/catalog/armor?rarity=Legendary` is called  
   **Then** the armor is included in the results

5. **Given** a misc item exists with `itemType: "Wondrous", charges: 3`  
   **When** `GET /api/catalog/misc/{id}` is called  
   **Then** the response includes `itemType: "Wondrous", charges: 3`

6. **Given** 5 weapons exist with `isAvailable: true` and 3 with `isAvailable: false`  
   **When** `GET /api/catalog/available?type=weapon` is called  
   **Then** only the 5 available weapons are returned

7. **Given** a weapon detail page is loaded with unsaved edits  
   **When** the user navigates away  
   **Then** a browser confirmation dialog appears with "You have unsaved changes. Are you sure you want to leave?"

### Edge cases

1. **Given** a user creates a weapon with `requiresAttunement: true`  
   **When** `GET /api/catalog/weapons/{id}` is called  
   **Then** `requiresAttunement: true` is returned

2. **Given** a spell exists with `concentration: true`  
   **When** `GET /api/catalog/spells/{id}` is called  
   **Then** `concentration: true` is returned

3. **Given** a misc item exists with `charges: null`  
   **When** `GET /api/catalog/misc/{id}` is called  
   **Then** `charges: null` is returned (optional field enforcement)

4. **Given** a user searches for weapons with `search: "flame"`  
   **When** `GET /api/catalog/weapons?search=flame` is called  
   **Then** all weapons with "flame" in the name (case-insensitive) are returned

5. **Given** a user filters spells by `level: 0` (cantrips)  
   **When** `GET /api/catalog/spells?level=0` is called  
   **Then** only cantrips are returned

### Error / failure cases

1. **Given** a user is not authenticated  
   **When** they call `GET /api/catalog/weapons`  
   **Then** a `401 Unauthorized` response is returned

2. **Given** a user attempts to create a weapon with an empty name  
   **When** `POST /api/catalog/weapons` is called with `name: ""`  
   **Then** a `400 Bad Request` response is returned with validation error "Name is required"

3. **Given** a user attempts to create a spell with `spellLevel: 10` (invalid)  
   **When** `POST /api/catalog/spells` is called  
   **Then** a `400 Bad Request` response is returned with validation error "Spell level must be between 0 and 9"

4. **Given** a user attempts to update a non-existent weapon  
   **When** `PUT /api/catalog/weapons/{invalidId}` is called  
   **Then** a `404 Not Found` response is returned

5. **Given** the database connection is lost  
   **When** `GET /api/catalog/weapons` is called  
   **Then** a `500 Internal Server Error` response is returned, and the UI displays "Unable to load weapons. Please try again."

6. **Given** a user attempts to create an armor with `rarity: "SuperUltraRare"` (invalid enum value)  
   **When** `POST /api/catalog/armor` is called  
   **Then** a `400 Bad Request` response is returned with validation error "Invalid rarity value"

---

## Acceptance Criteria

### Functional
- [ ] Weapons can be created, edited, deleted, and listed
- [ ] Armor can be created, edited, deleted, and listed
- [ ] Spells can be created, edited, deleted, and listed
- [ ] Misc items can be created, edited, deleted, and listed
- [ ] Search/filter works for all item types (by name, rarity, type-specific fields)
- [ ] `IsAvailable` toggle works and filters the `/api/catalog/available` query
- [ ] Rarity enum is enforced (invalid values rejected with 400)
- [ ] All type-specific fields are validated (e.g., spell level 0-9)
- [ ] Unsaved changes warning appears when navigating away from edit pages

### Non-functional
- [ ] All components use code-behind pattern
- [ ] All API endpoints follow REST conventions and CQRS principles
- [ ] EF Core TPH pattern used for catalog items (single table with Discriminator column)
- [ ] All validation errors return `400 Bad Request` with descriptive messages
- [ ] All unauthenticated requests return `401 Unauthorized`
- [ ] List pages render within 500ms with up to 200 items
- [ ] Detail pages load within 300ms
- [ ] All forms use CSS custom properties for styling
- [ ] Rarity badge component displays correct color coding for all rarity levels

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios (API + UI) | Spec approved |
| Rory | Implement all `/api/catalog/*` endpoints, domain entities (TPH model), repositories, migrations | Danny's tests |
| Clara | Implement all Item Catalog UI pages and components, `RarityBadge` component | Rory's API |
| Missy | N/A — data consumption is in future spec | — |
| River | N/A | — |
| Danny | Confirm all tests pass | Clara's implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All xUnit + bUnit tests passing
- [ ] Code reviewed and approved by The Doctor
- [ ] All Razor components use code-behind pattern
- [ ] All CSS uses custom properties only
- [ ] All repository interfaces defined in `DungeonMaster.Core`
- [ ] EF Core migration created and tested for `CatalogItems` table (TPH pattern)
- [ ] All CRUD operations work for all item types
- [ ] `IsAvailable` toggle works and filters `/api/catalog/available` correctly
- [ ] Rarity enum validation enforced (invalid values rejected)
- [ ] Spell level validation enforced (0-9 only)
- [ ] Unsaved changes warning implemented and tested
- [ ] `RarityBadge` component displays correct color coding
- [ ] GitHub issue [#6](https://github.com/becauseimclever/DungeonMaster/issues/6) closed and linked to merged PR

---

## Deployment Notes *(River)* — N/A

No infrastructure changes. Standard migration workflow applies.
