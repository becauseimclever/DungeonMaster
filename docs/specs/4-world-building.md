# Feature Spec: World Building — Configure the World for the AI Dungeon Master

| Field | Value |
|---|---|
| **Feature** | World Building — Configure the World for the AI Dungeon Master |
| **Issue** | [#4](https://github.com/becauseimclever/DungeonMaster/issues/4) |
| **Status** | Approved |
| **Author** | Fortinbra |
| **Date** | 2025-01-21 |

---

## Overview

### What it does
Provides a management UI and API for configuring the fantasy world of Gallanthia. The human Dungeon Master defines the world context, regions, factions, NPCs, and player characters that the AI (Ollama) uses to generate narrative and adjudicate game sessions.

### Why it's needed
The AI Dungeon Master requires rich, structured context to generate coherent, immersive narratives. Without world-building data, Ollama has no knowledge of the setting, characters, or relationships. This feature establishes the data foundation for all AI-driven storytelling.

### Out of scope
- Actual AI narrative generation (Missy's domain, future spec)
- Discord integration or slash commands (future spec)
- Session management (linking PCs to active sessions — future spec)
- Discord user lookup/linking (placeholder in this spec, full implementation in future spec)
- Map visualizations or region relationship graphs (potential future enhancement)
- Import/export of world data (potential future enhancement)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — CRUD REST endpoints for world entities under `/api/world/`
- [x] `DungeonMaster.Web` — list/detail pages for World, Regions, Factions, NPCs, Player Characters
- [ ] `DungeonMaster.Bot` — not touched in this spec
- [x] `DungeonMaster.Core` — domain entities (`World`, `Region`, `Faction`, `Npc`, `PlayerCharacter`), repository interfaces, CQRS handlers
- [x] `DungeonMaster.Infrastructure` — EF Core repositories, DbContext configuration, migrations
- [x] `DungeonMaster.Shared` — DTOs for all world entities

### New interfaces in `DungeonMaster.Core`
- `IWorldRepository` — singleton pattern, `GetWorldAsync()`, `UpdateWorldAsync()`
- `IRegionRepository` — full CRUD for regions
- `IFactionRepository` — full CRUD for factions
- `INpcRepository` — full CRUD for NPCs, query by faction
- `IPlayerCharacterRepository` — full CRUD for PCs, query by region or Discord user (placeholder)

### Data flow

```
User edits Region "The Blighted Marshes" in UI
  → RegionDetail.razor.cs SaveAsync()
  → HttpClient PUT /api/world/regions/{id} { name, description, terrainType, ... }
  → Api RegionsController.UpdateRegion()
  → Core UpdateRegionCommandHandler.HandleAsync()
  → Core IRegionRepository.UpdateAsync()
  → Infrastructure RegionRepository → EF Core → Postgres
  → 200 OK with updated RegionDto
  → UI re-renders detail view with success message
```

AI narrative query (future spec, context only):
```
Ollama prompt construction
  → Missy retrieves World.CreationLore
  → Missy retrieves all Regions with current political status
  → Missy retrieves all Factions with relationships
  → Missy retrieves NPCs in current location
  → Missy retrieves active PCs with backstories
  → Constructs system prompt with all world context
  → Sends to Ollama for narrative generation
```

### Integration points with existing systems
- **UI Shell (Spec #3)**: World Building section appears in left nav under "World Building" with sub-items
- **Future Ollama Integration**: All world entities are read by Missy and fed into Ollama prompts as system context
- **Future Session Management**: Player Characters will be linked to active sessions
- **Future Discord Integration**: Player Characters will link to Discord users via Discord ID

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/world`
- **Auth:** Bearer token
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "id": "guid",
    "name": "string — world name",
    "description": "string — world description",
    "toneMood": "string — comma-separated descriptors (e.g., grim, hopeful, mythic)",
    "creationLore": "string — free-text markdown, fed to Ollama as system context"
  }
  ```
- **Error responses:** `401 Unauthorized`, `404 Not Found` (if world not initialized)

#### `PUT /api/world`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string — world name",
    "description": "string — world description",
    "toneMood": "string — comma-separated descriptors",
    "creationLore": "string — markdown text"
  }
  ```
- **Response body (200):**
  ```json
  {
    "id": "guid",
    "name": "string",
    "description": "string",
    "toneMood": "string",
    "creationLore": "string"
  }
  ```
- **Error responses:** `400 Bad Request` (validation), `401 Unauthorized`

#### `GET /api/world/regions`
- **Auth:** Bearer token
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "regions": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "terrainType": "string — e.g., forest, desert, mountain, plains, swamp",
        "politicalStatus": "string — e.g., stable, in conflict, occupied, abandoned",
        "connectedRegionIds": ["guid", "guid"]
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/world/regions/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single region object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/world/regions`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string",
    "terrainType": "string",
    "politicalStatus": "string",
    "connectedRegionIds": ["guid"]
  }
  ```
- **Response body (201):** Created region object with assigned `id`
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/world/regions/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated region object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/world/regions/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`, `409 Conflict` (if region has PCs or NPCs)

#### `GET /api/world/factions`
- **Auth:** Bearer token
- **Response body (200):**
  ```json
  {
    "factions": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "alignmentTendency": "string — e.g., lawful good, chaotic neutral, neutral evil",
        "relationships": [
          {
            "factionId": "guid",
            "factionName": "string",
            "relationship": "string — friendly / neutral / hostile"
          }
        ],
        "notableNpcIds": ["guid"]
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/world/factions/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single faction object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/world/factions`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string",
    "alignmentTendency": "string",
    "relationships": [
      { "factionId": "guid", "relationship": "string" }
    ]
  }
  ```
- **Response body (201):** Created faction object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/world/factions/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated faction object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/world/factions/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`, `409 Conflict` (if faction has NPCs)

#### `GET /api/world/npcs`
- **Auth:** Bearer token
- **Query params:** `?factionId=guid` (optional filter)
- **Response body (200):**
  ```json
  {
    "npcs": [
      {
        "id": "guid",
        "name": "string",
        "factionId": "guid | null",
        "factionName": "string | null",
        "personalityTraits": "string — comma-separated or free text",
        "motivations": "string",
        "currentLocationId": "guid — region ID",
        "currentLocationName": "string",
        "relationshipToPcs": "string — free text describing PC relationships"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/world/npcs/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single NPC object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/world/npcs`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "factionId": "guid | null",
    "personalityTraits": "string",
    "motivations": "string",
    "currentLocationId": "guid",
    "relationshipToPcs": "string"
  }
  ```
- **Response body (201):** Created NPC object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/world/npcs/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated NPC object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/world/npcs/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `GET /api/world/playercharacters`
- **Auth:** Bearer token
- **Query params:** `?regionId=guid` (optional filter)
- **Response body (200):**
  ```json
  {
    "playerCharacters": [
      {
        "id": "guid",
        "name": "string",
        "race": "string — e.g., human, elf, dwarf",
        "class": "string — e.g., fighter, wizard, rogue",
        "level": "integer",
        "backstory": "string — markdown text",
        "currentRegionId": "guid",
        "currentRegionName": "string",
        "discordUserId": "string | null — Discord snowflake ID"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/world/playercharacters/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single PC object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/world/playercharacters`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "race": "string",
    "class": "string",
    "level": "integer",
    "backstory": "string",
    "currentRegionId": "guid",
    "discordUserId": "string | null"
  }
  ```
- **Response body (201):** Created PC object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/world/playercharacters/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated PC object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/world/playercharacters/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `World` | `Id` | `uuid` | N | PK, singleton (only one row) |
| `World` | `Name` | `varchar(200)` | N | |
| `World` | `Description` | `text` | Y | |
| `World` | `ToneMood` | `varchar(500)` | Y | Comma-separated descriptors |
| `World` | `CreationLore` | `text` | Y | Markdown, fed to Ollama |
| `Regions` | `Id` | `uuid` | N | PK |
| `Regions` | `Name` | `varchar(200)` | N | |
| `Regions` | `Description` | `text` | Y | |
| `Regions` | `TerrainType` | `varchar(100)` | Y | |
| `Regions` | `PoliticalStatus` | `varchar(100)` | Y | |
| `RegionConnections` | `RegionId` | `uuid` | N | FK to Regions.Id |
| `RegionConnections` | `ConnectedRegionId` | `uuid` | N | FK to Regions.Id |
| `Factions` | `Id` | `uuid` | N | PK |
| `Factions` | `Name` | `varchar(200)` | N | |
| `Factions` | `Description` | `text` | Y | |
| `Factions` | `AlignmentTendency` | `varchar(100)` | Y | |
| `FactionRelationships` | `FactionId` | `uuid` | N | FK to Factions.Id |
| `FactionRelationships` | `RelatedFactionId` | `uuid` | N | FK to Factions.Id |
| `FactionRelationships` | `Relationship` | `varchar(50)` | N | friendly/neutral/hostile |
| `Npcs` | `Id` | `uuid` | N | PK |
| `Npcs` | `Name` | `varchar(200)` | N | |
| `Npcs` | `FactionId` | `uuid` | Y | FK to Factions.Id |
| `Npcs` | `PersonalityTraits` | `text` | Y | |
| `Npcs` | `Motivations` | `text` | Y | |
| `Npcs` | `CurrentLocationId` | `uuid` | Y | FK to Regions.Id |
| `Npcs` | `RelationshipToPcs` | `text` | Y | |
| `PlayerCharacters` | `Id` | `uuid` | N | PK |
| `PlayerCharacters` | `Name` | `varchar(200)` | N | |
| `PlayerCharacters` | `Race` | `varchar(100)` | N | |
| `PlayerCharacters` | `Class` | `varchar(100)` | N | |
| `PlayerCharacters` | `Level` | `integer` | N | |
| `PlayerCharacters` | `Backstory` | `text` | Y | Markdown |
| `PlayerCharacters` | `CurrentRegionId` | `uuid` | Y | FK to Regions.Id |
| `PlayerCharacters` | `DiscordUserId` | `varchar(50)` | Y | Discord snowflake ID |

**Migration name:** `AddWorldBuildingEntities`

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface IWorldRepository
{
    Task<World> GetWorldAsync(CancellationToken ct = default);
    Task<World> UpdateWorldAsync(World world, CancellationToken ct = default);
}

public interface IRegionRepository
{
    Task<IReadOnlyList<Region>> GetAllAsync(CancellationToken ct = default);
    Task<Region?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Region> CreateAsync(Region region, CancellationToken ct = default);
    Task<Region> UpdateAsync(Region region, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IFactionRepository
{
    Task<IReadOnlyList<Faction>> GetAllAsync(CancellationToken ct = default);
    Task<Faction?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Faction> CreateAsync(Faction faction, CancellationToken ct = default);
    Task<Faction> UpdateAsync(Faction faction, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface INpcRepository
{
    Task<IReadOnlyList<Npc>> GetAllAsync(Guid? factionId = null, CancellationToken ct = default);
    Task<Npc?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Npc> CreateAsync(Npc npc, CancellationToken ct = default);
    Task<Npc> UpdateAsync(Npc npc, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IPlayerCharacterRepository
{
    Task<IReadOnlyList<PlayerCharacter>> GetAllAsync(Guid? regionId = null, CancellationToken ct = default);
    Task<PlayerCharacter?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PlayerCharacter> CreateAsync(PlayerCharacter pc, CancellationToken ct = default);
    Task<PlayerCharacter> UpdateAsync(PlayerCharacter pc, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **World Building section in NavMenu** (from spec #3) expands to show:
  - World (singleton edit page)
  - Regions (list + detail)
  - Factions (list + detail)
  - NPCs (list + detail)
  - Player Characters (list + detail)

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `WorldEdit` | `Pages/WorldBuilding/WorldEdit.razor` / `.razor.cs` | Edit world singleton (name, description, tone, lore) |
| `RegionList` | `Pages/WorldBuilding/RegionList.razor` / `.razor.cs` | List all regions with search/filter |
| `RegionDetail` | `Pages/WorldBuilding/RegionDetail.razor` / `.razor.cs` | Create/edit region |
| `FactionList` | `Pages/WorldBuilding/FactionList.razor` / `.razor.cs` | List all factions with search/filter |
| `FactionDetail` | `Pages/WorldBuilding/FactionDetail.razor` / `.razor.cs` | Create/edit faction and relationships |
| `NpcList` | `Pages/WorldBuilding/NpcList.razor` / `.razor.cs` | List all NPCs with faction filter |
| `NpcDetail` | `Pages/WorldBuilding/NpcDetail.razor` / `.razor.cs` | Create/edit NPC |
| `PlayerCharacterList` | `Pages/WorldBuilding/PlayerCharacterList.razor` / `.razor.cs` | List all PCs with region filter |
| `PlayerCharacterDetail` | `Pages/WorldBuilding/PlayerCharacterDetail.razor` / `.razor.cs` | Create/edit PC |
| `MarkdownPreview` | `Shared/MarkdownPreview.razor` / `.razor.cs` | Reusable markdown preview component (textarea + preview pane) |

### Theme / styling requirements
- Use `var(--color-primary)` for action buttons (Save, Create)
- Use `var(--color-text-muted)` for placeholder text and labels
- Use `var(--spacing-md)` for form field spacing
- Use `var(--border-radius)` for input and card borders
- Use `var(--shadow-sm)` for list item cards
- List pages: card-based layout with hover effect (elevation via `var(--shadow-md)`)
- Detail pages: two-column form layout on desktop, single-column on mobile

### User interaction flow

#### World Edit Flow
1. User clicks "World Building" → "World" in left nav
2. `WorldEdit.razor` loads via `GET /api/world`
3. User edits name, description, tone/mood, creation lore (markdown textarea with preview)
4. User clicks Save → `PUT /api/world`
5. Success message displayed, page remains in edit mode

#### Region CRUD Flow
1. User clicks "Regions" in left nav → `RegionList.razor` loads via `GET /api/world/regions`
2. User clicks "Create Region" button → navigates to `/worldbuilding/regions/new`
3. User fills form (name, description, terrain type dropdown, political status dropdown, connected regions multi-select)
4. User clicks Save → `POST /api/world/regions` → navigates back to list with success message
5. User clicks a region in the list → navigates to `/worldbuilding/regions/{id}`
6. User edits fields, clicks Save → `PUT /api/world/regions/{id}` → success message
7. User clicks Delete → confirmation modal → `DELETE /api/world/regions/{id}` → navigates back to list

#### Faction CRUD Flow (same pattern as Region)
1. List → Detail → Create/Edit → Delete with confirmation
2. Faction detail page includes relationship editor: select another faction from dropdown, choose friendly/neutral/hostile, add to list
3. Relationships displayed as tags with remove button

#### NPC CRUD Flow
1. List with faction filter dropdown
2. Detail page includes faction dropdown, personality traits textarea, motivations textarea, current location (region) dropdown, relationship to PCs textarea

#### Player Character CRUD Flow
1. List with region filter dropdown
2. Detail page includes name, race dropdown, class dropdown, level number input, backstory markdown textarea, current region dropdown, Discord user ID input (read-only placeholder text: "Discord linking coming soon")

#### Unsaved Changes Warning
1. User edits any field in a detail page
2. User navigates away without saving
3. Browser shows "You have unsaved changes. Are you sure you want to leave?" confirmation dialog

---

## NLP / AI Behaviour *(Missy)*

### Trigger
This spec does not trigger AI behaviour directly. Missy will consume this data in a future spec when generating narrative.

### Context sent to Ollama
When Missy constructs a narrative prompt (future spec), she will query:
- `GET /api/world` — world tone, mood, creation lore → included in system prompt as foundational context
- `GET /api/world/regions` — all regions → current location context
- `GET /api/world/factions` — all factions + relationships → political landscape context
- `GET /api/world/npcs?factionId={...}` — NPCs in relevant faction → character context
- `GET /api/world/playercharacters` — active PCs → player character context for personalized narrative

### Expected behaviour
N/A for this spec — world data is authored by the human DM, not AI-generated.

### Edge cases in AI behaviour
N/A for this spec.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** the World entity does not exist in the database  
   **When** `GET /api/world` is called  
   **Then** a default World is created and returned with `name: "Gallanthia"`, `description: null`, `toneMood: null`, `creationLore: null`

2. **Given** a World exists with `name: "Gallanthia"`  
   **When** a user updates it via `PUT /api/world` with `name: "New World", creationLore: "In the beginning..."`  
   **Then** the World is updated, `GET /api/world` returns the new values

3. **Given** no regions exist  
   **When** a user creates a region via `POST /api/world/regions` with `name: "The Blighted Marshes", terrainType: "swamp"`  
   **Then** the region is created with a new `id`, and `GET /api/world/regions` returns it in the list

4. **Given** two regions exist: Region A and Region B  
   **When** a user updates Region A via `PUT /api/world/regions/{idA}` and adds Region B's ID to `connectedRegionIds`  
   **Then** Region A's connections are updated, and `GET /api/world/regions/{idA}` includes Region B in `connectedRegionIds`

5. **Given** a faction "The Silver Hand" exists  
   **When** a user creates an NPC via `POST /api/world/npcs` with `name: "Sir Roderick", factionId: {silverHandId}`  
   **Then** the NPC is created, and `GET /api/world/npcs` returns it with `factionName: "The Silver Hand"`

6. **Given** a region "Capital City" exists  
   **When** a user creates a PC via `POST /api/world/playercharacters` with `name: "Lyra", currentRegionId: {capitalCityId}`  
   **Then** the PC is created, and `GET /api/world/playercharacters` returns it with `currentRegionName: "Capital City"`

7. **Given** an NPC detail page is loaded with unsaved edits  
   **When** the user navigates away  
   **Then** a browser confirmation dialog appears with "You have unsaved changes. Are you sure you want to leave?"

### Edge cases

1. **Given** a faction has 3 NPCs  
   **When** a user attempts to delete the faction via `DELETE /api/world/factions/{id}`  
   **Then** a `409 Conflict` response is returned with message "Cannot delete faction with associated NPCs"

2. **Given** a region has 2 PCs  
   **When** a user attempts to delete the region via `DELETE /api/world/regions/{id}`  
   **Then** a `409 Conflict` response is returned with message "Cannot delete region with associated PCs or NPCs"

3. **Given** a player character has `discordUserId: null`  
   **When** `GET /api/world/playercharacters/{id}` is called  
   **Then** the response includes `discordUserId: null`, and the UI displays placeholder text "Discord linking coming soon"

4. **Given** a user creates a faction "The Dark Brotherhood"  
   **When** they add a relationship to another faction "The Silver Hand" as "hostile"  
   **Then** `GET /api/world/factions` returns the relationship, and the UI displays a "hostile" tag

### Error / failure cases

1. **Given** a user is not authenticated  
   **When** they call `GET /api/world/regions`  
   **Then** a `401 Unauthorized` response is returned

2. **Given** a user attempts to create a region with an empty name  
   **When** `POST /api/world/regions` is called with `name: ""`  
   **Then** a `400 Bad Request` response is returned with validation error "Name is required"

3. **Given** a user attempts to update a non-existent region  
   **When** `PUT /api/world/regions/{invalidId}` is called  
   **Then** a `404 Not Found` response is returned

4. **Given** the database connection is lost  
   **When** `GET /api/world/regions` is called  
   **Then** a `500 Internal Server Error` response is returned, and the UI displays "Unable to load regions. Please try again."

---

## Acceptance Criteria

### Functional
- [ ] World singleton can be edited via UI and persists to database
- [ ] Regions can be created, edited, deleted, and listed
- [ ] Region connections can be added and removed
- [ ] Factions can be created, edited, deleted, and listed
- [ ] Faction relationships can be defined as friendly/neutral/hostile
- [ ] NPCs can be created, edited, deleted, and listed
- [ ] NPCs can be filtered by faction
- [ ] Player Characters can be created, edited, deleted, and listed
- [ ] PCs can be filtered by region
- [ ] Markdown preview works for World creation lore and PC backstory fields
- [ ] Unsaved changes warning appears when navigating away from edit pages
- [ ] Delete operations are blocked when entities have dependent data (e.g., faction with NPCs)

### Non-functional
- [ ] All components use code-behind pattern
- [ ] All API endpoints follow REST conventions and CQRS principles
- [ ] All validation errors return `400 Bad Request` with descriptive messages
- [ ] All unauthenticated requests return `401 Unauthorized`
- [ ] All markdown fields support basic markdown syntax (headings, lists, bold, italic, links)
- [ ] List pages render within 500ms with up to 100 entities
- [ ] Detail pages load within 300ms
- [ ] All forms use CSS custom properties for styling

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios (API + UI) | Spec approved |
| Rory | Implement all `/api/world/*` endpoints, domain entities, repositories, migrations | Danny's tests |
| Clara | Implement all World Building UI pages and components | Rory's API |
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
- [ ] EF Core migration created and tested for all world building tables
- [ ] World singleton entity can be retrieved and updated
- [ ] All CRUD operations work for Regions, Factions, NPCs, Player Characters
- [ ] Unsaved changes warning implemented and tested
- [ ] Dependent entity delete blocking (409 Conflict) implemented and tested
- [ ] GitHub issue [#4](https://github.com/becauseimclever/DungeonMaster/issues/4) closed and linked to merged PR

---

## Deployment Notes *(River)* — N/A

No infrastructure changes. Standard migration workflow applies.
