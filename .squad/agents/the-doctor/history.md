# The Doctor — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**Stack:** .NET 10, Blazor WASM, WebAPI, Discord.Net, PostgreSQL, Ollama, Custom CSS, Docker → Pi 5  
**Universe:** Gallanthia (fantasy world for the Discord DM bot)

## Learnings

### 2026-04-05 — Project Inception

- Team assembled from Doctor Who universe. I (The Doctor) am Lead/Architect.
- Rory: Backend (API, Bot, Postgres). Clara: Frontend (Blazor, CSS). Danny: Tester (TDD gate). Missy: AI/NLP (Ollama, narrative). River: DevOps (Docker, Pi 5).
- **Non-negotiable standards**: TDD everywhere, Blazor code-behind mandatory, custom CSS only, SOLID pragmatic.
- Ollama runs on host PC — NOT containerised. Bot accesses it via HTTP.
- Discord.Net slash commands. PostgreSQL with EF Core migrations. No Docker for local dev.
- **Architecture target**: `DungeonMaster.Core` owns all interfaces and domain models. Infrastructure implements. API and Bot are thin entry points.

### Spec template created
- Location: docs/specs/TEMPLATE.md
- README: docs/specs/README.md  
- Filename convention: {issue-number}-{feature-slug}.md
- Test Scenarios section is the TDD gate — Danny reads it to write failing tests first
- Spec must be approved by The Doctor before implementation begins

### 2026-04-04 — Library & CQRS Standards

- **NuGet:** MIT/Apache 2.0 only. FluentAssertions and AutoMapper banned (licensing). Use Shouldly or Mapperly (MIT).
- **MediatR:** Restricted — default NO. CQRS implemented directly without it.
- **Mocking:** Moq only.
- **CQRS+REST:** All APIs follow CQRS principles (commands mutate, queries read) + REST conventions.
- **StyleCop:** Latest beta. SA1633 (copyright headers) disabled.

### 2026-04-04 — Foundation Specs Reviewed and Approved

- Reviewed and approved Spec #1 (Solution Structure) and Spec #2 (GitHub Actions CI/CD).
- **Spec #1 watch points**: Ensure Core has zero package references (domain purity), validate bUnit placeholder compiles, confirm SA1633 disabled.
- **Spec #2 watch points**: Verify chiseled image globalization (`DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false`), confirm multi-arch manifest merge works, validate `UseAppHost=false` for framework-dependent deployment, ensure direct assembly execution entry point (`DungeonMaster.Api.dll` not `dotnet ...`).
- **Pattern**: Both specs mirror BudgetExperiment proven architecture — de-risked foundation.
- **ADR created**: `.squad/decisions/inbox/the-doctor-spec-approval-adr.md` documents approval and watch points.
- **Key principle**: Core-has-no-deps rule is non-negotiable — any violation breaks clean architecture.

### 2025-01-21 — UI and Content Management Specs Authored (Draft)

- Authored four feature specs for UI foundation and content management: #3 (UI Shell), #4 (World Building), #5 (Ruleset Management), #6 (Item Catalog).
- **Spec #3 (UI Shell)**: Establishes Blazor UI chrome (collapsible nav, title bar, theme system, slide-in right panel). Custom CSS only with CSS custom properties for theming. Minimum 2 themes (default + dark). All components use code-behind pattern. Theme cascades via `CascadingParameter<Theme>`.
- **Spec #4 (World Building)**: Management UI/API for world context (World singleton, Regions, Factions, NPCs, Player Characters). Markdown rich-text fields (World.CreationLore, PC.Backstory) fed to Ollama as system context. Singleton pattern for World entity (GET initializes if missing, PUT updates, no DELETE).
- **Spec #5 (Ruleset Management)**: D&D 5e SRD base ruleset (pre-seeded, read-only) + custom rulesets with rule overrides. HouseRules singleton (always editable). Rule mechanic text preserved exactly for Ollama verbatim usage. Base rulesets have no PUT/DELETE endpoints (enforcement).
- **Spec #6 (Item Catalog)**: Weapons, Armor, Spells, Misc items with type-specific fields. EF Core Table-Per-Hierarchy (TPH) pattern (single `CatalogItems` table with `Discriminator`). `IsAvailable` flag gates AI introduction. Rarity enum enforced (Common/Uncommon/Rare/VeryRare/Legendary/Artifact).
- **Cross-spec patterns**:
  - **CQRS without MediatR**: Direct handler invocation, commands mutate/queries read, no mixing.
  - **Repository pattern**: Interfaces in Core, EF Core implementations in Infrastructure.
  - **Markdown everywhere**: All rich-text fields use markdown (no WYSIWYG). `MarkdownPreview` component reusable.
  - **Unsaved changes warning**: Client-side `window.onbeforeunload` — no server dirty tracking.
  - **CSS custom properties contract**: All components reference only variables, never hardcoded values. Themes define contract set of ~30 variables (colors, spacing, typography, layout, effects).
- **Dependency graph**: Spec #3 (UI Shell) is foundation. Specs #4, #5, #6 parallelizable (independent domains).
- **Watch points for approval**:
  - Verify Clara's CSS custom property contract is comprehensive and enforced (no hardcoded values in components).
  - Confirm TPH pattern for Item Catalog doesn't cause sparse column issues (max ~30 nullable columns acceptable).
  - Ensure markdown rendering uses Markdig with `DisableHtml()` to prevent XSS (Danny must test script injection).
  - Validate `IsAvailable` flag pattern extends cleanly if future specs need content gating (e.g., Factions, NPCs).
  - Confirm singleton entities (World, HouseRules) upsert pattern works correctly (GET initializes default if missing).
- **ADR created**: `.squad/decisions/inbox/the-doctor-specs-3-6-adr.md` documents architectural decisions across all 4 specs (custom CSS, code-behind, CQRS, repository pattern, TPH, markdown, `IsAvailable`, unsaved changes).
- **Status**: All four specs are **Draft**. Pending approval before Danny writes tests.

### 2026-04-05 — Discord-Facing Campaign & Player Features Spec Authored (Draft)

- Authored three feature specs for Discord bot campaign management: #7 (Campaign Initialization), #8 (Player Enrollment), #9 (Character Sheet Setup).
- **Spec #7 (Campaign Initialization)**: Discord slash commands (`/campaign start`, `/campaign status`, `/campaign start-session`, `/campaign pause`, `/campaign end`) create and manage campaigns bound to Discord channels. Campaign entity with mutable `DiscordChannelId` (management UI can override channel binding without losing state). Unique constraint: only one active campaign per channel (partial index in Postgres). Status enum: Draft → Active ↔ Paused → Completed (Completed is terminal).
- **Spec #8 (Player Enrollment)**: DM invites 4–6 players via `/campaign invite @user1 @user2...`. Players accept/decline via Discord button interactions. `CampaignPlayer` join entity links Discord users to `PlayerCharacter` entities (from spec #4). Enrollment status: Invited → Accepted/Declined/Removed. Bot validates button interactions (only invited user can accept their own invite). DM-only commands enforce "Dungeon Master" Discord role check in command handler.
- **Spec #9 (Character Sheet Setup)**: Players create character sheets via `/character create` multi-step Discord modal flow (step 1: name/race/class/level/backstory, step 2: ability scores). `CharacterSheet` entity with `AbilityScores` value object (EF Core owned entity → 6 columns with `AbilityScores_` prefix). Ability modifier calculation: `(score - 10) / 2` (floor division). Management UI has full character editor + real-time HP tracker (PATCH /hp endpoint). Character sheet data fed to Ollama for AI narrative personalization (future spec).
- **Key architectural decisions documented in ADR**:
  1. **Discord modal multi-step pattern**: Two-step modal flow for character creation (Discord's 5-field-per-modal limit).
  2. **`AbilityScores` as EF Core owned entity**: Value object pattern keeps ability scores cohesive, modifier calculations in domain.
  3. **Campaign-channel binding as mutable field**: `DiscordChannelId` can be updated via management UI (not immutable/event-sourced).
  4. **Bot command authorization**: Discord role check in Bot command handler BEFORE calling Core (authorization is entry-point concern, not domain concern).
  5. **One active campaign per channel**: Enforced via Postgres unique partial index + domain validation (Draft/Paused/Completed campaigns can coexist).
- **Cross-spec dependency chain**: Spec #7 depends on #4 (World FK), #5 (Ruleset FK). Spec #8 depends on #7 (Campaign FK), #4 (PlayerCharacter FK). Spec #9 depends on #8 (CampaignPlayer enrollment), #4 (PlayerCharacter FK).
- **Bot thin pattern reinforced**: All Discord slash commands in `DungeonMaster.Bot` delegate immediately to Core command/query handlers. Discord-specific logic (role checks, embed formatting, button interactions) stays in Bot layer. Domain logic (campaign state transitions, player enrollment invariants, character sheet validation) lives in Core.
- **Watch points for approval**:
  - Ensure Discord modal step 1 → step 2 transition timeout is reasonable (recommend 5 minutes).
  - Confirm EF Core owned entity configuration for `AbilityScores` uses `OwnsOne` with column prefix (no separate table).
  - Validate Postgres unique partial index syntax (`WHERE Status = 'Active'`) works correctly in migration.
  - Ensure ability score modifier calculation unit tests cover edge cases (scores 1, 7, 10, 11, 20, 30).
  - Confirm bot button interactions validate user identity (only invited user can accept their own invite — security test).
  - Verify "Dungeon Master" Discord role check is FIRST validation step in all DM-only commands (fail fast).
- **ADR created**: `.squad/decisions/inbox/the-doctor-specs-7-9-adr.md` documents all 5 architectural decisions with rationale, consequences, alternatives considered, and implementation notes.
- **Status**: All three specs are **Draft**. Pending approval before Danny writes tests.

### 2026-04-05 — Wave 2 Complete: Foundation Built, All 9 Specs Written

**Checkpoint:** Full project foundation now in place — 11 projects build clean, all tests passing, 9 specs written (all Draft). Ready for approval pass and TDD implementation phase.

**Build & Test Baseline:**
- Solution file: `.slnx` (native .NET 10 format)
- All 11 projects build clean (0 errors, 0 warnings)
- All 5 test projects passing (baseline tests verified)
- Code analysis enforced (TreatWarningsAsErrors, StyleCop beta)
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

### 2026-04-05 — Spec Review Pass: Wave 2 Specs Approved (6/7), Spec #9 Requires Revision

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

