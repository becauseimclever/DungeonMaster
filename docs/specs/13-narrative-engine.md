# Feature Spec: Narrative Engine (Ollama Integration)

| Field | Value |
|---|---|
| **Feature** | Narrative Engine (Ollama Integration) |
| **Issue** | [#13](https://github.com/becauseimclever/DungeonMaster/issues/13) |
| **Status** | Draft |
| **Author** | The Doctor |
| **Date** | 2026-04-06 |

---

## Overview

### What it does
Integrates Ollama as the AI Dungeon Master narrative backend. All AI-generated content (scene descriptions, NPC dialogue, encounter narration, location descriptions, and player-action responses) flows through a clean `INarrativeEngine` abstraction. Every AI output is a *proposal* subject to Human DM approval before it reaches players.

### Why it's needed
The AI Dungeon Master must generate compelling narrative in real time, yet the Human DM retains absolute authority at all times. Without a defined narrative contract and approval gate, AI output could reach players unchecked. This spec establishes the Core abstraction, the Ollama HTTP implementation, the Human DM approval workflow, and the audit log.

### Out of scope
- Streaming Ollama responses (non-streaming only in this spec)
- Multi-model per-request selection (model is campaign-level configuration)
- RAG / vector search over lore (future spec)
- AI-generated images or audio
- Combat adjudication by the AI (future spec)
- Any Discord UI beyond the four `/dm` override commands listed here

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Core` — `INarrativeEngine`, all context/response types, `NarrativeLog` entity, `INarrativeLogRepository`
- [x] `DungeonMaster.Infrastructure` — `OllamaClient`, `OllamaNarrativeEngine`, prompt files, `AddOllamaServices` extension, `NarrativeLogRepository`
- [x] `DungeonMaster.Api` — narrative log endpoints, model-selector proxy endpoint
- [x] `DungeonMaster.Bot` — `/dm approve`, `/dm edit`, `/dm reject`, `/dm override` slash commands
- [x] `DungeonMaster.Web` — narrative log viewer, auto-approve toggle, model selector, test prompt panel
- [ ] `DungeonMaster.Shared` — DTOs for narrative log, campaign narrative settings

### New interfaces in `DungeonMaster.Core`
- `INarrativeEngine` — generates all narrative types; zero Ollama or HTTP dependencies
- `INarrativeLogRepository` — CRUD + query by campaign for `NarrativeLog` audit records

### Data flow

**Happy path (auto-approve disabled):**
```
Player issues command (e.g., /look)
  → Bot command handler resolves active Campaign
  → Bot calls Core ILocationEngine (or relevant service)
  → Core service calls INarrativeEngine.GenerateLocationDescriptionAsync(context, ct)
  → OllamaNarrativeEngine assembles prompt from templates + context
  → OllamaClient POST /api/generate → Ollama (host PC via OLLAMA_BASE_URL)
  → NarrativeResponse returned { Text, RequiresHumanReview=true, Type }
  → NarrativeLog record created (HumanDecision=null, AiProposal=text)
  → Bot sends proposal to Human DM (ephemeral/DM): "AI proposes: [text]. /dm approve|edit|reject|override"
  → Human DM issues /dm approve
  → Bot updates NarrativeLog (HumanDecision=Approved, FinalText=AiProposal, ResolvedAt=now)
  → Bot posts FinalText to campaign Discord channel
```

**Auto-approve enabled:**
```
  → NarrativeResponse returned { Text, RequiresHumanReview=false, Type }
  → NarrativeLog created (HumanDecision=Approved, FinalText=text, ResolvedAt=now)
  → Bot posts text directly to campaign channel
```

**Human DM override:**
```
  → Human DM issues /dm override [text]
  → NarrativeLog updated (HumanDecision=Overridden, FinalText=override text, ResolvedAt=now)
  → Bot posts override text to campaign channel
```

### Integration points with existing systems
- **Spec #7 (Campaign)**: `Campaign.AutoApproveNarrative` flag gates approval flow; `Campaign.OllamaModel` (string, default `llama3`) selects model per campaign
- **Spec #11 (EF Core)**: `NarrativeLog` entity added to `DungeonMasterDbContext`; `INarrativeLogRepository` wired via generic `EfRepository<T>`
- **Spec #4 (World Building)**: `World.CreationLore` + `Region`/`Faction`/`NPC` descriptions assembled into system prompt context
- **Spec #5 (Ruleset Management)**: Active house rules injected as highest-priority system instructions

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/campaigns/{id}/narrative-log`
- **Auth:** Bearer token (Human DM only)
- **Query params:** `?page=1&pageSize=20&type=SceneDescription` (optional filter by `NarrativeType`)
- **Response body (200):**
  ```json
  {
    "items": [
      {
        "id": "guid",
        "campaignId": "guid",
        "narrativeType": "SceneDescription",
        "aiProposal": "string",
        "humanDecision": "Approved | Edited | Rejected | Overridden | null",
        "finalText": "string | null",
        "createdAt": "ISO8601",
        "resolvedAt": "ISO8601 | null"
      }
    ],
    "totalCount": "int"
  }
  ```
- **Error responses:** 404 if campaign not found

#### `GET /api/narrative/models`
- **Auth:** Bearer token (Human DM only)
- **Description:** Proxies `GET /api/tags` on the Ollama host and returns available model names
- **Response body (200):**
  ```json
  { "models": ["llama3", "mistral", "phi3"] }
  ```
- **Error responses:** 502 if Ollama unreachable

#### `PUT /api/campaigns/{id}/narrative-settings`
- **Auth:** Bearer token (Human DM only)
- **Request body:**
  ```json
  {
    "autoApproveNarrative": "bool",
    "ollamaModel": "string"
  }
  ```
- **Response body (200):** Updated campaign narrative settings
- **Error responses:** 404 if campaign not found, 400 if model name empty

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `Campaigns` | `AutoApproveNarrative` | `bool` | N | Default: `false` |
| `Campaigns` | `OllamaModel` | `varchar(128)` | N | Default: `'llama3'` |
| `NarrativeLogs` | `Id` | `uuid` | N | PK |
| `NarrativeLogs` | `CampaignId` | `uuid` | N | FK → `Campaigns` |
| `NarrativeLogs` | `DiscordChannelId` | `bigint` | N | Discord snowflake |
| `NarrativeLogs` | `NarrativeType` | `int` | N | Enum stored as int |
| `NarrativeLogs` | `PromptContext` | `text` | N | JSON-serialized context |
| `NarrativeLogs` | `AiProposal` | `text` | N | Raw AI output |
| `NarrativeLogs` | `HumanDecision` | `int` | Y | Null until DM acts |
| `NarrativeLogs` | `FinalText` | `text` | Y | Null until resolved |
| `NarrativeLogs` | `CreatedAt` | `timestamptz` | N | |
| `NarrativeLogs` | `ResolvedAt` | `timestamptz` | Y | Null until resolved |

**Migration name:** `AddNarrativeEngineSchema`

### Service interface signatures
```csharp
// In DungeonMaster.Core

public enum NarrativeType
{
    SceneDescription,
    NpcDialogue,
    Encounter,
    Location,
    PlayerResponse,
}

public enum HumanDecision
{
    Approved,
    Edited,
    Rejected,
    Overridden,
}

public sealed record NarrativeResponse(
    string Text,
    bool RequiresHumanReview,
    NarrativeType Type);

// Context types — all properties required unless noted
public sealed record SceneContext(
    Guid CampaignId,
    string WorldDescription,          // markdown
    IReadOnlyList<string> ActiveHouseRules,
    string CurrentLocation,
    IReadOnlyList<string> PlayerCharacters,
    IReadOnlyList<string> RecentEvents); // last N events

public sealed record NpcContext(
    string NpcName,
    string NpcRole,
    string CampaignContext,
    IReadOnlyList<string> ConversationHistory); // last N turns

public sealed record LocationContext(
    Guid LocationId,
    string LocationName,
    string LocationType,
    string Description,
    IReadOnlyList<string> ConnectedLocations,
    int VisitCount);

public sealed record PlayerActionContext(
    Guid PlayerId,
    string ActionText,
    SceneContext CurrentSceneContext,
    string CommandType);

public interface INarrativeEngine
{
    Task<NarrativeResponse> GenerateSceneDescriptionAsync(SceneContext context, CancellationToken ct = default);
    Task<NarrativeResponse> GenerateNpcDialogueAsync(NpcContext context, CancellationToken ct = default);
    Task<NarrativeResponse> GenerateEncounterNarrationAsync(EncounterContext context, CancellationToken ct = default);
    Task<NarrativeResponse> GenerateLocationDescriptionAsync(LocationContext context, CancellationToken ct = default);
    Task<NarrativeResponse> RespondToPlayerActionAsync(PlayerActionContext context, CancellationToken ct = default);
}

public interface INarrativeLogRepository
{
    Task<NarrativeLog> CreateAsync(NarrativeLog log, CancellationToken ct = default);
    Task<NarrativeLog?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<NarrativeLog>> GetByCampaignAsync(Guid campaignId, int page, int pageSize, NarrativeType? type, CancellationToken ct = default);
    Task<int> CountByCampaignAsync(Guid campaignId, NarrativeType? type, CancellationToken ct = default);
    Task UpdateAsync(NarrativeLog log, CancellationToken ct = default);
}
```

---

## NLP / AI Behaviour *(Missy)*

### Trigger
Any call to `INarrativeEngine` — invoked by Core service handlers in response to Discord commands or management UI test prompt panel.

### Prompt assembly contract
Missy owns the prompt templates. The following *contract* defines what data is available; the implementation details live in `src/DungeonMaster.Infrastructure/Ollama/Prompts/` as embedded `.txt` template files.

**System prompt layers (highest → lowest priority):**
1. **Human DM authority instruction** — injected unconditionally into every request:
   > `"The Human Dungeon Master has absolute authority. If the Human DM has issued a directive, it supersedes all AI decisions."`
2. **Active house rules** — verbatim rule text from Spec #5
3. **World description** — `World.CreationLore` markdown from Spec #4
4. **Campaign context** — campaign name, active player characters, recent events

**Per-request context:**
- `GenerateSceneDescriptionAsync` → `SceneContext` (full player + location + recent events)
- `GenerateNpcDialogueAsync` → `NpcContext` (NPC role, conversation history)
- `GenerateEncounterNarrationAsync` → `EncounterContext` (encounter details)
- `GenerateLocationDescriptionAsync` → `LocationContext` (location metadata, visit count)
- `RespondToPlayerActionAsync` → `PlayerActionContext` (player, action text, current scene)

**Ollama endpoints used:**
- `/api/generate` — for scene, encounter, location, player-response generation (single-turn)
- `/api/chat` — for NPC dialogue (multi-turn conversation history)

### Expected behaviour
- Tone: high fantasy, second-person perspective for descriptions, in-character for NPC dialogue
- Max response length: 400 words (enforced via `num_predict` Ollama parameter)
- Output format: plain prose, no markdown headings, no lists
- Must not: reveal hidden information, break the fourth wall, contradict active house rules, override Human DM directives

### Edge cases in AI behaviour
- **Ollama unreachable**: `OllamaClient` throws `NarrativeEngineUnavailableException` → Bot notifies Human DM; no `NarrativeLog` entry created
- **Response exceeds length limit**: truncate at last sentence boundary; log truncation in `PromptContext` JSON
- **Empty world description**: use fallback minimal context (`"A generic fantasy world."`) — never send empty system prompt
- **CancellationToken triggered**: propagate cancellation; no partial log entry written

---

## UI Specification *(Clara)*

### Page / component breakdown
- **Narrative Log Viewer** — new page under campaign detail: `Campaigns/{id}/NarrativeLog`
- **Campaign Narrative Settings** — embedded panel in campaign detail page
- **Test Prompt Panel** — collapsible panel on campaign detail page
- **Model Selector** — dropdown component reused wherever model selection is needed

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `NarrativeLogViewer` | `NarrativeLogViewer.razor` / `.razor.cs` | Paginated table of AI proposals vs final output |
| `NarrativeLogRow` | `NarrativeLogRow.razor` / `.razor.cs` | Single log entry: proposal, decision badge, final text |
| `NarrativeSettings` | `NarrativeSettings.razor` / `.razor.cs` | Auto-approve toggle + model selector |
| `OllamaModelSelector` | `OllamaModelSelector.razor` / `.razor.cs` | Dropdown populated from `GET /api/narrative/models` |
| `TestPromptPanel` | `TestPromptPanel.razor` / `.razor.cs` | Free-text context input + AI response preview |

### Theme / styling requirements
- Use `var(--color-success)` for Approved decision badge
- Use `var(--color-warning)` for Edited badge
- Use `var(--color-danger)` for Rejected badge
- Use `var(--color-accent)` for Overridden badge
- Use `var(--color-muted)` for pending/null decision
- Use `var(--spacing-md)` for all panel gutters
- Auto-approve toggle: prominent — use `var(--color-warning)` border when enabled (draw attention)

### User interaction flow
1. Human DM navigates to campaign → **Narrative Log** tab
2. Table shows log entries with columns: Type, Created, AI Proposal (truncated), Decision, Final Text
3. Click row → slide-in right panel (Spec #3 `SlideInPanel`) shows full detail
4. **Narrative Settings** panel: Auto-approve toggle (off by default) + Model dropdown; Save button calls `PUT /api/campaigns/{id}/narrative-settings`
5. **Test Prompt Panel**: DM fills in free-text context fields, clicks "Test"; calls narrative API test endpoint; shows AI response in read-only text area — no log entry created for test prompts

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a campaign with `AutoApproveNarrative = false`  
   **When** `INarrativeEngine.GenerateLocationDescriptionAsync` is called  
   **Then** `NarrativeResponse.RequiresHumanReview` is `true`

2. **Given** a campaign with `AutoApproveNarrative = true`  
   **When** `INarrativeEngine.GenerateLocationDescriptionAsync` is called  
   **Then** `NarrativeResponse.RequiresHumanReview` is `false`

3. **Given** a pending `NarrativeLog` entry  
   **When** the Human DM issues `/dm approve`  
   **Then** `NarrativeLog.HumanDecision = Approved`, `FinalText = AiProposal`, `ResolvedAt` is set, and the text is posted to the campaign channel

4. **Given** a pending `NarrativeLog` entry  
   **When** the Human DM issues `/dm edit [new text]`  
   **Then** `NarrativeLog.HumanDecision = Edited`, `FinalText = new text`, `ResolvedAt` is set

5. **Given** a pending `NarrativeLog` entry  
   **When** the Human DM issues `/dm override [text]`  
   **Then** `NarrativeLog.HumanDecision = Overridden`, `FinalText = override text`, `ResolvedAt` is set

6. **Given** a `Mock<INarrativeEngine>` returning a known response  
   **When** the scene description handler calls it  
   **Then** the response text is passed through without modification

### Edge cases

1. **Given** a prompt context with an empty `WorldDescription`  
   **When** `OllamaNarrativeEngine` assembles the system prompt  
   **Then** the fallback string `"A generic fantasy world."` is used instead of an empty field

2. **Given** `OllamaNarrativeEngine` mocked to return an Ollama response  
   **When** `GenerateNpcDialogueAsync` is called  
   **Then** the `/api/chat` endpoint (not `/api/generate`) is used

3. **Given** a `CancellationToken` that is already cancelled  
   **When** `OllamaNarrativeEngine` attempts an Ollama call  
   **Then** `OperationCanceledException` is thrown and no HTTP request is made

4. **Given** `OLLAMA_TIMEOUT_SECONDS = 5` and Ollama response delayed beyond 5 s (mocked)  
   **When** `OllamaClient` sends a request  
   **Then** a `TimeoutException` is thrown

5. **Given** a pending `/dm reject [feedback]` command  
   **When** the Human DM rejects the AI proposal  
   **Then** `NarrativeLog.HumanDecision = Rejected` and the bot indicates another attempt will be made

### Error / failure cases

1. **Given** Ollama is unreachable (connection refused)  
   **When** `OllamaNarrativeEngine` calls `OllamaClient`  
   **Then** `NarrativeEngineUnavailableException` is thrown and the Human DM receives a bot notification

2. **Given** `OllamaClient` configured with `OLLAMA_BASE_URL = "http://localhost:11434"` (mocked)  
   **When** `GenerateSceneDescriptionAsync` is called  
   **Then** the HTTP request is sent to `http://localhost:11434/api/generate` with the correct model and prompt fields

3. **Given** a `NarrativeLog` entry that is already resolved  
   **When** a second `/dm approve` is issued for the same entry  
   **Then** a `400 Bad Request` is returned and the log is not mutated

---

## Acceptance Criteria

### Functional
- [ ] `INarrativeEngine` exists in `DungeonMaster.Core` with zero references to Ollama, HTTP, or Infrastructure types
- [ ] All five `INarrativeEngine` methods implemented in `OllamaNarrativeEngine`
- [ ] Human DM authority instruction present in every assembled prompt
- [ ] All AI outputs pass through `NarrativeLog` — no AI text reaches the Discord channel without a log entry
- [ ] Auto-approve flow: when `Campaign.AutoApproveNarrative = true`, text posts immediately with `HumanDecision = Approved`
- [ ] Manual-approve flow: when `AutoApproveNarrative = false`, Human DM receives proposal and must act before text is posted
- [ ] `/dm approve`, `/dm edit`, `/dm reject`, `/dm override` commands work correctly
- [ ] Ollama unreachable → graceful error; Human DM notified; no crash
- [ ] `GET /api/narrative/models` proxies Ollama model list
- [ ] Narrative log viewer, auto-approve toggle, model selector, and test prompt panel implemented in management UI

### Non-functional
- [ ] Response time: Ollama timeout configurable; default 60 s; bot command does not block other commands while awaiting AI response
- [ ] Security: all `/dm` commands restricted to users with "Dungeon Master" Discord role; all API endpoints require Bearer token
- [ ] Accessibility: WCAG AA for all new UI components

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Missy | Prompt template files, `OllamaNarrativeEngine` implementation, context assembly logic | Danny's tests, Spec #11 |
| Rory | `OllamaClient` HTTP typed client, DI registration (`AddOllamaServices`), Discord `/dm` commands, API endpoints, `NarrativeLog` EF mapping | Danny's tests, Spec #11 |
| Clara | Narrative log viewer, auto-approve toggle, model selector, test prompt panel (Blazor) | Rory's API |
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
| Variable | Description | Example value |
|---|---|---|
| `OLLAMA_BASE_URL` | Base URL of Ollama host | `http://192.168.1.10:11434` |
| `OLLAMA_MODEL` | Default model name (overridden per campaign) | `llama3` |
| `OLLAMA_TIMEOUT_SECONDS` | HTTP timeout for Ollama requests | `60` |

### Docker / Compose changes
Ollama runs on the host PC — NOT in Docker. The API container must be able to reach the host via `OLLAMA_BASE_URL`. On Pi 5 deployment, ensure the host network is accessible from the Docker network (bridge or host mode networking for the API container).

### Migration strategy
Run `dotnet ef database update` on deploy via River's CI/CD pipeline (Spec #2). Migration `AddNarrativeEngineSchema` adds columns to `Campaigns` and creates `NarrativeLogs` table. No data backfill required (new columns have defaults).
