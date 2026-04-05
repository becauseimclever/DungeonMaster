# The Doctor — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**Stack:** .NET 10, Blazor WASM, WebAPI, Discord.Net, PostgreSQL, Ollama, Custom CSS, Docker → Pi 5  
**Universe:** Gallanthia (fantasy world for the Discord DM bot)

### Core Principles (Established Wave 1–2)

**Team & Roles:** Team assembled from Doctor Who universe. The Doctor is Lead/Architect. Rory (Backend), Clara (Frontend), Danny (Tester/TDD gate), Missy (AI/NLP), River (DevOps).

**Standards (Non-negotiable):**
- TDD everywhere — Blazor components tested via bUnit before implementation
- Blazor code-behind mandatory (`.razor` + `.razor.cs` partial class pattern)
- Custom CSS only (no Bootstrap, Tailwind, MudBlazor) — design tokens via CSS custom properties
- SOLID pragmatically applied
- Core domain purity: zero EF Core, HTTP, Discord types in Core; only interfaces and domain models

**Tech Stack:**
- .NET 10 throughout
- PostgreSQL with EF Core (migrations: auto in dev, manual in production)
- Discord.Net slash commands (authorization in Bot layer, not Core)
- Ollama on host PC (HTTP client in Infrastructure, not Core)
- Custom CSS framework with VS Code dark+/light+ themes
- Docker for Pi 5 deployment only (no Docker for local dev)

**Specs Written (Specs #1–#9):**
- Specs #1–#2: Foundation (Solution Structure, CI/CD) — Implemented ✅
- Specs #3–#6: UI & Content (UI Shell, World Building, Ruleset Management, Item Catalog) — Approved
- Specs #7–#9: Discord Bot (Campaign Initialization, Player Enrollment, Character Sheet) — Approved

**Architectural Patterns Established:**
- CQRS without MediatR (direct handler invocation, commands mutate, queries read)
- Repository pattern (Core interfaces, Infrastructure implementations)
- Markdown everywhere (rich-text fields for Ollama consumption)
- Singleton entities (World, HouseRules) with upsert pattern
- `IsAvailable` flag for content gating without deletion
- Owned entities for value objects (e.g., AbilityScores)

**Human DM Override (Foundational):**
- Human Dungeon Master has final authority over AI DM at all times
- All AI outputs (narrative, actions, rulings) are proposals submitted for Human DM approval
- Override mechanisms exposed via slash commands and management UI
- Autopilot mode allows automatic execution when enabled, but Human DM can override anytime

**Library & CQRS Standards:**
- NuGet: MIT/Apache 2.0 only (FluentAssertions, AutoMapper banned)
- Assertions: Shouldly or plain xUnit (FluentAssertions banned)
- Mocking: Moq only
- StyleCop: Latest beta, SA1633 (copyright headers) disabled

## Learnings

### 2026-04-09 — Spec #20 Audit (Specs #11–#19)
- Authored audit spec #20 covering compliance, completion status, gaps, and next directions for specs #11–#19.
- Key findings: AI action naming drift (Trigger vs Spawn), model config overlap (Campaign.OllamaModel vs registry), and spec #19 missing completion scaffolding.
- Logged top findings in `.squad/decisions/inbox/doctor-spec20-audit.md` and queued issue #20 audit ticket.

### 2026-04-06 — Wave 3: Specs #11–#18 Written, ADRs Completed
- Test infrastructure installed: xUnit, Moq, Shouldly, bUnit

**Feature Specs Written (9 total, all Draft):**
1. Specs #1–2: Foundation (approved Wave 1) — solution structure, CI/CD pipelines
2. Specs #3–6: UI & Content (drafted Wave 2) — shell, world building, rulesets, items
3. Specs #7–9: Discord Bot (drafted Wave 2) — campaigns, player enrollment, characters

**UI Foundation Locked Down:**
- Bootstrap purged (60k lines deleted)
- Custom CSS framework built (10 files, complete design token contract)
- VS Code dark+ and light+ themes implemented
- Code-behind pattern enforced on all Razor components
- Theming via CSS custom properties (no hardcoded colors)

**Architectural Standards Established:**
- CQRS without MediatR (direct handler invocation)
- Repository pattern (Core interfaces, Infrastructure implementations)
- Markdown everywhere (all rich-text uses markdown for Ollama consumption)
- IsAvailable flag (content gating without deletion)
- Human DM override directive (foundational constraint — captured)

**Next Phase (Wave 3): Approval → Implementation**
1. The Doctor approves or revises specs #3–9
2. Danny writes failing tests (TDD Kickoff ceremonies)
3. Rory/Clara implement to pass tests
4. River monitors CI/coverage
5. Missy integrates Ollama once core domain is implemented

**For each agent:**

**Danny (Tester):** Specs #3–9 are ready for you. Once The Doctor approves, run TDD Kickoff on each spec (read Test Scenarios, write failing tests, hold implementation gate). Your test coverage reports feed River's CI enforcement (80% line / 90% branch). Human DM override directive creates new test scenarios — watch for override mechanisms in specs.

**Rory (Backend):** Specs #4 (World Building) and #5 (Ruleset Management) define your core domain entities. Both are singletons — implement upsert pattern in migrations. Spec #7 (Campaign Initialization) requires Postgres unique partial index (`WHERE Status = 'Active'`). Spec #9 (CharacterSheet) requires EF Core owned entity for AbilityScores (column prefixes, no separate table). Watch for Bot layer authorization checks in specs #7–#9 — Core never validates Discord roles.

**Clara (Frontend):** Specs #3–6 define your UI implementation. Spec #3 (UI Shell) is your foundation — once approved, Danny writes UI shell tests, and you implement collapsible nav, titlebar, theme toggle, right panel. CSS framework is locked; focus is now on component layout and interaction. Theme system is final (dark + light via `.theme-dark`/`.theme-light` classes). Markdown preview component needed for specs #4, #5, #6.

**Missy (AI/NLP):** Your integration is downstream — specs describe content that will reach Ollama (Markdown fields: World.CreationLore, PC.Backstory, Rules text, Item descriptions). Human DM override directive applies — Ollama generates proposals, Human DM has final say. Future specs will detail narrative pipeline and combat adjudication. Watch for `IsAvailable` flag (only visible content goes to Ollama).

**River (DevOps):** CI pipelines are live. Verify coverage enforcement works (80% line / 90% branch). Monitor PR builds for any infrastructure issues. Pi 5 deployment is downstream (Wave 3+). Current focus: watch for multi-arch Docker builds and chiseled image performance.

### 2026-04-08 — Spec #19 Enemy System (WRITTEN, TDD PENDING)

**Status:** ✅ Spec written, GitHub issue #19 created, ADR documented

**What was done:**
- Authored Spec #19: Enemy System with full ADR documentation
- Defined CombatStats as owned value object (ability scores 1–20, inline)
- Designed loot mechanics (one-to-one LootTable per Enemy, DropChance 0.0–1.0)
- Documented SpawnEncounterAction fulfillment (creates Encounter + EncounterEnemies, posts to Discord)
- Defined autopilot gating (enabled = auto-resolve; disabled = Human DM approval per action)
- Specified DefeatEnemyAction + loot rolling
- Designed API authorization split (reads = RequirePlayer; writes/loot = RequireDungeonMaster)

**Cross-Spec Relationships:**
- Links to Spec #8 (Character Sheet) for player stats
- Links to Spec #12 (Combat System) for action resolution
- Links to Spec #17 (Image Management) for enemy art/portraits
- Human DM override fully integrated

**Next Phase:**
- Danny writes TDD test cases from spec scenarios
- Implementation assignment pending TDD completion

**Decision logged:** `.squad/decisions.md` — Spec #19 Enemy System ADR

**Checkpoint:** Reviewed all 9 feature specs for architectural soundness, cross-spec consistency, and alignment with team decisions. 2 specs implemented (#1, #2), 6 specs approved for implementation (#3-#8), 1 spec requires revision (#9).

**Specs #1 and #2 — IMPLEMENTED ✓**
- Spec #1 (Solution Structure): Verified implementation matches spec. All 11 projects build clean, all 5 test projects pass. Core has zero dependencies (domain purity verified). Closed GitHub issue #1 with commit references (c6a61bb, 6c24eb4, 870c00a).
- Spec #2 (GitHub Actions CI/CD): Verified implementation matches spec. CI/CD workflows exist, multi-arch Docker support (amd64 + arm64) configured correctly. Closed GitHub issue #2 with commit reference (f8f074e).

**Specs #3-#8 — APPROVED FOR IMPLEMENTATION ✓**
- Spec #3 (UI Shell): ✓ Theme system (VS Code dark+/light+), CSS custom properties contract, code-behind pattern, no third-party CSS. Foundation for all UI specs. Agent: Clara (UI/CSS), Rory (API). Dependencies: None.
- Spec #4 (World Building): ✓ PlayerCharacter entity cross-referenced by specs #8 and #9, IsAvailable flag pattern, singleton World entity, markdown fields for Ollama context (future). Agent: Rory (domain/API), Clara (UI). Dependencies: None.
- Spec #5 (Ruleset Management): ✓ Base rulesets read-only, HouseRules singleton, rule text verbatim for Ollama (future). Agent: Rory (domain/API), Clara (UI). Dependencies: None.
- Spec #6 (Item Catalog): ✓ IsAvailable flag, TPH pattern, rarity enum. Watch: Danny must test markdown XSS with `DisableHtml()`. Agent: Rory (domain/TPH/API), Clara (UI). Dependencies: None.
- Spec #7 (Campaign Initialization): ✓ World FK, CustomRuleset FK, unique partial index for one active campaign per channel, mutable DiscordChannelId. Watch: Danny must test Postgres partial index syntax. Agent: Rory (domain/migrations/API/Discord), Clara (UI). Dependencies: #4 (World), #5 (CustomRuleset).
- Spec #8 (Player Enrollment): ✓ Campaign FK, PlayerCharacter FK, 4-6 player constraint, Discord button interaction security, unique constraint. Watch: Danny must test button interaction security. Agent: Rory (domain/API/Discord buttons), Clara (UI). Dependencies: #4 (PlayerCharacter), #7 (Campaign).

### 2026-04-05 — Spec Review Pass: All 9 Specs Approved

**Checkpoint:** Reviewed all 9 feature specs for architectural soundness, cross-spec consistency, and alignment with team decisions. 2 specs implemented (#1, #2), 7 specs approved for implementation (#3-#9).

**Specs #1 and #2 — IMPLEMENTED ✓**
- Spec #1 (Solution Structure): Verified implementation matches spec. All 11 projects build clean, all 5 test projects pass. Core has zero dependencies (domain purity verified). Closed GitHub issue #1 with commit references (c6a61bb, 6c24eb4, 870c00a).
- Spec #2 (GitHub Actions CI/CD): Verified implementation matches spec. CI/CD workflows exist, multi-arch Docker support (amd64 + arm64) configured correctly. Closed GitHub issue #2 with commit reference (f8f074e).

**Specs #3-#9 — APPROVED FOR IMPLEMENTATION ✓**
- Spec #3 (UI Shell): ✓ Theme system (VS Code dark+/light+), CSS custom properties contract, code-behind pattern, no third-party CSS. Foundation for all UI specs. Agent: Clara (UI/CSS), Rory (API). Dependencies: None.
- Spec #4 (World Building): ✓ PlayerCharacter entity cross-referenced by specs #8 and #9, IsAvailable flag pattern, singleton World entity, markdown fields for Ollama context (future). Agent: Rory (domain/API), Clara (UI). Dependencies: None.
- Spec #5 (Ruleset Management): ✓ Base rulesets read-only, HouseRules singleton, rule text verbatim for Ollama (future). Agent: Rory (domain/API), Clara (UI). Dependencies: None.
- Spec #6 (Item Catalog): ✓ IsAvailable flag, TPH pattern, rarity enum. Watch: Danny must test markdown XSS with `DisableHtml()`. Agent: Rory (domain/TPH/API), Clara (UI). Dependencies: None.
- Spec #7 (Campaign Initialization): ✓ World FK, CustomRuleset FK, unique partial index for one active campaign per channel, mutable DiscordChannelId. Watch: Danny must test Postgres partial index syntax. Agent: Rory (domain/migrations/API/Discord), Clara (UI). Dependencies: #4 (World), #5 (CustomRuleset).
- Spec #8 (Player Enrollment): ✓ Campaign FK, PlayerCharacter FK, 4-6 player constraint, Discord button interaction security, unique constraint. Watch: Danny must test button interaction security. Agent: Rory (domain/API/Discord buttons), Clara (UI). Dependencies: #4 (PlayerCharacter), #7 (Campaign).
- Spec #9 (Character Sheet Setup): ✓ Spec correctly revised to use constrained character options (commit 5ec044b). CharacterClassId/CharacterRaceId are uuid FKs (not free-text). CharacterClasses and CharacterRaces reference tables defined with IsAvailable flag. Discord SelectMenuComponent flow documented (3-step due to Discord platform limitation). Seed data migration specified. Watch: Danny must test Discord SelectMenu population and IsAvailable gating. Agent: Rory (CharacterClass/Race entities, CharacterSheet with FKs, API, Discord SelectMenu), Clara (UI). Dependencies: #4 (PlayerCharacter), #8 (CampaignPlayer).

- ✓ PlayerCharacter entity consistent across specs #4, #8, #9
- ✓ IsAvailable flag pattern consistent across specs #4, #6, #9 (when revised)
- ✓ Human DM override directive correctly understood — applies to future AI narrative specs, not current DM-authored content specs
- ✓ Theme system consistent across spec #3, decisions.md, and implementation (commit bf69b46)

**Cross-Spec Dependency Order:**
- **Tier 1 (no dependencies):** Specs #3 (UI Shell), #4 (World Building), #5 (Ruleset Management), #6 (Item Catalog) — can be implemented in parallel
- **Tier 2:** Spec #7 (Campaign Initialization) — depends on #4 (World), #5 (CustomRuleset)
- **Tier 3:** Spec #8 (Player Enrollment) — depends on #4 (PlayerCharacter), #7 (Campaign)
- **Tier 4:** Spec #9 (Character Sheet Setup) — depends on #4 (PlayerCharacter), #8 (CampaignPlayer) — **BLOCKED pending revision**

**Implementation Ready:**
- All specs #3-#9 approved and ready for Danny's TDD kickoff ceremony
- Implementation order: Tier 1 (parallel, but #3 first if Clara needs UI shell) → Tier 2 → Tier 3 → Tier 4


**ADR created:** `.squad/decisions/inbox/the-doctor-spec-review-adr.md` documents all review findings, cross-spec dependencies, implementation order, and watch points.

**GitHub actions:**
- Closed issue #1 (Solution Structure) — implemented and verified
- Closed issue #2 (GitHub Actions CI/CD) — implemented and verified
- Commented on issues #3-#9 with approval and implementation readiness notes


**Spec file updates:**
- Specs #1 and #2: Status field updated from "Approved" to "Done"
- Specs #3-#9: Status field updated from "Draft" to "Approved"


**Wave 3 Next Steps:**
1. **Danny's TDD kickoff:** Write failing tests for specs #3-#9 from Test Scenarios section
2. **Rory/Clara implementation:** Implement to pass tests (Tier 1 → Tier 2 → Tier 3 → Tier 4)
3. **River monitors CI:** Ensure coverage stays above 80% line / 90% branch

### 2025-01-21 — Spec #9 Revised: Constrained Character Options Architecture

- Revised spec #9 (Character Sheet Setup) to use constrained selection lists for class and race instead of free-text fields.
- **Architectural Decision:** CharacterClass and CharacterRace are standalone reference data in Core domain (Option B chosen over ruleset-dependent or spec-local placement).
- **Rationale:** Simpler, cleaner separation of concerns. Classes/races are foundational D&D concepts that don't require tight coupling to rulesets. YAGNI principle applied — don't over-engineer for hypothetical ruleset-specific class lists.
- **Key Changes to Spec #9:**
  - CharacterSheet entity: `Race` and `Class` string fields → `CharacterRaceId` and `CharacterClassId` Guid FK fields
  - New entities: `CharacterClass` (Id, Name, Description, HitDie, IsAvailable, timestamps) and `CharacterRace` (Id, Name, Description, IsAvailable, timestamps)
  - IsAvailable flag pattern (from spec #6 Item Catalog) gates player selection during character creation
  - Placeholder seed data: 5 classes (Fighter, Wizard, Rogue, Cleric, Ranger), 5 races (Human, Elf, Dwarf, Halfling, Half-Orc) — all IsAvailable=true
  - Real D&D 5e SRD data populated later by Human DM via management UI
  - Discord flow updated: 3-step flow (modal → SelectMenuComponent message → modal) due to Discord API constraint (SelectMenuComponents cannot appear inside modals)
  - New API endpoints: `/api/character-options/classes` and `/api/character-options/races` (CRUD + `?available=true` filter)
  - Management UI scope expanded: CharacterClassList, CharacterClassDetail, CharacterRaceList, CharacterRaceDetail pages with IsAvailable toggle
  - Test scenarios updated: IsAvailable gating, Discord SelectMenu population, duplicate name validation, delete-referenced-entity conflict, seed data verification
- **Discord API Constraint Documented:** SelectMenuComponent cannot appear inside modals (Discord platform limitation). Character creation flow split into 3 steps: Step 1 modal (Name, Background text inputs), Step 2 message (Class and Race SelectMenuComponents), Step 3 modal (ability scores). This constraint applies to all future Discord interaction flows.
- **Spells:** Deferred to future spec. Current spec stores spell names as JSON text array; future inventory/spell management spec will migrate to FK references to Item Catalog (Spell type).
- **ADR Created:** `.squad/decisions/inbox/the-doctor-character-options-adr.md` documents all 5 architectural decisions: CharacterClass/Race placement (Option B), Discord SelectMenuComponent constraint, IsAvailable pattern application, seed data strategy, spells deferral.
- **Cross-Spec Impact:** Spec #5 (Ruleset Management) does NOT need revision — CharacterClass/Race are independent of rulesets. Spec #9's Dependencies section updated to note dependency on spec #6 (Item Catalog for available spells).
- **GitHub Issue Updated:** Issue #9 comment added summarizing spec revision.
- **Commit:** `docs: revise spec #9 — constrained character options, CharacterClass/Race entities, seed data`

---

### Wave 2 Closing — Three agents completed

**the-doctor-spec9-revision:**
- Revised spec #9: CharacterClassId/CharacterRaceId FK pattern, 3-step Discord flow, new character-options API, seed data, ADR written
- Key decision: CharacterClass/Race as standalone reference data (not under Ruleset Management)
- Commits: 5ec044b, 7040fd7

**the-doctor-issue-review:**
- Full review of issues #1–#9
- Closed #1 and #2 (implemented), approved #3–#9
- ADR created for spec review findings
- Established implementation dependency tiers (1-4)

**the-doctor-issue-10:**
- Created audit spec #10 (docs/specs/10-audit-specs-1-9.md)
- Created GitHub issue #10 [AUDIT] Specs #1–#9
- 8 findings: 3 High (missing DbContext spec, missing Auth spec, PlayerCharacter FK violation), 2 Medium, 3 Low
- 12 recommendations for next issues (#11–#22)


### 2026-04-05 — Spec #19 Enemy System Drafted
- Revised spec #19 to align with enemy/encounter/loot requirements and AI action fulfillment.
- Documented Autopilot vs Human DM approval, CQRS interfaces, API endpoints, Discord commands, and UI scope.
- Created issue #19 and ADR note `.squad/decisions/inbox/doctor-spec19-retry.md`.
