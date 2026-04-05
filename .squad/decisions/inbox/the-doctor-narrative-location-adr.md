# ADR: Narrative Engine & Location Engine Architecture

**Author:** The Doctor  
**Date:** 2026-04-06  
**Status:** Proposed  
**Specs:** #13 (Narrative Engine), #14 (Location Engine)

---

## 1. INarrativeEngine / ILocationEngine in Core — zero Ollama/HTTP types in Core

**Decision:** Both `INarrativeEngine` and `ILocationEngine` are defined in `DungeonMaster.Core`. All context objects, response types, enums, and entity models are also in Core. `DungeonMaster.Infrastructure` implements these interfaces (`OllamaNarrativeEngine`, `LocationEngine`). No `HttpClient`, `OllamaClient`, or any Infrastructure type crosses the Core boundary.

**Rationale:** Clean Architecture mandate — Core is the dependency inversion boundary. Tests of Core services mock `INarrativeEngine` with no Ollama dependency. Swapping Ollama for a different LLM backend (or a stub in CI) requires only an Infrastructure change.

**Consequences:** All prompt-building logic (Missy's domain) lives in Infrastructure. Core only defines the *shape* of the context objects it passes in. Missy must not add Ollama-specific fields to Core context records.

---

## 2. Human DM approval flow for all AI narrative

**Decision:** Every `NarrativeResponse` produced by `INarrativeEngine` is a *proposal*. It is NOT delivered to players until the Human DM approves (or `AutoApproveNarrative = true`). The four approval actions are: **Approve** (send as-is), **Edit then send**, **Reject** (AI retries with feedback), **Override** (Human DM writes the narrative themselves).

**Rationale:** Foundational project constraint — Human DM has absolute authority (see `decisions.md` 2026-04-05T00:59:00Z). This is non-negotiable. All specs touching AI output must include this flow.

**Consequences:** Every narrative-producing Discord command has a two-step response: bot sends proposal to Human DM, then sends the approved text to the campaign channel. This adds latency to auto-approve=false campaigns. The `NarrativeLog` entity records every proposal and decision for full auditability.

**Override slash commands:** `/dm approve`, `/dm edit [text]`, `/dm reject [feedback]`, `/dm override [text]` — all restricted to users with the "Dungeon Master" Discord role.

---

## 3. AutoApproveNarrative campaign flag (default false)

**Decision:** `Campaign` entity gains `AutoApproveNarrative` (bool, default `false`) and `OllamaModel` (string, default `"llama3"`). When `AutoApproveNarrative = true`, `NarrativeResponse.RequiresHumanReview = false` and the bot posts directly without a Human DM action.

**Rationale:** Some campaigns may want a faster play experience where the Human DM trusts the AI output. The flag is campaign-level (not global) to allow per-campaign control. Default is `false` — safety-first; explicit opt-in to auto-approve.

**Consequences:** Rory adds columns to the `Campaigns` table in the `AddNarrativeEngineSchema` migration. Clara exposes the toggle prominently in the management UI with a visual warning (yellow border) when enabled.

---

## 4. Location description caching — generated once, stored on node, Human DM editable

**Decision:** `LocationNode` has two description fields: `Description` (Human DM authored, always present) and `GeneratedDescription` (nullable, set by Ollama on first visit). A third flag, `DescriptionEditedByHumanDm` (bool, default `false`), is set when the Human DM saves a custom description via the management UI.

**Rules:**
- If `DescriptionEditedByHumanDm = true` → use `GeneratedDescription` (the DM-edited value), skip Ollama always
- If `GeneratedDescription` is not null and `LocationDiscovery` record exists → use cache, skip Ollama
- Otherwise (first visit, no DM edit) → call Ollama, store result in `GeneratedDescription`
- If Ollama unavailable → fall back to `Description` (Human DM authored), leave `GeneratedDescription` null for retry

**Rationale:** Calling Ollama on every room visit would be expensive and inconsistent (descriptions would vary per visit). Caching gives players a consistent world. Human DM editorial control is paramount — once they edit a description, it's fixed.

**Consequences:** `ILocationEngine` must load both the `LocationDiscovery` record and the `LocationNode.DescriptionEditedByHumanDm` flag before deciding whether to call `INarrativeEngine`. The "Regenerate with AI" button in the dungeon builder UI resets `DescriptionEditedByHumanDm = false` and clears `GeneratedDescription` — next visit regenerates.

---

## 5. Location hierarchy — World → Region → Settlement → District/Landmark → LocationNode (self-ref) → Exit

**Decision:** Upper-tier geography uses dedicated entities (Region, Settlement, District, Landmark) because they have distinct attributes and query patterns. Room-level and dungeon-level geography uses a single self-referencing `LocationNode` entity covering Buildings, Dungeon Levels, Rooms, Ruins, and Wilderness areas.

**Rationale:** Dedicated upper-tier entities give Clara a clean world-map view without complex type-discriminator queries. The `LocationNode` self-reference handles arbitrarily deep dungeon trees without a fixed-depth schema. This avoids the schema explosion of dedicated Room/Level/Building tables while keeping upper geography queryable by type.

**Consequences:** Fuzzy name matching for `/travel` and `/go` commands must search across Settlement, District, Landmark, and LocationNode tables. Rory must implement a unified name resolution query. The `CampaignLocation` entity tracks both a `CurrentLocationNodeId` (for dungeon/building mode) and a `CurrentSettlementId` (for city mode) — one is active at a time.

---

## 6. CampaignLocation as single current-position record per campaign (not event-sourced)

**Decision:** One `CampaignLocation` row per campaign, upserted on every move. It stores: `CurrentLocationNodeId` (nullable), `CurrentSettlementId` (nullable), `CurrentRegionId` (required), `LastMovedAt`.

**Rationale:** The primary use case is "where is this campaign right now?" — a simple point-in-time query. Event sourcing the movement history would add complexity with no current benefit. Movement history can be inferred from `NarrativeLog` entries (which record location context) if needed in future. The bot restarts cleanly because `CampaignLocation` persists state.

**Consequences:** No movement replay or undo. If a Human DM wants to teleport a party, they update `CampaignLocation` directly via the management UI (a future `/dm teleport` command or direct UI edit). Rory must ensure the upsert is atomic to avoid race conditions if two players issue commands simultaneously.

---

## 7. LocationDiscovery for per-campaign room tracking (not shared across campaigns)

**Decision:** `LocationDiscovery` is a composite-PK join table: `(CampaignId, LocationNodeId)`. Two campaigns in the same dungeon have independent discovery records.

**Rationale:** Each campaign has its own narrative history. Campaign A may have found a secret passage that Campaign B has not. Sharing discovery state would contaminate the narrative (hidden exits would appear pre-discovered for new campaigns). Per-campaign scoping is the only correct model for a DM-run tabletop sim.

**Consequences:** `GetAvailableExitsAsync` must filter exits by the calling campaign's `LocationDiscovery` records (hidden exits only shown if discovered by *this* campaign). Danny must test the two-campaign isolation scenario explicitly.

---

## 8. Ollama called fresh for travel narrative; cached for room descriptions

**Decision:** Room descriptions (`GenerateLocationDescriptionAsync`) are cached after first generation (see ADR #4). Travel narratives (`GenerateSceneDescriptionAsync`) are called fresh on every `/travel` command.

**Rationale:** Room descriptions should be consistent — players should see the same dungeon room each time they enter it. Travel narratives describe a journey in motion; the context changes every time (different party composition, different weather, different recent events). Caching travel narrative would result in repetitive "you walk through the forest" text regardless of current circumstances.

**Consequences:** Travel commands always incur an Ollama round-trip (subject to Human DM approval flow). Room visits after the first are instant (no Ollama call). Missy must ensure travel prompt context always includes current scene state to produce varied output.
