# ADR: AI Action System — Spec #15

**Date:** 2026-04-05  
**Author:** The Doctor  
**Status:** Accepted  
**Spec:** `docs/specs/15-ai-action-system.md`

---

## Context

The narrative engine (Spec #13) produces only text. The DM must also be able to mutate game state — award loot, reveal locations, start encounters, modify stats, set story flags. These mutations must be reviewable by the Human DM, auditable, and extensible to future specs (notably the battle system). The design must not require touching existing code when new action types are added.

---

## Decisions

### 1. Structured JSON from Ollama (`{ narrative, actions[] }`) with fallback to narrative-only on parse failure

**Decision:** `OllamaNarrativeEngine` prompts Ollama to return a structured JSON object containing both the narrative text and an array of action objects. If Ollama cannot or does not return valid JSON, the engine catches the parse exception, logs a warning, and returns `NarrativeResponse` with `ProposedActions = []`. The system never crashes on malformed AI output.

**Rationale:** A structured contract between the LLM and the game engine is the only way to reliably extract actionable intent from Ollama output. Embedding action hints in prose and parsing them with NLP would be fragile and untestable. The fallback-to-narrative-only rule preserves the player experience even when AI output is degraded.

**Consequences:** Missy owns the prompt template that instructs Ollama on JSON shape. Parser must handle unknown `type` values gracefully (skip + warn). Parse failures are observable via `NarrativeLog.ProposedActionsJson = null`.

**Alternatives considered:**
- Parse action hints from narrative prose (rejected — too fragile, no reliable test surface)
- Separate Ollama call for actions (rejected — doubles latency, desynchronises narrative and actions)

---

### 2. Handler-per-action-type pattern via DI (OCP compliant)

**Decision:** `IAiActionHandler<TAction>` is a typed interface registered in DI. `AiActionDispatcher` resolves the correct handler by action type at runtime. Each action type has exactly one handler. Adding a new action type requires only: new enum value, new record, new handler, new DI registration — zero changes to existing handlers or dispatcher.

**Rationale:** Open/Closed Principle applied directly. The handler registry is the extension point. The dispatcher is a thin orchestrator that does not need to know about specific action types. This pattern also makes unit testing trivial — each handler is independently testable in isolation.

**Consequences:** DI container must have handlers registered before dispatcher is used. Unregistered action types return `ActionResult(false, "No handler registered for...")` — this is a documented failure mode, not an exception. Handler implementations live in Infrastructure; interfaces in Core.

**Alternatives considered:**
- Switch/case in dispatcher over `AiActionType` enum (rejected — violates OCP, requires modification for every new type)
- MediatR command pattern (rejected — team decision prohibits MediatR by default; this custom pattern achieves the same result without the dependency)

---

### 3. `TriggerEncounterAction` is an intentional no-op stub — extensibility hook for the battle system

**Decision:** `TriggerEncounterAction` is defined in Core with its handler returning `ActionResult(true, null)` and performing zero game-state mutations. The bot posts a visible stub message: `"Encounter triggered — battle system pending"`. This is **documented behaviour**, not silent failure.

**Rationale:** The battle system is a future spec. Defining `TriggerEncounterAction` now allows Missy to include encounter triggers in Ollama prompts today. When the battle system spec is written, a new handler replaces the stub with no changes to the dispatcher, other handlers, or Core interfaces. The no-op stub ensures the `AiActionType` enum and `IAiAction` hierarchy are stable.

**Consequences:** Danny must write a test asserting the stub returns `ActionResult(true, null)` with no side effects. Battle system spec author replaces the handler implementation only. The bot's stub message ensures Human DM is not confused by silent encounters.

**Alternatives considered:**
- Omit `TriggerEncounterAction` entirely until battle system spec (rejected — breaks OCP when added later, requires existing code changes; defining the hook now is safer)
- Throw `NotImplementedException` (rejected — unacceptable in production; logged no-op is the correct pattern)

---

### 4. Human DM approval gate covers BOTH narrative AND actions — atomic approval

**Decision:** Human DM approves or rejects a `NarrativeResponse` as a whole — narrative text and action list together. Actions cannot be approved while narrative is rejected, and vice versa. The exception is `/dm edit [text]`, which replaces narrative text but still dispatches actions. `/dm override-action` bypasses the AI entirely.

**Rationale:** Allowing split approval (approve narrative, reject actions, or vice versa) creates confusing game states where players receive narration inconsistent with the actual game world. Atomic approval ensures consistency. The edit path allows Human DM to fix awkward prose without sacrificing the intended game-state change.

**Consequences:** Human DM tooling must present narrative + action list together. Approval flow in Bot must hold both until Human DM responds. `Campaign.AutoApproveNarrative = false` is the default — production safety default.

**Alternatives considered:**
- Separate narrative approval from action approval (rejected — inconsistency risk, more complex UX)
- Actions always auto-execute, narrative requires approval (rejected — violates Human DM override authority directive)

---

### 5. `PlayerInventoryItem.Source` enum tracks AI-awarded vs HumanDM-awarded vs starting items

**Decision:** `PlayerInventoryItem.Source` is an enum with three values: `AiAwarded`, `HumanDmAwarded`, `Starting`. Set at creation time — not mutable.

**Rationale:** Audit and game balance tracking require knowing how an item entered a player's inventory. AI-awarded items may need review in post-session analysis. Human DM awards are intentional overrides. Starting items are campaign setup. Conflating these sources loses meaningful provenance information.

**Consequences:** `GiveItemActionHandler` always sets `Source = AiAwarded`. `/dm override-action give` sets `Source = HumanDmAwarded`. Campaign seeding sets `Source = Starting`. Danny must test all three paths.

---

### 6. `NarrativeFlag` as campaign-scoped boolean flags for story branching

**Decision:** `NarrativeFlag` entity stores named boolean flags scoped to a `CampaignId`. Composite unique constraint on `(CampaignId, FlagName)` with upsert semantics (no duplicate error — `SetAt` is updated on re-set). Flags are created by `CreateNarrativeFlagAction` (AI) or `POST /api/campaigns/{id}/flags` (Human DM).

**Rationale:** Story branching ("has_met_king = true", "cave_collapsed = true") requires a persistent, queryable flag store. Embedding flags in narrative text is unqueryable. Flags exposed via API enable Clara to build a flag editor and enable Missy to include current flag state in Ollama context (future enhancement).

**Consequences:** Flag names are free-text strings — Human DM is responsible for naming discipline. Max length 100 enforced at application layer. Upsert-not-insert semantics prevent duplicate constraint errors from repeated AI flag sets.

**Alternatives considered:**
- JSON blob on Campaign entity (rejected — not queryable, not individually auditable)
- Key-value pair table shared across multiple entity types (rejected — over-engineering; campaign-scoped flags are sufficient for now)
