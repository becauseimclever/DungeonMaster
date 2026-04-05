# Audit Spec #10 — Compliance & Completion Review: Specs #1–#9

| Field | Value |
|---|---|
| **Feature** | Periodic Audit — Specs #1–#9 |
| **Issue** | [#10](https://github.com/becauseimclever/DungeonMaster/issues/10) |
| **Status** | Approved |
| **Author** | The Doctor (Fortinbra) |
| **Date** | 2026-04-06 |

---

## Overview

This is the **first periodic audit** for the DungeonMaster project. Every tenth issue is reserved for an architectural audit that looks back at the previous ten specs: checking compliance with the engineering standards in `copilot-instructions.md`, assessing completion status, documenting findings, and recommending the next phase of work.

This audit covers **specs #1 through #9** in their entirety.

Audit period spans from the initial solution scaffold (spec #1, 2026-04-04) to character sheet setup (spec #9, 2026-04-05). In that two-day window, nine specs were written and approved, two were fully implemented (#1, #2), and seven are awaiting implementation.

---

## Compliance Check

The following rules are drawn directly from `copilot-instructions.md`. Each is evaluated against all nine specs.

### TDD — Write the failing test first. Always. No exceptions.

**Status: ✅ Honoured in structure — ⚠️ Implementation gate not yet triggered**

All specs #1–#9 contain a **Test Scenarios** section marked `⚠️ COMPLETE BEFORE IMPLEMENTATION` with an explicit TDD gate: "Danny writes failing tests from this section before any implementation begins." The structural commitment is present and unambiguous.

However, only specs #1 and #2 have been implemented. The remaining seven (specs #3–#9) are Approved but have zero production code. The TDD gate has never been violated — but it has not yet been exercised on any feature code beyond the scaffold. The gate must be rigorously honoured when implementation begins on specs #3–#9.

**Spec #2 note:** CI/CD workflows are infrastructure, not application code. The Test Scenarios section correctly identifies these as workflow integration tests verified by observing actual GitHub Actions runs, not unit tests. This is a pragmatic and acceptable position.

### SOLID Principles + Clean Code

**Status: ✅ Honoured**

All specs describe single-responsibility entities (e.g., `Campaign` in Core, `ICampaignRepository` in Core, EF Core implementation in Infrastructure — each with one reason to change). Interface segregation is consistently applied: `ICatalogItemRepository<T>` is split into `IWeaponRepository`, `IArmorRepository`, `ISpellRepository`, `IMiscItemRepository` rather than one fat repository. All specs mandate constructor injection via .NET DI with no service locator references.

### CQRS — No MediatR, direct handlers

**Status: ✅ Honoured**

MediatR does not appear in any spec. Specs #3–#9 all describe named command handler classes (e.g., `InitializeCampaignCommandHandler`, `UpdateCampaignChannelCommandHandler`, `CreateCustomRulesetCommandHandler`) used directly from API controllers. No pipeline abstractions or generic handler interfaces are proposed.

### REST Best Practices

**Status: ✅ Honoured**

All API specs use correct HTTP verbs and status codes:
- `POST` → `201 Created` with body
- `GET` collection → `200 OK` with wrapper object
- `PUT` full replace → `200 OK` with updated body
- `PATCH` partial → `200 OK` (spec #9 HP tracker)
- `DELETE` → `204 No Content`
- Conflict → `409 Conflict`
- Validation failure → `400 Bad Request`
- Auth failure → `401 Unauthorized`
- Not found → `404 Not Found`

URL naming is resource-based throughout: `/api/campaigns/{id}/players`, `/api/rulesets/custom/{rulesetId}/rules`, `/api/characters/{playerCharacterId}/sheet`.

### Custom CSS Only — No Bootstrap, Tailwind, or other third-party CSS frameworks

**Status: ✅ Honoured in spec**

Spec #3 explicitly defines a custom CSS framework with four theme files (`default.css`, `dark.css`, `arcane.css`, `dungeon.css`) and a full CSS custom properties contract (`--color-primary`, `--spacing-md`, `--font-family-base`, etc.). All subsequent UI specs (#4–#9) reference `var(--color-*)` and `var(--spacing-*)` exclusively — never inline styles or third-party class names. The prohibition is respected.

### Blazor Code-Behind Pattern

**Status: ✅ Honoured**

Every component table in every UI spec lists both `.razor` and `.razor.cs` file pairs. Spec #1 establishes this as a build-level requirement enforced by the PR checklist. Specs #3–#9 list 30+ component pairs, all following the pattern. The existing `MainLayout.razor` / `MainLayout.razor.cs` and `NavMenu.razor` / `NavMenu.razor.cs` in the repo confirm the pattern is being applied in practice.

### NuGet Licensing — MIT/Apache; no FluentAssertions, no AutoMapper

**Status: ✅ No violations in specs — ⚠️ Not yet enforced at implementation level**

No spec references FluentAssertions or AutoMapper. However, none of the approved specs (#3–#9) document their NuGet dependencies explicitly (no package list per spec). This is acceptable since packages are confirmed at implementation time — but it means there is no spec-level audit trail for licensing compliance. Implementers must verify each new package against the policy before use.

### Moq as mocking library

**Status: ✅ Honoured in instruction; not yet exercised**

Spec #1 names xUnit and bUnit as test frameworks. The mocking library constraint lives in `copilot-instructions.md` and has not been violated. Since no feature tests have been written yet (only the empty scaffold), the constraint has not been exercised. Danny must reference this rule when writing tests for specs #3–#9.

### StyleCop — Latest beta/preview (1.2.0-beta.556)

**Status: ✅ Referenced in spec #1 — ⚠️ Version pinning not verified in spec**

Spec #1 states: "StyleCop.Analyzers enabled on all projects via `Directory.Build.props`." The `copilot-instructions.md` says "Use the **latest beta/preview** version" and the project standard is `1.2.0-beta.556`. Spec #1 does not pin the version explicitly — it relies on `Directory.Build.props` to do so. This is acceptable; the spec documents the intent and the props file is the authoritative source. However, `Directory.Build.props` should be verified to confirm the correct version is pinned.

### Human DM Has Final Override Over AI DM

**Status: ✅ Structurally embedded; not yet stated as an explicit design principle per spec**

The "human DM has final say" principle is structurally embodied in every spec:
- Spec #4: Human DM edits world, regions, factions, NPCs, PCs via management UI
- Spec #5: Human DM controls which rulesets the AI uses, defines custom rules
- Spec #6: Human DM controls which items are `IsAvailable` for the AI to introduce
- Spec #7: Human DM controls campaign status transitions; AI acts within that context
- Spec #8: Human DM controls which players are in the campaign
- Spec #9: Human DM controls character class/race availability flags

This is good design. However, **no spec contains an explicit statement** of this principle (e.g., "The human DM's configuration is the authoritative context fed to Ollama; the AI may not override it."). Future specs that introduce Ollama integration must state this principle explicitly in their Architecture Notes.

### PostgreSQL + EF Core — Repository Pattern, Core Interfaces

**Status: ✅ Honoured**

All data-bearing specs (#3–#9) define repository interfaces in `DungeonMaster.Core` and EF Core implementations in `DungeonMaster.Infrastructure`. Specs include migration names (`AddCampaignTable`, `AddCampaignPlayersTable`, etc.) and document table schemas with column types. Fluent API is the implied approach (no data annotations mentioned). The pattern is consistent throughout.

### Ollama via HTTP for NLP — INarrativeEngine interface, OLLAMA_BASE_URL

**Status: ⚠️ Not yet specced**

The Ollama integration is referenced as a "future spec" or "Missy's domain" in specs #4, #5, #6, #7, and #9. No spec has defined `INarrativeEngine`, the `OllamaHttpClient`, prompt strategy objects, or conversation context management. `OLLAMA_BASE_URL` is not mentioned in any deployment notes yet. **This is the largest unaddressed gap in the spec set.**

### Docker — Hardened Images for Pi 5 (arm64)

**Status: ✅ Honoured**

Spec #2 fully specifies the multi-stage Docker build, `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` as the runtime base (non-root UID 1654, no shell, read-only filesystem), multi-arch matrix (`linux/amd64` + `linux/arm64` for Pi 5 Cortex-A76), and Pi 5 SSH deploy step. The `Dockerfile`, `Dockerfile.prebuilt`, and `docker-compose.pi.yml` all exist in the repository.

### Character Options Constrained to FK References

**Status: ⚠️ Partially honoured — Conflict between spec #4 and spec #9**

See **Findings** section for a detailed analysis. Spec #9 correctly uses `CharacterClassId` (FK) and `CharacterRaceId` (FK) on the `CharacterSheet` entity. However, spec #4's `PlayerCharacters` table schema defines `Race varchar(100)` and `Class varchar(100)` as free-text strings — directly contradicting the FK-constraint requirement.

Additionally, spec #9 explicitly acknowledges that **known spells are stored as text arrays** ("this spec stores spell names as text array for now, migration to FKs in future spec"). This is a deliberate technical debt that must be resolved before the character-to-spell relationship is authoritative.

### Specs Lifecycle — Draft → Approved → Implemented → Closed

**Status: ⚠️ Inconsistent status labelling**

Specs #1 and #2 use `Status: Done`. Specs #3–#9 use `Status: Approved`. The `copilot-instructions.md` lifecycle is **Draft → Approved → Implemented → Closed**. "Done" is not a valid lifecycle status. Specs #1 and #2 should be retrospectively relabelled:
- `Status: Done` → `Status: Closed` (both are fully implemented and merged)

No spec currently shows `Status: Implemented` (feature code written, PR open or merged, issue not yet closed). This state will be needed once implementation begins on specs #3–#9.

---

## Completion Check

| Spec | Status | Acceptance Criteria | Open Gaps | Known Blockers |
|---|---|---|---|---|
| **#1 — Solution Structure** | Closed (labelled Done) | All 11 projects exist; build and test pass | None identified | None |
| **#2 — GitHub Actions CI/CD** | Closed (labelled Done) | Workflows, Dockerfiles, compose files all present | Pi 5 secrets may not be configured yet | SSH secrets not yet confirmed |
| **#3 — UI Shell** | Approved | TitleBar, RightPanel, ThemeProvider, ThemePicker, UserMenu, CSS framework | MainLayout + NavMenu exist; 5 of 7 components + entire CSS framework not yet built; no DB migration for Themes/UserPreferences | Auth spec (#N) not yet written |
| **#4 — World Building** | Approved | All 5 entities, 5 repository interfaces, 6 Blazor pages, migration | No implementation started; Core and Infrastructure projects are empty | Depends on: Infrastructure/DbContext spec (not written), Auth spec (not written) |
| **#5 — Ruleset Management** | Approved | Base/Custom/HouseRules entities, repositories, API, Blazor pages | No implementation started | Depends on: #4 (world building entities), Infrastructure/DbContext spec, Auth spec |
| **#6 — Item Catalog** | Approved | TPH item hierarchy, repositories, API, Blazor pages | No implementation started | Depends on: Infrastructure/DbContext spec, Auth spec |
| **#7 — Campaign Initialization** | Approved | Campaign entity, Discord slash commands, Blazor pages, migration | No implementation started | Depends on: #4 (World FK), #5 (optional Ruleset FK), Infrastructure/DbContext spec, Auth spec |
| **#8 — Player Enrollment** | Approved | CampaignPlayer join entity, Discord button interactions, Blazor tab | No implementation started | Depends on: #4 (PlayerCharacter FK), #7 (Campaign FK) |
| **#9 — Character Sheet Setup** | Approved | CharacterSheet entity, AbilityScores value object, CharacterClass/Race entities, Discord multi-step modal, Blazor editor | No implementation started; spell storage uses text array (technical debt acknowledged) | Depends on: #4 (PlayerCharacter FK), #6 (Spell items), #8 (CampaignPlayer) |

**Summary:** 2 of 9 specs are implemented (22%). 7 of 9 are Approved with complete spec documentation but zero production code. No features are partially implemented — the implementation boundary is clean at the scaffold line.

---

## Findings

The following findings represent either a rule violation or an incomplete acceptance criterion that requires action before implementation proceeds.

### Finding F-01 — Spec #4: PlayerCharacter uses free-text Race and Class (FK constraint violation)

**Severity: High**

Spec #4 (`4-world-building.md`, Database schema changes section) defines the `PlayerCharacters` table with columns `Race varchar(100)` and `Class varchar(100)` as free-text strings. This directly violates the `copilot-instructions.md` rule: "Character options constrained to FK references."

Spec #9 corrects this in `CharacterSheet` by introducing `CharacterClassId` (FK to `CharacterClasses.Id`) and `CharacterRaceId` (FK to `CharacterRaces.Id`). But spec #9 does not retroactively fix spec #4's `PlayerCharacter` entity — it defines a separate `CharacterSheet` entity that has the FK references, while `PlayerCharacter` still carries orphaned free-text columns.

**Required action:** Before implementing spec #4, the `PlayerCharacter` entity definition must be amended to remove `Race` and `Class` free-text columns (or leave them for backward compat and add FKs). Spec #4 should reference spec #9's `CharacterClass` and `CharacterRace` entities as FKs. A new spec (#22 per recommendations below) is the right vehicle for this resolution.

### Finding F-02 — Spec #9: Known spells stored as text array (FK constraint violation, acknowledged debt)

**Severity: Medium**

Spec #9 explicitly states: "this spec stores spell names as text array for now, migration to FKs in future spec." While the technical debt is acknowledged, it still constitutes a violation of the FK-constraint rule for character options.

**Required action:** A follow-up spec must be created to migrate `KnownSpells` from text array to FK references into `CatalogItems` where `Discriminator='Spell'`. This is already implied but not yet specced.

### Finding F-03 — No Infrastructure / DbContext spec exists

**Severity: High**

Seven specs (#3–#9) define database tables, migrations, and repository implementations — but there is no spec defining:
- The `AppDbContext` class, its entity registrations, and Fluent API configuration
- The EF Core migration runner invocation in `Program.cs`
- Seeding strategy (base rulesets in spec #5, character classes/races in spec #9)
- Database connection string configuration in `appsettings.json` / environment variables
- `IDesignTimeDbContextFactory` for running migrations locally

Without this spec, every implementation spec that involves a migration is making assumptions about a foundation that has not been defined.

**Required action:** Create spec #11 (EF Core DbContext Infrastructure) before any implementation spec proceeds.

### Finding F-04 — No Authentication / Authorization spec exists

**Severity: High**

Every API spec from #3 onwards marks all endpoints as `Auth: Bearer token`. Spec #3 assumes `GET /api/auth/me` exists and is consumed by the UI Shell. The `UserPreferences` table (spec #3) and `Users` table (implied by `UserPreferences.UserId` FK) have no spec defining them.

Campaign management (spec #7) requires Discord's "Dungeon Master" role check. This role-based authorization has no spec.

**Required action:** Create an Authentication & Authorization spec before implementing any feature spec that requires Bearer token auth — which is all of them (#3–#9).

### Finding F-05 — No Ollama integration spec exists

**Severity: Medium (increasing urgency)**

Specs #4, #5, #6, #7, and #9 all contain an "NLP / AI Behaviour — N/A" section with notes deferring Ollama integration to a future spec. The `INarrativeEngine` interface mandated in `copilot-instructions.md` has no spec defining its signature, the HTTP client, prompt strategy objects, or conversation context lifecycle.

**Required action:** Create an Ollama integration spec before any Discord gameplay command spec is written.

### Finding F-06 — Spec status labels use "Done" instead of lifecycle terms

**Severity: Low**

Specs #1 and #2 use `Status: Done` which is not part of the defined lifecycle (Draft → Approved → Implemented → Closed). This is cosmetic but will cause confusion as the lifecycle grows.

**Required action:** Retcon specs #1 and #2 to use `Status: Closed`.

### Finding F-07 — No Discord end-to-end gameplay specs exist

**Severity: Medium**

Specs #7 (campaign init), #8 (player enrollment), and #9 (character sheets) define the Discord command layer for setup. But there are no specs for the actual gameplay commands the players will use during a live session: `/play`, `/roll`, `/action`, `/describe`, or the narrative pipeline that feeds player input through Ollama and returns AI narration to the Discord channel.

**Required action:** At minimum, spec #21 (Discord Gameplay Commands) should be written after the Ollama integration spec is in place.

### Finding F-08 — Spec #3 UI Shell has partial implementation without a corresponding issue/PR

**Severity: Low**

`MainLayout.razor` / `.razor.cs` and `NavMenu.razor` / `.razor.cs` exist in the repository. Spec #3 is still marked `Approved`, not `Implemented`. The acceptance criteria for spec #3 include TitleBar, RightPanel, ThemeProvider, ThemePicker, UserMenu, and the full CSS framework — none of which exist yet. The partial work means spec #3 is in a liminal implementation state.

**Required action:** Track spec #3 implementation under a formal PR and update its status to `Implemented` when all acceptance criteria are met.

---

## Recommendations

Based on the compliance findings and the current implementation gap (7 unimplemented specs), the following 12 issues are recommended for the next phase. They are ordered by dependency — prerequisites first.

### #11 — EF Core DbContext Infrastructure Setup

**Rationale:** Every feature spec from #3 onwards requires a working `AppDbContext`. This is the single highest-priority unaddressed gap. Define: `AppDbContext` with all entity registrations, Fluent API configuration conventions (e.g., `HasKey`, `HasIndex`, owned entities pattern for value objects), the `IDesignTimeDbContextFactory` implementation, `MigrateAsync()` invocation in `Program.cs` on startup, and PostgreSQL connection string binding from `ConnectionStrings__AppDb` environment variable. Also define the seeding infrastructure for reference data (base rulesets, default character classes/races).

### #12 — Authentication & Authorization

**Rationale:** Every API spec requires Bearer token auth. Spec #3 (UI Shell) consumes `/api/auth/me`. Without this spec, no feature can be deployed securely and the login flow cannot be built. Define: `User` entity, JWT generation + validation, `/api/auth/login` endpoint, `/api/auth/me` endpoint, `UserPreferences` entity (from spec #3's schema), Discord guild role mapping (for "Dungeon Master" role check in specs #7–#9), and authorization policies (`Dungeon Master` policy, `Player` policy).

### #13 — UI Shell Implementation (Spec #3 Formal Implementation Spec)

**Rationale:** Spec #3 is Approved but partially started. This implementation spec drives completion: TitleBar, ThemeProvider, ThemePicker, UserMenu, RightPanel components; full CSS framework (shell.css + 4 theme files); LocalStorage nav collapse persistence; `GET /api/themes` endpoint; cascading theme parameter. Dependency: spec #12 (auth, for `GET /api/auth/me`).

### #14 — World Building Implementation (Spec #4 Formal Implementation Spec)

**Rationale:** World Building is the foundation for Campaigns (#7), Player Enrollment (#8), and Character Sheets (#9) via FK relationships. Implement: all 5 domain entities, 5 repository interfaces + EF Core implementations, all API controllers, all Blazor pages, migration `AddWorldBuildingEntities`. **Must also resolve Finding F-01:** remove `Race` and `Class` free-text columns from `PlayerCharacter` and replace with `CharacterClassId` / `CharacterRaceId` FKs (sourced from spec #9's reference data tables). Dependency: specs #11 and #12.

### #15 — Ruleset Management Implementation (Spec #5 Formal Implementation Spec)

**Rationale:** Rulesets are referenced as an optional FK in campaigns (`ActiveRulesetId`) and will be consumed by the Ollama narrative spec. Implement: `BaseRuleset`, `CustomRuleset`, `RuleOverride`, `HouseRules` entities; all repositories; all API controllers; all Blazor pages; base ruleset seed data (D&D 5e SRD placeholder); migration `AddRulesetEntities`. Dependency: specs #11, #12.

### #16 — Item Catalog Implementation (Spec #6 Formal Implementation Spec)

**Rationale:** Spells in the item catalog are referenced by character sheets. Required before spec #9 implementation can complete. Implement: TPH hierarchy (`CatalogItem`, `Weapon`, `Armor`, `Spell`, `MiscItem`), `ICatalogItemRepository<T>` and typed sub-interfaces, all API controllers, all Blazor pages, migration `AddCatalogItems`. Dependency: specs #11, #12.

### #17 — Campaign Initialization Implementation (Spec #7 Formal Implementation Spec)

**Rationale:** Campaign entity is the root aggregate for the Discord gameplay loop. Implement: `Campaign` entity, `ICampaignRepository`, `CampaignsController`, Discord slash commands (`/campaign start`, `/campaign status`, `/campaign start-session`, `/campaign pause`, `/campaign end`), Blazor pages (`CampaignList`, `CampaignDetail`, `CampaignChannelModal`, `CampaignStatusButtons`), migration `AddCampaignTable`. Dependency: specs #11, #12, #14 (World FK), #15 (optional Ruleset FK).

### #18 — Player Enrollment Implementation (Spec #8 Formal Implementation Spec)

**Rationale:** Party composition is required before character sheets can be created. Implement: `CampaignPlayer` entity, `ICampaignPlayerRepository`, Discord button interaction handlers (Accept/Decline), `/campaign invite` slash command, `PlayerEnrollmentList` and `InvitePlayerModal` Blazor components, migration `AddCampaignPlayersTable`. Dependency: specs #14, #17.

### #19 — Character Sheet Setup Implementation (Spec #9 Formal Implementation Spec)

**Rationale:** Character sheets are the primary context fed to Ollama for personalized narration. Implement: `CharacterSheet` entity with `AbilityScores` owned value object, `CharacterClass`/`CharacterRace` reference entities, `ICharacterSheetRepository`, Discord multi-step modal flow (`/character create`), `HpTracker`, `CharacterSheetEditor` full-screen modal, migrations `AddCharacterReferenceData` and `AddCharacterSheetTable`. Dependency: specs #14, #16, #18.

### #20 — Ollama Narrative Engine Integration

**Rationale:** Without the Ollama integration, the bot cannot generate any AI narrative — making the entire Discord gameplay loop impossible. Define and implement: `INarrativeEngine` interface (in Core), `OllamaHttpClient` (in Infrastructure), `PromptStrategy` abstraction, system prompt assembly from world/ruleset/character context, conversation turn management, `OLLAMA_BASE_URL` environment variable wiring, `OllamaConfig` strongly-typed settings class. This spec unblocks all future AI-driven gameplay specs. Dependency: specs #11, #14, #15, #19 (for full context assembly).

### #21 — Discord Gameplay Commands (Live Session)

**Rationale:** The entire purpose of DungeonMaster is a live Discord session driven by the AI DM. Define and implement: `/play` (player narrative action), `/roll` (dice roll adjudication), `/describe` (DM requests AI narrative description), session start/end lifecycle, narrative pipeline (`player input → prompt assembly → Ollama → formatted Discord embed`), per-session conversation history management, DM override of AI narrative. Dependency: specs #17, #18, #19, #20.

### #22 — PlayerCharacter Race/Class Schema Correction

**Rationale:** Resolves **Finding F-01**. The `PlayerCharacter` entity in spec #4 uses free-text `Race` and `Class` columns. This migration spec adds `CharacterClassId` (FK to `CharacterClasses.Id`) and `CharacterRaceId` (FK to `CharacterRaces.Id`) to the `PlayerCharacters` table, back-fills existing rows using a lookup by name (for the 5 seed classes and 5 seed races), and then drops the free-text columns. Also migrates `KnownSpells` text-array columns on `CharacterSheet` to a proper join table resolving **Finding F-02**. Dependency: specs #14, #15, #16, #19.

---

## Acceptance Criteria

### Functional

- [ ] All findings from the Compliance Check section are documented with spec number and clause
- [ ] All findings from the Findings section are documented with severity, root cause, and required action
- [ ] All recommendations are listed with concrete spec titles and rationale
- [ ] Finding F-01 (PlayerCharacter FK conflict) has a recommended resolution spec assigned (#22)
- [ ] Finding F-03 (no DbContext spec) is addressed by recommendation #11
- [ ] Finding F-04 (no auth spec) is addressed by recommendation #12
- [ ] Finding F-05 (no Ollama spec) is addressed by recommendation #20

### Process

- [ ] The Doctor has reviewed all nine prior specs and signed off on this audit
- [ ] The Doctor has confirmed the recommended issue order reflects the correct dependency graph
- [ ] All open issues (#3–#9) remain valid and are not superseded by this audit

### Definition of Done

- [ ] This audit spec file is committed to `docs/specs/10-audit-specs-1-9.md`
- [ ] GitHub issue #10 exists and links to this file
- [ ] The findings have been communicated to the team
- [ ] The next phase of implementation (beginning with #11) is unblocked

---

## The Doctor's Sign-Off

I have read all nine prior specs in full and reviewed the repository state as of 2026-04-06. The spec set is internally consistent, well-structured, and follows the engineering standards with two high-severity gaps (no DbContext spec, no auth spec) and one medium-severity data model conflict (PlayerCharacter free-text race/class vs. the FK constraint rule). Seven specs are ready to implement as soon as the infrastructure foundation (#11) and authentication (#12) are in place.

The recommended 12-issue roadmap above provides a clear, dependency-ordered path from current state (scaffold only) to a live Discord session powered by an AI Dungeon Master.

— *The Doctor*
