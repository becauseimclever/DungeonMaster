# Audit Spec #20 — Compliance & Completion Review: Specs #11–#19

| Field | Value |
|---|---|
| **Feature** | Periodic Audit — Specs #11–#19 |
| **Issue** | [#20](https://github.com/becauseimclever/DungeonMaster/issues/20) |
| **Status** | Draft |
| **Author** | The Doctor (Fortinbra) |
| **Date** | 2026-04-09 |

---

## Overview

This is the **second periodic audit** for DungeonMaster. Every tenth issue is reserved for an architectural audit of the previous nine specs, checking compliance with `copilot-instructions.md`, completion status, cross-spec consistency, and next-step priorities.

This audit covers **specs #11 through #19** (EF Core through Enemy System).

---

## Rules Compliance Check (Specs #11–#19)

### TDD — tests written before implementation
**Status: ✅ Structured in all specs; ⚠️ open specs pending**
- Specs #11–#18 include Test Scenarios with the TDD gate. Spec #19 includes Test Scenarios but lacks the rest of the standard completion sections.
- Issues closed (#12, #13, #14, #15, #17, #18) imply tests were written and passing; keep evidence in CI history.
- Open specs (#11, #16, #19) still require Danny’s failing tests before any implementation.

### SOLID + Core/Infrastructure separation
**Status: ✅ Honoured**
- Each spec defines interfaces in `DungeonMaster.Core` and infrastructure implementations in `DungeonMaster.Infrastructure` (e.g., `INarrativeEngine`, `ILocationEngine`, `IAiActionDispatcher`, `IDiceService`, `IImageService`, `IOllamaModelRegistry`).
- Spec #11 explicitly prohibits EF Core references in Core.

### CQRS — commands and queries separated
**Status: ⚠️ Needs explicit separation in several specs**
- Spec #11 shows command/query handlers in the data-flow diagram.
- Specs #13–#19 mostly describe service interfaces that mix reads and writes. Implementation must still split command/query handlers even if a single service interface is listed. Recommend updating specs to call this out explicitly.

### REST — correct verbs and status codes
**Status: ✅ Honoured in spec contracts**
- All API contracts specify verbs and standard status codes (201/200/204/400/401/403/404/409/503). Verify during implementation.

### No FluentAssertions / AutoMapper / MediatR
**Status: ✅ Honoured**
- None of the specs introduce or reference these packages.

### Moq for mocking, Shouldly for assertions
**Status: ✅ Honoured**
- Spec #13 explicitly uses `Mock<INarrativeEngine>`. No competing libraries appear.

### MIT/Apache licence only
**Status: ✅ Honoured**
- No non-permissive packages referenced in specs #11–#19.

### No data annotations in Core entities (Fluent API only)
**Status: ✅ Honoured**
- Spec #11 mandates no EF attributes in Core. All later specs assume Infrastructure mappings.

### UTC timestamps only
**Status: ✅ Honoured**
- Specs consistently use `timestamptz` or `...Utc` fields (e.g., `RolledAtUtc`, `StoredAt`, `ConfiguredAt`, `StartedAt/EndedAt`).

### Dice RNG must use RandomNumberGenerator (Spec #16)
**Status: ✅ Honoured**
- Spec #16 explicitly requires `System.Security.Cryptography.RandomNumberGenerator`.

### Blazor code-behind pattern
**Status: ⚠️ Partial in spec text**
- Specs #12, #13, #14, #15, #17, #18 explicitly require `.razor` + `.razor.cs`.
- Spec #16 UI section and Spec #19 UI section do not restate the requirement — implementation must still comply.

### Custom CSS only (no Bootstrap/Tailwind)
**Status: ⚠️ Partial in spec text**
- Specs #13, #14, #15, #17, #18 specify `var(--...)` usage.
- Spec #16 and #19 UI sections do not explicitly restate the custom CSS-only rule.

### Discord ID ulong→long EF conversion
**Status: ⚠️ Needs explicit mention where Discord IDs are stored**
- Spec #13 stores `NarrativeLogs.DiscordChannelId` as `bigint` but does not call out the `ulong`→`long` converter rule.

### Human DM final say preserved
**Status: ✅ Honoured**
- Specs #13, #15, and #19 explicitly preserve Human DM authority and override flow.

### Autopilot flag respected
**Status: ✅ Honoured**
- Specs #13, #15, and #19 gate AI execution on `AutoApproveNarrative` / autopilot settings.

---

## Completed Tasks (Issues Closed)

Based on GitHub issue state:
- ✅ **#12 Auth/OIDC**, **#13 Narrative Engine**, **#14 Location Engine**, **#15 AI Action System**, **#17 Image Management**, **#18 Ollama Model Config** — closed and considered implemented/verified.
- 🚧 **#11 EF Core**, **#16 Dice Engine**, **#19 Enemy System** — open and not yet complete.

---

## Gaps and Concerns

1. **AI action naming drift:** Spec #15 defines `TriggerEncounterAction`, while spec #19 fulfils encounter spawning via `SpawnEncounterAction` plus new `EnemyBehaviorAction` / `DefeatEnemyAction`. Align action names and update the `AiActionType` enum and handler list.
2. **Dice action not in AI Action System:** Spec #16 introduces `RollDiceAction`, but spec #15’s action list does not include it. Update spec #15 to avoid implementation divergence.
3. **Model configuration overlap:** Spec #13 uses `Campaign.OllamaModel`, while spec #18 introduces `NarrativeModelOverride` + registry. Resolve which field is authoritative (or map `OllamaModel` → override).
4. **Spec #19 missing completion scaffolding:** No Acceptance Criteria, Agent Work Breakdown, or Definition of Done section. Add these to keep spec quality consistent.
5. **Discord ID conversion clarity:** Spec #13 should explicitly state the `ulong`→`long` EF conversion for `DiscordChannelId`.
6. **Endpoint mismatch risk:** Spec #19 `POST /api/encounters/{id}/defeat-enemy/{enemyId}` conflicts with `DefeatEnemyAsync(Guid encounterEnemyId)`. Align parameter naming/identity.

---

## Suggested Next Directions (Priority Order)

1. **Spec #21 — Discord Gameplay Commands** (player session commands + narrative input routing; integrates with narrative + action systems)
2. **Spec #22 — Battle System** (initiative, turn order, encounter resolution; replaces `TriggerEncounterAction` stub)
3. **Spec #23 — Campaign Dashboard UI** (encounter monitoring, narrative approvals, AI action review)
4. **Spec #24 — Player Character UI** (character sheet management and live updates, integrates with dice/encounters)
5. **Spec #25 — Combat Log & Event Timeline** (unified audit log for narrative, actions, dice, encounters)
6. **Spec #26 — Session Playback / Summaries** (exportable narrative summary, DM recap tooling)

---

## Architecture Health

Overall architecture remains healthy: Core/Infrastructure separation is consistent, the spec set aligns with SOLID, and the Human DM authority rule is strongly embedded in AI-facing systems. The main risks are **cross-spec drift** (AI action naming, model configuration fields) and **documentation gaps** (spec #19 missing completion scaffolding, CQRS separation not explicit). Addressing those will keep implementation predictable and prevent later refactors.

