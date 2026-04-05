# Feature Spec: Ruleset Management — D&D Rulesets and Custom Rules

| Field | Value |
|---|---|
| **Feature** | Ruleset Management — D&D Rulesets and Custom Rules |
| **Issue** | [#5](https://github.com/becauseimclever/DungeonMaster/issues/5) |
| **Status** | Approved |
| **Author** | Fortinbra |
| **Date** | 2025-01-21 |

---

## Overview

### What it does
Provides a management UI and API for defining game rulesets. The human Dungeon Master establishes base rulesets (e.g., D&D 5e SRD), creates custom rulesets that extend or override base rules, and maintains a HouseRules singleton for session-level tweaks. Rulesets define the mechanical rules the AI Dungeon Master follows during gameplay.

### Why it's needed
The AI Dungeon Master needs clear, explicit rules to adjudicate actions, combat, skill checks, and other game mechanics. Without structured rulesets, Ollama has no consistent framework for determining outcomes. This feature establishes the rule engine foundation that guides AI decision-making during sessions.

### Out of scope
- Actual AI adjudication logic (Missy's domain, future spec)
- Session-to-ruleset linking (future Session Management spec)
- Importing D&D 5e SRD content from external sources (SRD data is pre-seeded or manually entered)
- Rule conflict resolution UI (if multiple rules overlap, the AI chooses based on prompt engineering — future spec)
- Versioning/history of custom rulesets (edit in-place for now)
- Rule templates or rule wizard (future enhancement)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — CRUD REST endpoints under `/api/rulesets/`
- [x] `DungeonMaster.Web` — list/detail pages for Base Rulesets, Custom Rulesets, HouseRules
- [ ] `DungeonMaster.Bot` — not touched in this spec
- [x] `DungeonMaster.Core` — domain entities (`BaseRuleset`, `CustomRuleset`, `RuleOverride`, `HouseRules`), repository interfaces, CQRS handlers
- [x] `DungeonMaster.Infrastructure` — EF Core repositories, DbContext configuration, migrations
- [x] `DungeonMaster.Shared` — DTOs for all ruleset entities

### New interfaces in `DungeonMaster.Core`
- `IBaseRulesetRepository` — read-only queries (base rulesets are pre-seeded, never edited via UI)
- `ICustomRulesetRepository` — full CRUD for custom rulesets
- `IRuleOverrideRepository` — CRUD for rule overrides within a custom ruleset (scoped to ruleset ID)
- `IHouseRulesRepository` — singleton pattern, `GetHouseRulesAsync()`, `UpdateHouseRulesAsync()`

### Data flow

```
User creates a Custom Ruleset "Hardcore Campaign"
  → CustomRulesetDetail.razor.cs SaveAsync()
  → HttpClient POST /api/rulesets/custom { name, baseRulesetId, description }
  → Api CustomRulesetsController.CreateCustomRuleset()
  → Core CreateCustomRulesetCommandHandler.HandleAsync()
  → Core ICustomRulesetRepository.CreateAsync()
  → Infrastructure CustomRulesetRepository → EF Core → Postgres
  → 201 Created with CustomRulesetDto
  → UI navigates to detail page with success message
```

AI narrative query (future spec, context only):
```
Session has active ruleset "Hardcore Campaign" (CustomRulesetId: xyz)
  → Missy retrieves CustomRuleset by ID
  → Retrieves BaseRuleset (D&D 5e SRD)
  → Retrieves all RuleOverrides for CustomRuleset
  → Constructs system prompt: "Base rules: D&D 5e SRD. Custom rules: [list of overrides]."
  → Sends to Ollama for adjudication
```

### Integration points with existing systems
- **UI Shell (Spec #3)**: "Rulesets" section appears in left nav
- **Future Ollama Integration**: Missy reads active ruleset and feeds base rules + overrides to Ollama as system prompt context
- **Future Session Management**: Sessions will reference a CustomRulesetId to determine which rules are active

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/rulesets/base`
- **Auth:** Bearer token
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "baseRulesets": [
      {
        "id": "guid",
        "name": "string — e.g., D&D 5e SRD",
        "version": "string — e.g., 5.1",
        "description": "string",
        "isActive": "boolean — always true for pre-seeded rulesets"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/rulesets/base/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single base ruleset object (same schema as list item)
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `GET /api/rulesets/custom`
- **Auth:** Bearer token
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "customRulesets": [
      {
        "id": "guid",
        "name": "string",
        "baseRulesetId": "guid",
        "baseRulesetName": "string",
        "description": "string",
        "ruleOverrideCount": "integer"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/rulesets/custom/{id}`
- **Auth:** Bearer token
- **Response body (200):**
  ```json
  {
    "id": "guid",
    "name": "string",
    "baseRulesetId": "guid",
    "baseRulesetName": "string",
    "description": "string",
    "ruleOverrides": [
      {
        "id": "guid",
        "name": "string",
        "summary": "string — short description",
        "mechanic": "string — free-text rule mechanic, fed to Ollama",
        "tags": "string — comma-separated (e.g., combat, magic, exploration)"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/rulesets/custom`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "baseRulesetId": "guid",
    "description": "string"
  }
  ```
- **Response body (201):** Created custom ruleset object (without rule overrides initially)
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

#### `PUT /api/rulesets/custom/{id}`
- **Auth:** Bearer token
- **Request body:** Same as `POST` (updates name, description, base ruleset)
- **Response body (200):** Updated custom ruleset object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/rulesets/custom/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`, `409 Conflict` (if ruleset is referenced by a session)

#### `GET /api/rulesets/custom/{rulesetId}/rules`
- **Auth:** Bearer token
- **Response body (200):**
  ```json
  {
    "rules": [
      {
        "id": "guid",
        "name": "string",
        "summary": "string",
        "mechanic": "string",
        "tags": "string"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`, `404 Not Found` (ruleset not found)

#### `POST /api/rulesets/custom/{rulesetId}/rules`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "summary": "string",
    "mechanic": "string",
    "tags": "string — comma-separated"
  }
  ```
- **Response body (201):** Created rule override object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found` (ruleset not found)

#### `PUT /api/rulesets/custom/{rulesetId}/rules/{ruleId}`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated rule override object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/rulesets/custom/{rulesetId}/rules/{ruleId}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `GET /api/rulesets/house`
- **Auth:** Bearer token
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "id": "guid",
    "name": "House Rules",
    "description": "string",
    "rules": [
      {
        "id": "guid",
        "name": "string",
        "summary": "string",
        "mechanic": "string",
        "tags": "string"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`, `404 Not Found` (if HouseRules not initialized)

#### `PUT /api/rulesets/house`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "description": "string",
    "rules": [
      {
        "id": "guid | null — null for new rules",
        "name": "string",
        "summary": "string",
        "mechanic": "string",
        "tags": "string"
      }
    ]
  }
  ```
- **Response body (200):** Updated house rules object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `BaseRulesets` | `Id` | `uuid` | N | PK, pre-seeded |
| `BaseRulesets` | `Name` | `varchar(200)` | N | e.g., "D&D 5e SRD" |
| `BaseRulesets` | `Version` | `varchar(50)` | N | e.g., "5.1" |
| `BaseRulesets` | `Description` | `text` | Y | |
| `BaseRulesets` | `IsActive` | `boolean` | N | Always true for pre-seeded |
| `CustomRulesets` | `Id` | `uuid` | N | PK |
| `CustomRulesets` | `Name` | `varchar(200)` | N | |
| `CustomRulesets` | `BaseRulesetId` | `uuid` | N | FK to BaseRulesets.Id |
| `CustomRulesets` | `Description` | `text` | Y | |
| `CustomRulesets` | `CreatedAt` | `timestamp` | N | |
| `CustomRulesets` | `UpdatedAt` | `timestamp` | N | |
| `RuleOverrides` | `Id` | `uuid` | N | PK |
| `RuleOverrides` | `CustomRulesetId` | `uuid` | N | FK to CustomRulesets.Id |
| `RuleOverrides` | `Name` | `varchar(200)` | N | |
| `RuleOverrides` | `Summary` | `varchar(500)` | Y | Short description |
| `RuleOverrides` | `Mechanic` | `text` | N | Free-text rule, fed to Ollama |
| `RuleOverrides` | `Tags` | `varchar(500)` | Y | Comma-separated |
| `RuleOverrides` | `SortOrder` | `integer` | N | Display order within ruleset |
| `HouseRules` | `Id` | `uuid` | N | PK, singleton (only one row) |
| `HouseRules` | `Name` | `varchar(200)` | N | Always "House Rules" |
| `HouseRules` | `Description` | `text` | Y | |
| `HouseRules` | `UpdatedAt` | `timestamp` | N | |
| `HouseRuleOverrides` | `Id` | `uuid` | N | PK |
| `HouseRuleOverrides` | `HouseRulesId` | `uuid` | N | FK to HouseRules.Id |
| `HouseRuleOverrides` | `Name` | `varchar(200)` | N | |
| `HouseRuleOverrides` | `Summary` | `varchar(500)` | Y | |
| `HouseRuleOverrides` | `Mechanic` | `text` | N | |
| `HouseRuleOverrides` | `Tags` | `varchar(500)` | Y | |
| `HouseRuleOverrides` | `SortOrder` | `integer` | N | |

**Migration name:** `AddRulesetManagement`

**Data seed:** Migration should seed one `BaseRuleset` with `Name: "D&D 5e SRD", Version: "5.1", Description: "System Reference Document for Dungeons & Dragons 5th Edition"`.

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface IBaseRulesetRepository
{
    Task<IReadOnlyList<BaseRuleset>> GetAllAsync(CancellationToken ct = default);
    Task<BaseRuleset?> GetByIdAsync(Guid id, CancellationToken ct = default);
}

public interface ICustomRulesetRepository
{
    Task<IReadOnlyList<CustomRuleset>> GetAllAsync(CancellationToken ct = default);
    Task<CustomRuleset?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CustomRuleset> CreateAsync(CustomRuleset ruleset, CancellationToken ct = default);
    Task<CustomRuleset> UpdateAsync(CustomRuleset ruleset, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IRuleOverrideRepository
{
    Task<IReadOnlyList<RuleOverride>> GetByRulesetIdAsync(Guid rulesetId, CancellationToken ct = default);
    Task<RuleOverride?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<RuleOverride> CreateAsync(RuleOverride rule, CancellationToken ct = default);
    Task<RuleOverride> UpdateAsync(RuleOverride rule, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IHouseRulesRepository
{
    Task<HouseRules> GetHouseRulesAsync(CancellationToken ct = default);
    Task<HouseRules> UpdateHouseRulesAsync(HouseRules houseRules, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **Rulesets section in NavMenu** (from spec #3) expands to show:
  - Base Rulesets (read-only list)
  - My Rulesets (custom rulesets, full CRUD)
  - House Rules (always pinned, always editable)

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `BaseRulesetList` | `Pages/Rulesets/BaseRulesetList.razor` / `.razor.cs` | Read-only list of base rulesets |
| `BaseRulesetDetail` | `Pages/Rulesets/BaseRulesetDetail.razor` / `.razor.cs` | Read-only detail view of base ruleset |
| `CustomRulesetList` | `Pages/Rulesets/CustomRulesetList.razor` / `.razor.cs` | List all custom rulesets with search/filter |
| `CustomRulesetDetail` | `Pages/Rulesets/CustomRulesetDetail.razor` / `.razor.cs` | Create/edit custom ruleset and manage rule overrides |
| `RuleOverrideEditor` | `Pages/Rulesets/RuleOverrideEditor.razor` / `.razor.cs` | Edit a single rule override (name, summary, mechanic, tags) |
| `HouseRulesEdit` | `Pages/Rulesets/HouseRulesEdit.razor` / `.razor.cs` | Edit house rules (always editable, singleton) |

### Theme / styling requirements
- Use `var(--color-primary)` for action buttons (Save, Add Rule)
- Use `var(--color-text-muted)` for read-only labels and descriptions
- Use `var(--spacing-md)` for form field spacing
- Use `var(--border-radius)` for input and card borders
- Use `var(--shadow-sm)` for list item cards
- Base ruleset cards have a distinct visual indicator (e.g., lock icon, muted background via `var(--color-surface)`)
- Rule override editor: sortable list (drag-and-drop future enhancement, manual sort order for now)

### User interaction flow

#### Base Ruleset View Flow
1. User clicks "Rulesets" → "Base Rulesets" in left nav
2. `BaseRulesetList.razor` loads via `GET /api/rulesets/base`
3. User clicks a base ruleset (e.g., "D&D 5e SRD") → navigates to `/rulesets/base/{id}`
4. `BaseRulesetDetail.razor` displays read-only information (no edit/delete buttons)

#### Custom Ruleset CRUD Flow
1. User clicks "My Rulesets" in left nav → `CustomRulesetList.razor` loads via `GET /api/rulesets/custom`
2. User clicks "Create Ruleset" button → navigates to `/rulesets/custom/new`
3. User fills form (name, base ruleset dropdown, description)
4. User clicks Save → `POST /api/rulesets/custom` → navigates to detail page `/rulesets/custom/{id}`
5. User clicks "Add Rule Override" → `RuleOverrideEditor` modal appears
6. User fills name, summary, mechanic (multi-line textarea), tags (comma-separated input)
7. User clicks Save → `POST /api/rulesets/custom/{rulesetId}/rules` → rule added to list
8. User edits a rule → `PUT /api/rulesets/custom/{rulesetId}/rules/{ruleId}`
9. User deletes a rule → confirmation modal → `DELETE /api/rulesets/custom/{rulesetId}/rules/{ruleId}`
10. User deletes entire ruleset → confirmation modal → `DELETE /api/rulesets/custom/{id}` → navigates back to list

#### House Rules Flow
1. User clicks "House Rules" in left nav (always pinned at top of Rulesets section)
2. `HouseRulesEdit.razor` loads via `GET /api/rulesets/house`
3. User sees description field + list of house rule overrides
4. User adds/edits/deletes rules inline (same editor as custom ruleset rule overrides)
5. User clicks Save → `PUT /api/rulesets/house` → success message
6. No delete button for HouseRules entity itself (singleton, always exists)

#### Unsaved Changes Warning
1. User edits any field in custom ruleset detail or house rules
2. User navigates away without saving
3. Browser shows "You have unsaved changes. Are you sure you want to leave?" confirmation dialog

---

## NLP / AI Behaviour *(Missy)* — N/A

No Ollama integration in this spec. Missy will consume ruleset data in a future spec when adjudicating game actions.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** the database is seeded with "D&D 5e SRD" base ruleset  
   **When** `GET /api/rulesets/base` is called  
   **Then** the response includes the "D&D 5e SRD" ruleset with `version: "5.1"` and `isActive: true`

2. **Given** no custom rulesets exist  
   **When** a user creates a custom ruleset via `POST /api/rulesets/custom` with `name: "Hardcore Campaign", baseRulesetId: {d&d5eId}`  
   **Then** the ruleset is created with a new `id`, and `GET /api/rulesets/custom` returns it in the list

3. **Given** a custom ruleset "Hardcore Campaign" exists  
   **When** a user adds a rule override via `POST /api/rulesets/custom/{rulesetId}/rules` with `name: "Flanking", mechanic: "Adjacent allies grant +2 to attack rolls"`  
   **Then** the rule is created, and `GET /api/rulesets/custom/{rulesetId}` includes it in `ruleOverrides`

4. **Given** a rule override exists in a custom ruleset  
   **When** a user edits it via `PUT /api/rulesets/custom/{rulesetId}/rules/{ruleId}` and changes `mechanic` to "Adjacent allies grant advantage on attack rolls"  
   **Then** the rule is updated, and `GET /api/rulesets/custom/{rulesetId}/rules/{ruleId}` returns the new mechanic text

5. **Given** house rules do not exist in the database  
   **When** `GET /api/rulesets/house` is called  
   **Then** a default HouseRules entity is created with `name: "House Rules"`, `description: null`, and an empty rules list

6. **Given** house rules exist  
   **When** a user updates them via `PUT /api/rulesets/house` with two new rule overrides  
   **Then** the house rules are updated, and `GET /api/rulesets/house` returns the new rules

7. **Given** a custom ruleset detail page is loaded with unsaved rule edits  
   **When** the user navigates away  
   **Then** a browser confirmation dialog appears with "You have unsaved changes. Are you sure you want to leave?"

### Edge cases

1. **Given** a custom ruleset has 10 rule overrides  
   **When** `GET /api/rulesets/custom/{id}` is called  
   **Then** all 10 rule overrides are returned in `sortOrder` ascending order

2. **Given** a user attempts to edit a base ruleset  
   **When** they navigate to `/rulesets/base/{id}` in the UI  
   **Then** no edit/delete buttons are shown (read-only enforcement)

3. **Given** a custom ruleset is referenced by an active session (future spec scenario)  
   **When** `DELETE /api/rulesets/custom/{id}` is called  
   **Then** a `409 Conflict` response is returned with message "Cannot delete ruleset referenced by active sessions"

4. **Given** a user deletes a rule override from a custom ruleset  
   **When** the ruleset is retrieved again  
   **Then** the `ruleOverrideCount` field is decremented

### Error / failure cases

1. **Given** a user is not authenticated  
   **When** they call `GET /api/rulesets/custom`  
   **Then** a `401 Unauthorized` response is returned

2. **Given** a user attempts to create a custom ruleset with an empty name  
   **When** `POST /api/rulesets/custom` is called with `name: ""`  
   **Then** a `400 Bad Request` response is returned with validation error "Name is required"

3. **Given** a user attempts to add a rule override with an empty mechanic  
   **When** `POST /api/rulesets/custom/{rulesetId}/rules` is called with `mechanic: ""`  
   **Then** a `400 Bad Request` response is returned with validation error "Mechanic is required"

4. **Given** a user attempts to update a non-existent custom ruleset  
   **When** `PUT /api/rulesets/custom/{invalidId}` is called  
   **Then** a `404 Not Found` response is returned

5. **Given** the database connection is lost  
   **When** `GET /api/rulesets/custom` is called  
   **Then** a `500 Internal Server Error` response is returned, and the UI displays "Unable to load rulesets. Please try again."

---

## Acceptance Criteria

### Functional
- [ ] Base rulesets can be listed and viewed (read-only)
- [ ] D&D 5e SRD base ruleset is pre-seeded in the database
- [ ] Custom rulesets can be created, edited, deleted, and listed
- [ ] Rule overrides can be added, edited, deleted within custom rulesets
- [ ] Rule overrides display in `sortOrder` ascending order
- [ ] House rules singleton can be edited and persists to database
- [ ] House rules are always editable and visible as a pinned item
- [ ] Unsaved changes warning appears when navigating away from edit pages
- [ ] Delete operations are blocked when custom rulesets are referenced by sessions (future spec validation)

### Non-functional
- [ ] All components use code-behind pattern
- [ ] All API endpoints follow REST conventions and CQRS principles
- [ ] Base rulesets cannot be edited or deleted via API (enforcement: no PUT/DELETE endpoints for base rulesets)
- [ ] All validation errors return `400 Bad Request` with descriptive messages
- [ ] All unauthenticated requests return `401 Unauthorized`
- [ ] Rule mechanic text is preserved exactly (whitespace, line breaks) for Ollama verbatim usage
- [ ] List pages render within 500ms with up to 50 rulesets
- [ ] Detail pages load within 300ms
- [ ] All forms use CSS custom properties for styling

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios (API + UI) | Spec approved |
| Rory | Implement all `/api/rulesets/*` endpoints, domain entities, repositories, migrations, seed D&D 5e SRD | Danny's tests |
| Clara | Implement all Ruleset UI pages and components | Rory's API |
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
- [ ] EF Core migration created and tested for all ruleset tables
- [ ] D&D 5e SRD base ruleset pre-seeded in migration
- [ ] Base rulesets are read-only (no PUT/DELETE endpoints)
- [ ] House rules singleton entity always exists and is always editable
- [ ] Rule override mechanic text preserves exact formatting (whitespace, line breaks)
- [ ] Unsaved changes warning implemented and tested
- [ ] GitHub issue [#5](https://github.com/becauseimclever/DungeonMaster/issues/5) closed and linked to merged PR

---

## Deployment Notes *(River)* — N/A

No infrastructure changes. Standard migration workflow applies. Ensure D&D 5e SRD seed data is applied during first deployment.
