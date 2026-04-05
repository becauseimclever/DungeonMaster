# Feature Spec: Location Engine

| Field | Value |
|---|---|
| **Feature** | Location Engine |
| **Issue** | [#14](https://github.com/becauseimclever/DungeonMaster/issues/14) |
| **Status** | Draft |
| **Author** | The Doctor |
| **Date** | 2026-04-06 |

---

## Overview

### What it does
Governs how players move through the world of Gallanthia. Supports three distinct movement modes — overworld travel (between settlements), city navigation (districts, landmarks, buildings), and dungeon/building exploration (room-by-room) — all driven by Discord slash commands. Location state is persisted per campaign. AI-generated room descriptions are generated once on first visit, cached on the node, and Human DM editable.

### Why it's needed
Without a location engine, campaigns have no physical world to move through. Players need discoverable geography, navigable dungeons, and a persistent sense of place that survives bot restarts. The three-mode movement system matches real D&D play: overland travel, city exploration, and dungeon crawling each have distinct mechanics that require separate treatment.

### Out of scope
- Real-time map rendering or graphical maps (text/ASCII only)
- Procedural dungeon generation (Human DM creates rooms manually or via management UI)
- Weather or time-of-day systems (future spec)
- Fast travel or teleportation mechanics
- Multi-party split (one active location per campaign only)
- Mounts or vehicle travel mechanics
- World entities above `Region` (a single `World` singleton from Spec #4 is sufficient)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Core` — `ILocationEngine`, all location entities, `ILocationRepository`, `ICampaignLocationRepository`, movement domain logic
- [x] `DungeonMaster.Infrastructure` — EF Core entity configurations, `LocationRepository`, `CampaignLocationRepository`, migrations
- [x] `DungeonMaster.Api` — CRUD endpoints for regions, settlements, nodes, exits; campaign location endpoints
- [x] `DungeonMaster.Bot` — `/travel`, `/go`, `/move`, `/look`, `/search`, `/map` slash commands
- [x] `DungeonMaster.Web` — world map view, dungeon builder, location description editor, campaign tracker
- [x] `DungeonMaster.Shared` — location DTOs, movement command/result models

### New interfaces in `DungeonMaster.Core`
- `ILocationEngine` — all movement and location query operations; depends on `INarrativeEngine` (Spec #13)
- `ILocationRepository` — CRUD for all location entity types (Region, Settlement, District, Landmark, LocationNode, Exit)
- `ICampaignLocationRepository` — read/write `CampaignLocation` and `LocationDiscovery` records

### Location hierarchy

```
World (singleton — Spec #4)
└── Region
    └── Settlement (City / Town / Village / Outpost)
        ├── District
        │   └── Landmark (Inn / Tavern / Shop / Temple / Guild / Stable / Other)
        └── Building (standalone or within district — implemented as LocationNode)
            └── Room (LocationNode — self-referencing parent/child)
Dungeon / Ruin (standalone LocationNode tree — not attached to Settlement)
└── Level (LocationNode with type DungeonLevel)
    └── Room (LocationNode with type DungeonRoom)
        └── Exit (directional edge to another LocationNode)
```

`LocationNode` is a self-referencing entity covering Buildings, Dungeon Levels, Rooms, Ruins, and Wilderness areas. The upper-tier geography (Region, Settlement, District, Landmark) uses dedicated entities for clarity and query performance.

### Data flow

**Dungeon room-by-room movement:**
```
Player issues /move north
  → Bot command handler looks up active CampaignLocation (CurrentLocationNodeId)
  → Bot calls ILocationEngine.MoveAsync(campaignId, MoveCommand { Direction=North }, ct)
  → ILocationEngine queries GetAvailableExitsAsync → finds non-hidden Exit with Direction=North
  → Exit.IsLocked check: if locked and no required item → MovementResult { Success=false, FailureReason }
  → Exit.ToNodeId resolved → target LocationNode loaded
  → If LocationDiscovery record missing for (campaignId, ToNodeId):
      → INarrativeEngine.GenerateLocationDescriptionAsync(LocationContext) called
      → LocationNode.GeneratedDescription set and saved
      → LocationDiscovery record created
  → Else: cached LocationNode.GeneratedDescription used (no Ollama call)
  → CampaignLocation.CurrentLocationNodeId updated, LastMovedAt updated
  → MovementResult { Success=true, NewLocation=LocationSnapshot, NarrativeText }
  → Bot posts NarrativeText to campaign channel (via Narrative Engine approval flow from Spec #13)
```

**Overworld travel:**
```
Player issues /travel "Ironhold"
  → Bot calls ILocationEngine.MoveAsync(campaignId, MoveCommand { DestinationName="Ironhold" }, ct)
  → ILocationEngine resolves settlement by fuzzy name match
  → Checks IsDiscovered OR Human DM access grant → fails if undiscovered without grant
  → INarrativeEngine.GenerateSceneDescriptionAsync called (travel narrative — always fresh)
  → CampaignLocation.CurrentSettlementId updated
  → MovementResult with travel narrative
```

### Integration points with existing systems
- **Spec #13 (Narrative Engine)**: `ILocationEngine` depends on `INarrativeEngine` for first-visit room descriptions and travel narrative; both implement the Human DM approval flow
- **Spec #11 (EF Core)**: All new entities added to `DungeonMasterDbContext`; migrations extend the existing schema
- **Spec #7 (Campaign)**: `CampaignLocation` FK to `Campaign`; location commands validated against active campaign status
- **Spec #4 (World Building)**: `Region.WorldId` FK to the World singleton; world context fed to narrative generation

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/locations/regions`
- **Auth:** Bearer token
- **Response body (200):** `{ "regions": [{ "id": "guid", "name": "string", "isDiscovered": "bool" }] }`

#### `GET /api/locations/regions/{id}`
- **Auth:** Bearer token
- **Response body (200):** Full region detail including settlements

#### `POST /api/locations/regions`
- **Auth:** Bearer token (Human DM only)
- **Request body:** `{ "name": "string", "description": "markdown string", "isDiscovered": "bool" }`
- **Response body (201):** Created region

#### `PUT /api/locations/regions/{id}`
- **Auth:** Bearer token (Human DM only)
- **Request/Response:** As above for update

#### `GET /api/locations/settlements`
- **Auth:** Bearer token
- **Query params:** `?regionId=guid`, `?discovered=true`
- **Response body (200):** `{ "settlements": [{ "id", "name", "settlementType", "isDiscovered" }] }`

#### `POST /api/locations/settlements` / `PUT /api/locations/settlements/{id}`
- **Auth:** Bearer token (Human DM only)
- **Request body:** `{ "regionId": "guid", "name": "string", "description": "string", "settlementType": "City|Town|Village|Outpost", "population": "int|null", "isDiscovered": "bool" }`

#### `GET /api/locations/nodes/{id}`
- **Auth:** Bearer token
- **Response body (200):** LocationNode detail including exits and generated description

#### `POST /api/locations/nodes`
- **Auth:** Bearer token (Human DM only)
- **Request body:** `{ "parentId": "guid|null", "name": "string", "description": "string", "locationNodeType": "string", "isDiscovered": "bool" }`

#### `PUT /api/locations/nodes/{id}`
- **Auth:** Bearer token (Human DM only)
- **Request body:** Same as POST + `"generatedDescription": "string|null"` — Human DM may set this to lock description (no future Ollama call)

#### `POST /api/locations/nodes/{id}/exits`
- **Auth:** Bearer token (Human DM only)
- **Request body:** `{ "toNodeId": "guid", "direction": "North|South|East|West|Up|Down|Enter|Exit", "isLocked": "bool", "requiredKeyItemId": "guid|null", "isHidden": "bool" }`
- **Response body (201):** Created exit

#### `GET /api/campaigns/{id}/location`
- **Auth:** Bearer token
- **Response body (200):** `LocationSnapshot` — current location name, type, description, visible exits, visible items

#### `POST /api/campaigns/{id}/location/move`
- **Auth:** Bearer token (Human DM / Bot only)
- **Request body:** `{ "direction": "string|null", "destinationName": "string|null", "destinationId": "guid|null" }`
- **Response body (200):** `MovementResult`
- **Error responses:** 400 on invalid move, 404 on campaign not found

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `Regions` | `Id` | `uuid` | N | PK |
| `Regions` | `WorldId` | `uuid` | N | FK → `Worlds` (Spec #4) |
| `Regions` | `Name` | `varchar(256)` | N | |
| `Regions` | `Description` | `text` | N | Markdown |
| `Regions` | `IsDiscovered` | `bool` | N | Default: `false` |
| `Regions` | `CreatedAt` | `timestamptz` | N | |
| `Regions` | `UpdatedAt` | `timestamptz` | N | |
| `Settlements` | `Id` | `uuid` | N | PK |
| `Settlements` | `RegionId` | `uuid` | N | FK → `Regions` |
| `Settlements` | `Name` | `varchar(256)` | N | |
| `Settlements` | `Description` | `text` | N | Markdown |
| `Settlements` | `SettlementType` | `int` | N | Enum: City/Town/Village/Outpost |
| `Settlements` | `IsDiscovered` | `bool` | N | Default: `false` |
| `Settlements` | `Population` | `int` | Y | |
| `Settlements` | `CreatedAt` | `timestamptz` | N | |
| `Settlements` | `UpdatedAt` | `timestamptz` | N | |
| `Districts` | `Id` | `uuid` | N | PK |
| `Districts` | `SettlementId` | `uuid` | N | FK → `Settlements` |
| `Districts` | `Name` | `varchar(256)` | N | |
| `Districts` | `Description` | `text` | N | Markdown |
| `Districts` | `CreatedAt` | `timestamptz` | N | |
| `Districts` | `UpdatedAt` | `timestamptz` | N | |
| `Landmarks` | `Id` | `uuid` | N | PK |
| `Landmarks` | `DistrictId` | `uuid` | Y | FK → `Districts` (nullable — landmark may be standalone in settlement) |
| `Landmarks` | `SettlementId` | `uuid` | N | FK → `Settlements` |
| `Landmarks` | `Name` | `varchar(256)` | N | |
| `Landmarks` | `Description` | `text` | N | Markdown |
| `Landmarks` | `LandmarkType` | `int` | N | Enum: Inn/Tavern/Shop/Temple/Guild/Stable/Other |
| `Landmarks` | `IsOpen` | `bool` | N | Default: `true` |
| `Landmarks` | `CreatedAt` | `timestamptz` | N | |
| `Landmarks` | `UpdatedAt` | `timestamptz` | N | |
| `LocationNodes` | `Id` | `uuid` | N | PK |
| `LocationNodes` | `ParentId` | `uuid` | Y | FK → `LocationNodes` (self-ref) |
| `LocationNodes` | `Name` | `varchar(256)` | N | |
| `LocationNodes` | `Description` | `text` | N | Markdown (Human DM authored) |
| `LocationNodes` | `GeneratedDescription` | `text` | Y | AI-generated; null until first visit |
| `LocationNodes` | `DescriptionEditedByHumanDm` | `bool` | N | Default: `false`; if true, Ollama never called |
| `LocationNodes` | `LocationNodeType` | `int` | N | Enum: Building/DungeonRoom/DungeonLevel/Ruin/Wilderness |
| `LocationNodes` | `CreatedAt` | `timestamptz` | N | |
| `LocationNodes` | `UpdatedAt` | `timestamptz` | N | |
| `Exits` | `Id` | `uuid` | N | PK |
| `Exits` | `FromNodeId` | `uuid` | N | FK → `LocationNodes` |
| `Exits` | `ToNodeId` | `uuid` | N | FK → `LocationNodes` |
| `Exits` | `Direction` | `int` | N | Enum: North/South/East/West/Up/Down/Enter/Exit |
| `Exits` | `IsLocked` | `bool` | N | Default: `false` |
| `Exits` | `RequiredKeyItemId` | `uuid` | Y | FK → `CatalogItems` (Spec #6) |
| `Exits` | `IsHidden` | `bool` | N | Default: `false` |
| `Exits` | `CreatedAt` | `timestamptz` | N | |
| `LocationDiscoveries` | `CampaignId` | `uuid` | N | PK (composite) + FK → `Campaigns` |
| `LocationDiscoveries` | `LocationNodeId` | `uuid` | N | PK (composite) + FK → `LocationNodes` |
| `LocationDiscoveries` | `DiscoveredAt` | `timestamptz` | N | |
| `CampaignLocations` | `CampaignId` | `uuid` | N | PK + FK → `Campaigns` (one row per campaign) |
| `CampaignLocations` | `CurrentLocationNodeId` | `uuid` | Y | FK → `LocationNodes` |
| `CampaignLocations` | `CurrentSettlementId` | `uuid` | Y | FK → `Settlements` |
| `CampaignLocations` | `CurrentRegionId` | `uuid` | N | FK → `Regions` |
| `CampaignLocations` | `LastMovedAt` | `timestamptz` | N | |

**Migration name:** `AddLocationEngineSchema`

### Service interface signatures
```csharp
// In DungeonMaster.Core

public enum SettlementType { City, Town, Village, Outpost }
public enum LandmarkType { Inn, Tavern, Shop, Temple, Guild, Stable, Other }
public enum LocationNodeType { Building, DungeonRoom, DungeonLevel, Ruin, Wilderness }
public enum Direction { North, South, East, West, Up, Down, Enter, Exit }

public sealed record MoveCommand(
    Direction? Direction,
    string? DestinationName,
    Guid? DestinationId);

public sealed record ExitSummary(
    Guid ExitId,
    Direction Direction,
    string DestinationName,
    bool IsLocked);

public sealed record LocationSnapshot(
    string LocationName,
    LocationNodeType Type,
    string Description,
    IReadOnlyList<ExitSummary> VisibleExits,
    IReadOnlyList<string> VisibleItems);

public sealed record MovementResult(
    bool Success,
    string? FailureReason,
    LocationSnapshot? NewLocation,
    string NarrativeText);

public interface ILocationEngine
{
    Task<MovementResult> MoveAsync(Guid campaignId, MoveCommand command, CancellationToken ct = default);
    Task<LocationSnapshot> GetCurrentLocationAsync(Guid campaignId, CancellationToken ct = default);
    Task<IReadOnlyList<Exit>> GetAvailableExitsAsync(Guid campaignId, CancellationToken ct = default);
    Task<LocationSnapshot> LookAsync(Guid campaignId, CancellationToken ct = default);
}
```

---

## NLP / AI Behaviour *(Missy)*

### Trigger
- **First visit** to a `LocationNode`: `ILocationEngine` calls `INarrativeEngine.GenerateLocationDescriptionAsync(LocationContext, ct)` — result stored on node
- **Every overworld travel**: `INarrativeEngine.GenerateSceneDescriptionAsync(SceneContext, ct)` — always fresh
- **`/search` command**: `INarrativeEngine.RespondToPlayerActionAsync` with `CommandType = "search"` — may reveal hidden exits in narrative

### Context sent to Ollama
For `GenerateLocationDescriptionAsync`:
- `LocationId`, `LocationName`, `LocationNodeType` (for tone — dungeon room vs wilderness vs tavern)
- `Description` (Human DM authored markdown — Missy uses this as the authoritative lore seed)
- `ConnectedLocations` (names of adjacent rooms — for directional flavour text)
- `VisitCount` (always 0 on first visit here, but available for context)

For travel narrative:
- Full `SceneContext`: current region, settlement, weather description (if set), active player characters, recent events

### Expected behaviour
- Tone: second-person present tense (`"You enter a low-ceilinged chamber..."`)
- Max length: 200 words for room descriptions; 300 words for travel narrative
- Must include: at least one sensory detail (sound, smell, light level)
- Must not: reveal the contents of hidden exits or locked doors the players haven't discovered
- Must not: contradict `LocationNode.Description` (the Human DM lore seed)

### Edge cases in AI behaviour
- **`DescriptionEditedByHumanDm = true`**: `ILocationEngine` checks this flag before calling `INarrativeEngine` — no Ollama call made; cached/edited description used directly
- **`GeneratedDescription` already set**: second visit returns cached value without calling Ollama (regardless of `DescriptionEditedByHumanDm`)
- **Ollama unavailable during first visit**: `MovementResult.NarrativeText` falls back to `LocationNode.Description` (Human DM authored); `GeneratedDescription` remains null for retry on next visit
- **`/search` reveals hidden exit**: narrative may hint at the exit but must not name the destination

---

## UI Specification *(Clara)*

### Page / component breakdown
- **World Map View** — new page: `Locations/WorldMap` — region → settlement drill-down tree
- **Dungeon Builder** — new page: `Locations/DungeonBuilder/{nodeId}` — room/exit editor
- **Location Description Editor** — panel within dungeon builder and node detail
- **Campaign Tracker** — panel on the dashboard showing current location per active campaign

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `WorldMapView` | `WorldMapView.razor` / `.razor.cs` | Top-level region/settlement tree browser |
| `RegionCard` | `RegionCard.razor` / `.razor.cs` | Collapsed/expanded region with settlement list |
| `SettlementDetail` | `SettlementDetail.razor` / `.razor.cs` | Settlement info, districts, landmarks |
| `DungeonBuilder` | `DungeonBuilder.razor` / `.razor.cs` | Tree view of rooms + exits; add/edit/delete |
| `RoomNode` | `RoomNode.razor` / `.razor.cs` | Single room in the dungeon builder tree |
| `ExitEditor` | `ExitEditor.razor` / `.razor.cs` | Add/edit exit (direction, lock, hidden, key item) |
| `LocationDescriptionEditor` | `LocationDescriptionEditor.razor` / `.razor.cs` | Markdown editor + "Regenerate with AI" button + preview |
| `CampaignLocationTracker` | `CampaignLocationTracker.razor` / `.razor.cs` | Dashboard widget: campaign → current location |

### Theme / styling requirements
- Use `var(--color-accent)` for discovered locations; `var(--color-muted)` for undiscovered
- Use `var(--color-danger)` for locked exits; `var(--color-warning)` for hidden exits
- Use `var(--spacing-sm)` for tree item indentation
- `DungeonBuilder` tree: indented list, no canvas — pure HTML/CSS tree structure
- "Regenerate with AI" button: use `var(--color-accent)` outline style; disabled while `DescriptionEditedByHumanDm = true` (show tooltip explaining DM lock)

### User interaction flow
**Dungeon Builder:**
1. Human DM navigates to Locations → Dungeon Builder, selects or creates a root node
2. Tree view shows rooms as expandable list items; exits shown as child entries under each room
3. Click room → right slide-in panel (Spec #3) shows description editor + exit list
4. "Add Room" button creates child `LocationNode`; "Add Exit" opens `ExitEditor` form
5. Description editor: markdown textarea + preview; "Regenerate with AI" calls a POST endpoint that invokes `INarrativeEngine` test-style (no game state); result populates textarea for Human DM review before saving
6. Save sets `GeneratedDescription`; if Human DM edited text before saving, `DescriptionEditedByHumanDm = true`

**Campaign Tracker (dashboard):**
1. Widget lists active campaigns with name + current location name + last moved timestamp
2. Click campaign → navigates to full campaign detail (Spec #7)

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a campaign at a `LocationNode` with a non-hidden, non-locked North exit  
   **When** `ILocationEngine.MoveAsync(campaignId, MoveCommand { Direction=North }, ct)` is called  
   **Then** `MovementResult.Success = true`, `CampaignLocation.CurrentLocationNodeId` updated to target node, `LocationDiscovery` record created for `(campaignId, targetNodeId)`

2. **Given** a campaign at a `LocationNode` with no prior `LocationDiscovery` for the target room  
   **When** `MoveAsync` is called and move succeeds  
   **Then** `INarrativeEngine.GenerateLocationDescriptionAsync` is called once; result stored on `LocationNode.GeneratedDescription`

3. **Given** the same campaign visiting the same room a second time (`LocationDiscovery` already exists, `GeneratedDescription` set)  
   **When** `MoveAsync` is called again  
   **Then** `INarrativeEngine` is NOT called; cached `GeneratedDescription` is used

4. **Given** `LocationNode.DescriptionEditedByHumanDm = true` (even with no prior `LocationDiscovery`)  
   **When** `MoveAsync` is called  
   **Then** `INarrativeEngine` is NOT called; `LocationNode.GeneratedDescription` (or `Description`) used directly

5. **Given** a campaign at region level attempting to `/travel "Ironhold"` where `Settlement.IsDiscovered = true`  
   **When** `MoveAsync` is called with `DestinationName = "Ironhold"`  
   **Then** `MovementResult.Success = true`, `CampaignLocation.CurrentSettlementId` updated, fresh travel narrative generated via `INarrativeEngine`

6. **Given** `/look` issued at a room with two visible exits and one hidden exit  
   **When** `LookAsync` is called  
   **Then** `LocationSnapshot.VisibleExits` contains exactly two exits (hidden exit excluded)

7. **Given** two different campaigns (`A` and `B`) entering the same dungeon room  
   **When** campaign A has discovered the room but campaign B has not  
   **Then** `LocationDiscovery` records are campaign-scoped: campaign A has the record, campaign B does not

### Edge cases

1. **Given** a campaign attempting to move through a locked exit (`IsLocked = true`) without holding the required key item  
   **When** `MoveAsync` is called  
   **Then** `MovementResult.Success = false`, `FailureReason` describes the locked door, `CampaignLocation` unchanged

2. **Given** a hidden exit (`IsHidden = true`)  
   **When** `GetAvailableExitsAsync` is called  
   **Then** the hidden exit is not included in the returned list

3. **Given** a `/travel` to a settlement with `IsDiscovered = false` and no Human DM access grant  
   **When** `MoveAsync` is called  
   **Then** `MovementResult.Success = false`, `FailureReason` indicates destination unknown

4. **Given** fuzzy name matching for `/go "Iron hold"` where settlement name is `"Ironhold"`  
   **When** `MoveAsync` resolves destination  
   **Then** `"Ironhold"` is matched (case-insensitive, whitespace-normalised)

5. **Given** `GetCurrentLocationAsync` called for a campaign with no `CampaignLocation` row  
   **When** called  
   **Then** throws `InvalidOperationException` with a descriptive message (campaign must be initialised with a starting location)

### Error / failure cases

1. **Given** `INarrativeEngine` (mocked) throws `NarrativeEngineUnavailableException` during first-visit description  
   **When** `MoveAsync` is called  
   **Then** move still succeeds; `MovementResult.NarrativeText` falls back to `LocationNode.Description`; `GeneratedDescription` remains null

2. **Given** a `CampaignLocation` row where `CurrentLocationNodeId` references a deleted node  
   **When** `GetCurrentLocationAsync` is called  
   **Then** `InvalidOperationException` thrown — corrupt state; Human DM must resolve via management UI

3. **Given** an exit with `FromNodeId == ToNodeId` (self-loop)  
   **When** the exit is created via `POST /api/locations/nodes/{id}/exits`  
   **Then** `400 Bad Request` returned — self-loop exits are not permitted

---

## Acceptance Criteria

### Functional
- [ ] All three movement modes (`/travel`, `/go`, `/move`) working via Discord slash commands
- [ ] `CampaignLocation` persists per campaign; survives bot restart
- [ ] First visit to a `LocationNode` generates AI description via `INarrativeEngine`; subsequent visits use cached `GeneratedDescription`
- [ ] `DescriptionEditedByHumanDm = true` permanently prevents Ollama calls for that node
- [ ] Hidden exits not revealed in `GetAvailableExitsAsync` until `/search` or narrative trigger
- [ ] `/look` returns correct `LocationSnapshot` with only visible exits
- [ ] `LocationDiscovery` is campaign-scoped (two campaigns in same dungeon tracked independently)
- [ ] World map view, dungeon builder, location description editor, and campaign tracker implemented
- [ ] All API endpoints for location CRUD and campaign location move implemented

### Non-functional
- [ ] Response time: move command responds within 2 s when AI description not required; within Ollama timeout + 1 s when AI description required
- [ ] Security: Human DM CRUD endpoints require Bearer token + DM role; player movement validated against active campaign membership
- [ ] Accessibility: WCAG AA for all new UI components

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Rory | Location entities, EF Core mappings, `ILocationEngine` implementation, all API endpoints, Discord `/travel` `/go` `/move` `/look` `/search` `/map` commands | Danny's tests, Spec #11, Spec #13 |
| Clara | World map view, dungeon builder, location description editor, campaign tracker (Blazor) | Rory's API |
| Missy | Narrative integration in `ILocationEngine` — prompt context assembly for location descriptions and travel narration | Danny's tests, Spec #13 |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values (colours, sizes, strings, URLs, config)
- [ ] SOLID principles respected — no god classes, no leaky abstractions
- [ ] Blazor components use code-behind pattern (`.razor` + `.razor.cs`) — if UI feature
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles — if UI feature
- [ ] New interfaces defined in `DungeonMaster.Core`
- [ ] EF Core migration created and tested — if schema change
- [ ] GitHub issue closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
None beyond those introduced in Spec #13 (`OLLAMA_BASE_URL`, `OLLAMA_MODEL`).

### Docker / Compose changes
No new containers. Location data is stored in the existing PostgreSQL instance.

### Migration strategy
Run `dotnet ef database update` on deploy via River's CI/CD pipeline (Spec #2). Migration `AddLocationEngineSchema` adds all location tables. No data backfill required — fresh schema only.
