# Feature Spec: AI Action System (Structured AI Hooks)

| Field | Value |
|---|---|
| **Feature** | AI Action System |
| **Issue** | [#16](https://github.com/becauseimclever/DungeonMaster/issues/16) |
| **Status** | Draft |
| **Author** | Fortinbra |
| **Date** | 2026-04-05 |

---

## Overview

### What it does
Enables the AI Dungeon Master (Ollama) to propose **structured game-world mutations** — not just narrative text. The AI can award loot, reveal locations, modify character stats, trigger encounters, and set story flags. All proposals pass through the Human DM approval gate before any game state changes.

### Why it's needed
The narrative engine (Spec #13) produces text only. But a functioning DM needs to do things: open a chest and award a `Sword of Flames`, start an encounter, collapse a cave entrance. These are game-state mutations that must be structured, reviewable, auditable, and executable atomically — not buried in prose. This spec provides the foundational hook system that the upcoming battle system (and future specs) will extend.

### Out of scope
- Battle system implementation (Spec TBD — `TriggerEncounterAction` is a documented no-op stub here)
- Inventory UI beyond the viewer (no drag-and-drop, no equipment slots)
- Item crafting or trading between players
- Complex stat formulas or derived stat recalculation (only raw delta applied)
- NPC inventories
- AI action history diff/rollback beyond the audit log

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — new inventory, flags, narrative-log, and ai-actions endpoints
- [x] `DungeonMaster.Web` — inventory viewer, narrative log with actions panel, flag editor
- [x] `DungeonMaster.Bot` — Discord approval formatting, `/dm approve|reject|edit|override-action` commands
- [x] `DungeonMaster.Core` — `IAiAction`, `IAiActionHandler<T>`, `IAiActionDispatcher`, all action record types, new entities
- [x] `DungeonMaster.Infrastructure` — `AiActionDispatcher`, one handler per action type, EF Core schema extensions, JSON parsing in `OllamaNarrativeEngine`

### New interfaces in `DungeonMaster.Core`

- `IAiAction` — marker interface (no members); all action record types implement this
- `IAiActionHandler<TAction>` — typed handler contract; one implementation per action type
- `IAiActionDispatcher` — dispatches a list of `IAiAction` instances, returns `ActionResult[]`

### Core action types

All action record types live in `DungeonMaster.Core`. They are plain C# records — no EF Core or Infrastructure types.

```csharp
// Marker interface — enables typed DI registration
public interface IAiAction { }

public record ActionResult(bool Success, string? FailureReason);

public interface IAiActionHandler<TAction> where TAction : IAiAction
{
    Task<ActionResult> ExecuteAsync(TAction action, CancellationToken ct);
}

public interface IAiActionDispatcher
{
    Task<IReadOnlyList<ActionResult>> DispatchAsync(
        IReadOnlyList<IAiAction> actions,
        CancellationToken ct);
}

public enum AiActionType
{
    GiveItem,
    RemoveItem,
    RevealLocation,
    LockLocation,
    TriggerEncounter,        // no-op stub until battle system spec
    UpdateCharacterStat,
    AwardExperience,
    CreateNarrativeFlag,
}

public record GiveItemAction(Guid TargetPlayerId, Guid ItemId, int Quantity) : IAiAction;
public record RemoveItemAction(Guid TargetPlayerId, Guid ItemId, int Quantity) : IAiAction;
public record RevealLocationAction(Guid LocationNodeId) : IAiAction;
public record LockLocationAction(Guid ExitId, bool IsLocked) : IAiAction;
public record TriggerEncounterAction(string EncounterType, string? Notes) : IAiAction; // no-op stub
public record UpdateCharacterStatAction(Guid PlayerId, string StatName, int Delta) : IAiAction;
public record AwardExperienceAction(IReadOnlyList<Guid> PlayerIds, int Amount) : IAiAction;
public record CreateNarrativeFlagAction(Guid CampaignId, string FlagName, bool Value) : IAiAction;
```

### `NarrativeResponse` extension (Spec #13 update)

```csharp
public record NarrativeResponse(
    string Text,
    bool RequiresHumanReview,
    NarrativeType Type,
    IReadOnlyList<IAiAction> ProposedActions  // empty list if no actions proposed
);
```

### Data flow

```
Discord player command / bot trigger
  → Bot CommandHandler
  → Core INarrativeEngine (OllamaNarrativeEngine in Infrastructure)
      ↳ Ollama HTTP call → structured JSON response { narrative, actions[] }
      ↳ JSON parse (fallback: empty actions on failure)
      ↳ Returns NarrativeResponse (Text + ProposedActions)
  → Bot NarrativeApprovalService
      ↳ If Campaign.AutoApproveNarrative = false:
          → Log to NarrativeLog (ProposedActionsJson)
          → Discord DM approval message (narrative + action list)
          → Human DM: /dm approve | /dm reject | /dm edit
      ↳ If approved (or AutoApprove = true):
          → IAiActionDispatcher.DispatchAsync(ProposedActions)
              → Per-action IAiActionHandler<T> via DI
              → Partial failure: log failures, continue remaining
          → Log ExecutedActionsJson + ActionOutcomesJson to NarrativeLog
          → Bot posts narrative to campaign channel
          → Bot posts action confirmation summary
  → Human DM /dm override-action [type] [args]
      → Bypasses AI entirely, dispatches directly
      → NarrativeLog.HumanDecision = Overridden
```

### Structured JSON output contract (Missy's prompt domain)

Ollama is prompted to return:
```json
{
  "narrative": "The chest creaks open, revealing gleaming steel...",
  "actions": [
    { "type": "GiveItem", "targetPlayerId": "...", "itemId": "...", "quantity": 1 },
    { "type": "RevealLocation", "locationNodeId": "..." },
    { "type": "AwardExperience", "playerIds": ["...", "..."], "amount": 50 }
  ]
}
```

**Parse failure contract:** If Ollama returns text that is not valid JSON, or if the `actions` field is missing or malformed, `OllamaNarrativeEngine` catches the parse exception, logs a warning, and returns `NarrativeResponse` with `ProposedActions = []`. **The system must never crash on malformed Ollama output.**

### Human DM approval gate

Approval covers **both narrative and actions together** — Human DM cannot approve narrative while rejecting actions in the same response (atomic approval). The Human DM may:
- `/dm approve` — narrative posted, all actions dispatched
- `/dm reject` — narrative discarded, all actions discarded
- `/dm edit [text]` — narrative replaced with Human DM text, actions still dispatched (unless also rejected)
- `/dm override-action [type] [args]` — bypass AI entirely, Human DM injects an action directly

`Campaign.AutoApproveNarrative = false` is the **default**. When false, no actions execute until Human DM approval.

### Handler pattern (OCP — extensible via new handlers only)

`AiActionDispatcher` (Infrastructure) resolves handlers by action type via DI. Each action type has exactly one `IAiActionHandler<T>` registered. Adding a new action type requires:

1. Add value to `AiActionType` enum in Core
2. Add record implementing `IAiAction` in Core
3. Add `IAiActionHandler<TNewAction>` in Infrastructure
4. Register in DI
5. Update Missy's prompt templates

**No existing code changes required.** Open/Closed Principle enforced.

### `TriggerEncounterAction` — intentional no-op stub

`TriggerEncounterAction` handler returns `ActionResult(true, null)` with **zero game-state mutations**. This is documented behaviour, not silent failure. Bot logs: `"⚔️ Encounter triggered — battle system pending (Spec TBD)"`. When the battle system spec is written, a new handler replaces this stub without touching other handlers.

### Integration points with existing systems

- **Spec #6 (Item Catalog):** `GiveItemActionHandler` validates `ItemId` exists and `IsAvailable = true` before creating `PlayerInventoryItem`.
- **Spec #13 (Narrative Engine):** `NarrativeResponse` extended with `ProposedActions`. `OllamaNarrativeEngine` parses structured JSON. `NarrativeLog` entity gains three new JSON columns.
- **Spec #14 (Location Engine):** `RevealLocationActionHandler` creates a `LocationDiscovery` record. `LockLocationActionHandler` marks a `LocationNode` exit as locked.
- **Spec #11 (EF Core):** New entities (`PlayerInventoryItem`, `NarrativeFlag`, `CharacterStatOverride`) added to `DungeonMasterDbContext`.

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/campaigns/{id}/inventory`
- **Auth:** Bearer token (Human DM or campaign participant)
- **Response body (200):**
  ```json
  {
    "players": [
      {
        "campaignPlayerId": "uuid",
        "playerName": "string",
        "items": [
          {
            "id": "uuid",
            "itemId": "uuid",
            "itemName": "string",
            "quantity": 1,
            "acquiredAt": "ISO8601",
            "source": "AiAwarded | HumanDmAwarded | Starting"
          }
        ]
      }
    ]
  }
  ```
- **Error responses:** 404 (campaign not found), 403 (not a participant)

#### `GET /api/campaigns/{id}/players/{playerId}/inventory`
- **Auth:** Bearer token (Human DM or the specific player)
- **Response body (200):** Single player inventory (same item shape as above)
- **Error responses:** 404, 403

#### `GET /api/campaigns/{id}/flags`
- **Auth:** Bearer token (Human DM)
- **Response body (200):**
  ```json
  {
    "flags": [
      { "flagName": "string", "value": true, "setAt": "ISO8601" }
    ]
  }
  ```
- **Error responses:** 404, 403

#### `POST /api/campaigns/{id}/flags`
- **Auth:** Bearer token (Human DM only)
- **Request body:**
  ```json
  { "flagName": "string — max 100 chars", "value": true }
  ```
- **Response body (200):** The upserted flag
- **Error responses:** 400 (validation), 404, 403

#### `GET /api/campaigns/{id}/narrative-log`
- **Auth:** Bearer token (Human DM)
- **Response body (200):**
  ```json
  {
    "entries": [
      {
        "id": "uuid",
        "createdAt": "ISO8601",
        "narrativeType": "string",
        "text": "string",
        "requiresHumanReview": true,
        "humanDecision": "Approved | Rejected | Overridden | Pending | null",
        "proposedActionsJson": "string — JSON array or null",
        "executedActionsJson": "string — JSON array or null",
        "actionOutcomesJson": "string — JSON array of ActionResult or null"
      }
    ]
  }
  ```
- **Error responses:** 404, 403

#### `POST /api/ai-actions/dispatch` *(internal — Bot use only, not exposed to public)*
- **Auth:** Internal service token (Bot → API)
- **Request body:**
  ```json
  {
    "actions": [
      { "type": "GiveItem", "targetPlayerId": "uuid", "itemId": "uuid", "quantity": 1 }
    ]
  }
  ```
- **Response body (200):**
  ```json
  {
    "results": [
      { "success": true, "failureReason": null }
    ]
  }
  ```
- **Notes:** Partial failure returns 200 with individual result entries. Caller inspects `success` per result.

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `PlayerInventoryItems` | `Id` | `uuid` | N | PK |
| `PlayerInventoryItems` | `CampaignPlayerId` | `uuid` | N | FK → `CampaignPlayers` |
| `PlayerInventoryItems` | `ItemId` | `uuid` | N | FK → `CatalogItems` |
| `PlayerInventoryItems` | `Quantity` | `int` | N | ≥ 1 |
| `PlayerInventoryItems` | `AcquiredAt` | `timestamptz` | N | UTC |
| `PlayerInventoryItems` | `Source` | `int` (enum) | N | 0=AiAwarded, 1=HumanDmAwarded, 2=Starting |
| `NarrativeFlags` | `CampaignId` | `uuid` | N | FK → `Campaigns`, part of composite PK |
| `NarrativeFlags` | `FlagName` | `varchar(100)` | N | part of composite PK |
| `NarrativeFlags` | `Value` | `bool` | N | |
| `NarrativeFlags` | `SetAt` | `timestamptz` | N | UTC |
| `CharacterStatOverrides` | `Id` | `uuid` | N | PK |
| `CharacterStatOverrides` | `CharacterSheetId` | `uuid` | N | FK → `CharacterSheets` |
| `CharacterStatOverrides` | `StatName` | `varchar(100)` | N | e.g. "HP", "Gold" |
| `CharacterStatOverrides` | `CurrentValue` | `int` | N | absolute current value |
| `CharacterStatOverrides` | `LastModifiedAt` | `timestamptz` | N | UTC |
| `NarrativeLogs` | `ProposedActionsJson` | `text` | Y | JSON array of proposed actions |
| `NarrativeLogs` | `ExecutedActionsJson` | `text` | Y | JSON array after HumanDM approval |
| `NarrativeLogs` | `ActionOutcomesJson` | `text` | Y | JSON array of `ActionResult[]` |

**Migration name:** `AddAiActionSystem`

**Composite unique index:** `NarrativeFlags (CampaignId, FlagName)` — upsert semantics (no duplicate error, SetAt updated).

**Note on `CharacterStatOverride`:** Base stats live on `CharacterSheet`. Dynamic in-game modifications (damage taken, gold spent, XP gained) are tracked in this table. One row per (CharacterSheetId, StatName). Upsert on write.

### Service interface signatures

```csharp
// In DungeonMaster.Core

public interface IAiAction { }

public record ActionResult(bool Success, string? FailureReason);

public interface IAiActionHandler<TAction> where TAction : IAiAction
{
    Task<ActionResult> ExecuteAsync(TAction action, CancellationToken ct);
}

public interface IAiActionDispatcher
{
    Task<IReadOnlyList<ActionResult>> DispatchAsync(
        IReadOnlyList<IAiAction> actions,
        CancellationToken ct);
}

// Inventory query (in Core — implemented by Infrastructure)
public interface IInventoryRepository
{
    Task<IReadOnlyList<PlayerInventoryItem>> GetByCampaignAsync(Guid campaignId, CancellationToken ct);
    Task<IReadOnlyList<PlayerInventoryItem>> GetByPlayerAsync(Guid campaignPlayerId, CancellationToken ct);
    Task AddAsync(PlayerInventoryItem item, CancellationToken ct);
    Task RemoveAsync(Guid campaignPlayerId, Guid itemId, int quantity, CancellationToken ct);
}

// Narrative flag query (in Core)
public interface INarrativeFlagRepository
{
    Task<IReadOnlyList<NarrativeFlag>> GetByCampaignAsync(Guid campaignId, CancellationToken ct);
    Task UpsertAsync(NarrativeFlag flag, CancellationToken ct);
}

// Character stat override (in Core)
public interface ICharacterStatRepository
{
    Task<CharacterStatOverride?> GetAsync(Guid characterSheetId, string statName, CancellationToken ct);
    Task UpsertAsync(CharacterStatOverride stat, CancellationToken ct);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown

- **`CampaignInventoryPage`** — tabbed view showing all player inventories for a campaign; read-only for players, Human DM can edit quantities and source
- **`NarrativeLogPage`** — chronological list of all narrative entries including proposed and executed actions; Human DM only
- **`NarrativeFlagEditorPage`** — table of all story flags for a campaign; Human DM can add/edit/delete flags

### Blazor component list

| Component | File | Purpose |
|---|---|---|
| `CampaignInventoryPage` | `CampaignInventoryPage.razor` / `.razor.cs` | All players' inventories |
| `PlayerInventoryPanel` | `PlayerInventoryPanel.razor` / `.razor.cs` | Single player's items with source badge |
| `InventoryItemRow` | `InventoryItemRow.razor` / `.razor.cs` | Single item row (name, qty, source, acquired date) |
| `NarrativeLogPage` | `NarrativeLogPage.razor` / `.razor.cs` | Full narrative + action audit log |
| `NarrativeLogEntry` | `NarrativeLogEntry.razor` / `.razor.cs` | One log entry: text, proposed actions, outcomes |
| `ActionProposalCard` | `ActionProposalCard.razor` / `.razor.cs` | Displays a proposed action for Human DM review |
| `NarrativeFlagEditorPage` | `NarrativeFlagEditorPage.razor` / `.razor.cs` | Flag table with inline add/edit |
| `NarrativeFlagRow` | `NarrativeFlagRow.razor` / `.razor.cs` | Single flag row (name, bool toggle, setAt) |

### Theme / styling requirements

- Use `var(--color-primary)` for approve/positive action indicators
- Use `var(--color-danger)` for reject/negative action indicators
- Use `var(--color-surface)` for log entry backgrounds
- Use `var(--color-muted)` for "source: AiAwarded" badges
- Use `var(--spacing-md)` for panel padding
- Source badges (`AiAwarded` / `HumanDmAwarded` / `Starting`) styled with `var(--color-accent-*)` variants — no hardcoded colours

### User interaction flow

1. Human DM navigates to Campaign → Inventory tab
2. Each player panel shows their items, quantity, source badge (AI / Human DM / Starting), and acquisition date
3. Human DM can click a flag icon on any item to open inline edit (change quantity or remove)
4. Human DM navigates to Campaign → Narrative Log
5. Each log entry shows narrative text collapsed by default; expand to view proposed actions, executed actions, outcomes, and Human DM decision
6. Human DM navigates to Campaign → Story Flags
7. Table shows all flags with toggle switch for `Value`; Human DM can add new flags via inline row at top; changes save immediately (POST `/api/campaigns/{id}/flags`)

---

## NLP / AI Behaviour *(Missy)*

### Trigger
Any narrative generation event where the game context suggests a tangible game-world outcome (loot, encounters, location changes, stat changes, story flags). The narrative engine always attempts structured output.

### Context sent to Ollama
- Current scene/room description
- Active player characters (name, class, race, level)
- Recent event log (last N turns)
- Structured output schema (JSON shape with field descriptions)
- Available items for `GiveItem` (only `IsAvailable = true` items from Item Catalog)
- Available location node IDs for `RevealLocation` / `LockLocation`

### Expected behaviour

- **Output format:** JSON object `{ "narrative": "...", "actions": [...] }`
- **Tone:** Narrative field maintains established DM voice and tone
- **Actions array:** 0 to N action objects; 0 is valid (pure narrative)
- **Action field names:** Must match schema exactly (camelCase); incorrect field names cause parse failure (→ empty actions, narrative still delivered)
- **Constraints:** Must not invent `itemId` or `locationNodeId` values — must use IDs from provided context
- **Max narrative length:** ~500 tokens

### Edge cases in AI behaviour

- **Malformed JSON / partial output:** `OllamaNarrativeEngine` catches `JsonException`, logs a warning, returns `ProposedActions = []`. Narrative still delivered from raw text if extractable.
- **Missing `actions` field:** Treated as empty array — no error.
- **Unknown action `type` string:** Action skipped with warning log; remaining actions still parsed.
- **`itemId` not in catalog:** `GiveItemActionHandler` returns `ActionResult(false, "Item not found")` — not a parse-time error.
- **Ollama unavailable:** Existing `INarrativeEngine` fallback applies — `NarrativeResponse` with error text; `ProposedActions = []`.
- **Actions with `AutoApproveNarrative = false`:** Actions held; only dispatched after Human DM `/dm approve`.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a campaign with a valid player and a catalog item with `IsAvailable = true`
   **When** `GiveItemActionHandler.ExecuteAsync` is called with a valid `GiveItemAction`
   **Then** a `PlayerInventoryItem` is created with `Source = AiAwarded` and `ActionResult(true, null)` is returned

2. **Given** Ollama returns valid JSON `{ "narrative": "...", "actions": [{ "type": "GiveItem", ... }] }`
   **When** `OllamaNarrativeEngine` parses the response
   **Then** `NarrativeResponse.ProposedActions` contains one `GiveItemAction` with correct field values

3. **Given** `Campaign.AutoApproveNarrative = true` and a `NarrativeResponse` with `ProposedActions`
   **When** the narrative pipeline runs
   **Then** `IAiActionDispatcher.DispatchAsync` is called immediately (no Human DM gate)

4. **Given** a campaign with `AutoApproveNarrative = false` and pending proposed actions
   **When** Human DM sends `/dm approve`
   **Then** `IAiActionDispatcher.DispatchAsync` is called and `NarrativeLog.ExecutedActionsJson` is populated

5. **Given** three actions where action 2 fails
   **When** `AiActionDispatcher.DispatchAsync` executes them
   **Then** action 1 effect persists, action 2 `ActionResult.Success = false`, action 3 is still attempted and its result recorded

6. **Given** a `CreateNarrativeFlagAction` for a flag that already exists
   **When** `CreateNarrativeFlagActionHandler.ExecuteAsync` is called
   **Then** the flag is upserted (no duplicate error), `SetAt` is updated, `ActionResult(true, null)` returned

7. **Given** an `AwardExperienceAction` targeting two players
   **When** the handler executes
   **Then** both players' `CharacterStatOverride` rows for `"XP"` are created or updated

8. **Given** Human DM sends `/dm override-action give [player] [item]`
   **When** the bot processes the command
   **Then** a `GiveItemAction` is dispatched directly via `IAiActionDispatcher`, `NarrativeLog.HumanDecision = Overridden`, and `Source = HumanDmAwarded` on the resulting `PlayerInventoryItem`

### Edge cases

1. **Given** Ollama returns a plain text string (not JSON)
   **When** `OllamaNarrativeEngine` attempts to parse it
   **Then** `ProposedActions = []`, narrative text is preserved, no exception is thrown

2. **Given** the JSON `actions` array contains an object with an unknown `"type"` value
   **When** the parser processes it
   **Then** the unknown action is skipped with a warning log, other actions are parsed successfully

3. **Given** a `RevealLocationAction` for a `LocationNodeId` that does not exist
   **When** `RevealLocationActionHandler.ExecuteAsync` is called
   **Then** `ActionResult(false, "Location not found")` is returned; no record is created

4. **Given** a `TriggerEncounterAction`
   **When** its handler executes
   **Then** `ActionResult(true, null)` is returned with zero game-state mutations; bot logs `"Encounter triggered — battle system pending"`

5. **Given** `Campaign.AutoApproveNarrative = false`
   **When** `OllamaNarrativeEngine` returns a `NarrativeResponse` with `ProposedActions`
   **Then** `DispatchAsync` is NOT called; actions are logged to `NarrativeLog.ProposedActionsJson` as pending

### Error / failure cases

1. **Given** a `GiveItemAction` with an `ItemId` that does not exist in the catalog
   **When** `GiveItemActionHandler.ExecuteAsync` is called
   **Then** `ActionResult(false, "Item not found")` is returned; no `PlayerInventoryItem` is created

2. **Given** a `GiveItemAction` with an `ItemId` where `Item.IsAvailable = false`
   **When** `GiveItemActionHandler.ExecuteAsync` is called
   **Then** `ActionResult(false, "Item not available")` is returned; no `PlayerInventoryItem` is created

3. **Given** a `RemoveItemAction` for an item the player does not possess
   **When** `RemoveItemActionHandler.ExecuteAsync` is called
   **Then** `ActionResult(false, "Item not in inventory")` is returned; no mutation occurs

4. **Given** Ollama is unavailable during a narrative request
   **When** `OllamaNarrativeEngine.GenerateAsync` is called
   **Then** the existing error narrative fallback applies; `ProposedActions = []`; no unhandled exception reaches the Bot layer

5. **Given** `AiActionDispatcher` receives an `IAiAction` instance with no registered handler
   **When** `DispatchAsync` is called
   **Then** `ActionResult(false, "No handler registered for action type X")` is returned; remaining actions still execute

---

## Acceptance Criteria

### Functional
- [ ] `IAiAction`, `IAiActionHandler<T>`, `IAiActionDispatcher` defined in `DungeonMaster.Core` — zero Infrastructure/EF types in Core
- [ ] `OllamaNarrativeEngine` parses structured JSON and populates `NarrativeResponse.ProposedActions`; never throws on malformed input
- [ ] `AiActionDispatcher` executes all registered handlers; partial failure logs and continues (does not abort)
- [ ] Human DM approval gate enforced when `Campaign.AutoApproveNarrative = false` — actions NOT dispatched until `/dm approve`
- [ ] `Campaign.AutoApproveNarrative = true` dispatches actions immediately after Ollama response
- [ ] Human DM `/dm override-action` bypasses AI entirely and dispatches directly
- [ ] `TriggerEncounterAction` returns `ActionResult(true, null)` with no game-state mutation; bot posts encounter stub message
- [ ] `PlayerInventoryItem.Source` correctly set: `AiAwarded` (via AI dispatch), `HumanDmAwarded` (via override), `Starting` (via seeding)
- [ ] `NarrativeFlag` upserts on duplicate `(CampaignId, FlagName)` — no unique constraint violation
- [ ] All eight action types parse from JSON including edge cases (missing fields, wrong types, unknown type strings)
- [ ] `NarrativeLog` records `ProposedActionsJson`, `ExecutedActionsJson`, and `ActionOutcomesJson` correctly
- [ ] All API endpoints return correct shapes and HTTP status codes per spec

### Non-functional
- [ ] Response time: `POST /api/ai-actions/dispatch` completes within 500 ms for a batch of up to 10 actions under normal load
- [ ] Security: internal dispatch endpoint requires service token; all other endpoints require Bearer token; Human DM endpoints validate "Dungeon Master" Discord role
- [ ] Accessibility: WCAG AA for all new UI pages (inventory, log, flags)
- [ ] No hardcoded values (item IDs, location IDs, stat names, Discord channel IDs)
- [ ] Extensibility: adding a new action type requires zero changes to existing handlers or dispatcher (OCP verified by The Doctor in review)

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios above | Spec approved |
| Missy | Update Ollama prompt templates for structured JSON output; update `OllamaNarrativeEngine` to parse `{ narrative, actions[] }`; handle all parse failure edge cases | Danny's tests |
| Rory | `IAiAction` hierarchy + `AiActionDispatcher` + all 8 action handlers + new EF entities + migrations + API endpoints + DI registration | Danny's tests |
| Rory | Discord bot: `/dm approve|reject|edit|override-action` commands; action proposal formatting | Core action system |
| Clara | Inventory viewer page/components; Narrative log page; Story flags editor | Rory's API |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values (colours, sizes, strings, URLs, config, IDs)
- [ ] SOLID principles respected — no god classes, no leaky abstractions; OCP verified for action type extensibility
- [ ] Blazor components use code-behind pattern (`.razor` + `.razor.cs`)
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles
- [ ] New interfaces defined in `DungeonMaster.Core` — zero EF/Infrastructure references in Core
- [ ] EF Core migration `AddAiActionSystem` created and tested
- [ ] GitHub issue #15 closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
*(none — Ollama connection and DB connection already configured)*

### Docker / Compose changes
*(none — no new services)*

### Migration strategy
- `dotnet ef database update` applied on deploy (standard pipeline)
- `AddAiActionSystem` migration adds `PlayerInventoryItems`, `NarrativeFlags`, `CharacterStatOverrides` tables and three nullable JSON columns to `NarrativeLogs`
- No data backfill required — all new columns nullable or new tables
