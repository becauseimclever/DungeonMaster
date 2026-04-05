# Squad Decisions

## Active Decisions

### 2026-04-05: Team assembled — Doctor Who cast

**By:** Fortinbra  
**What:** Team cast from Doctor Who universe: The Doctor (Lead), Rory (Backend), Clara (Frontend), Danny (Tester), Missy (AI/NLP), River (DevOps).  
**Why:** Project inception.

---

### 2026-04-05: Engineering standards

**By:** Fortinbra  
**What:** TDD is mandatory across all layers including Blazor UI. All Razor components must use the code-behind pattern (`.razor` + `.razor.cs` partial class) — no C# logic in `.razor` files. SOLID and clean code applied pragmatically.  
**Why:** User directive at project inception.

---

### 2026-04-05: Technology selections

**By:** Fortinbra  
**What:** Discord.Net for Discord library. PostgreSQL for database. Ollama (local, host PC) for NLP. Custom-built CSS framework only — no Bootstrap, Tailwind, MudBlazor, or similar. Full theming via CSS custom properties. .NET 10 throughout. Docker for Pi 5 deployment only — no Docker for local development.  
**Why:** User directive at project inception.

---

### 2026-04-05: Test frameworks

**By:** Fortinbra  
**What:** xUnit for all unit and integration tests. bUnit for all Blazor component tests. Code-behind pattern enables correct bUnit instrumentation.  
**Why:** User directive at project inception.

---

### 2026-04-05T00:59:00Z: Human Dungeon Master override authority

**By:** Fortinbra (via Copilot)

**What:** The Human Dungeon Master has final say over the AI Dungeon Master (Ollama) at all times. The Human DM can override any AI DM decision, narrative output, ruling, or action — immediately and without restriction. The AI DM defers to the Human DM whenever a conflict or override occurs.

**Implications:**
- All AI DM outputs (narration, rulings, NPC actions) must be presented as proposals the Human DM can intercept
- The bot must expose override mechanisms (slash commands or UI) for the Human DM to inject narrative, correct rulings, or redirect the story
- Missy (AI/NLP) must treat Human DM messages as authoritative system-level inputs, not player inputs
- The management UI (Clara) must surface Human DM override controls prominently
- All specs touching AI DM behaviour (Ollama integration, session management, combat adjudication) must include a Human DM override path

**Why:** User request — foundational game design constraint. Captured for team memory.

---

### 2026-04-05T01:03:55Z: UI themes — dark and light

**By:** Fortinbra (via Copilot)

**What:** The UI must ship with two themes:
1. **Dark (default)** — inspired by VS Code's dark theme. Color palette: dark editor background (#1e1e1e), sidebar (#252526, #2d2d30), blue accent (#007acc), white text (#d4d4d4), muted text (#858585), border (#3e3e42).
2. **Light** — a light counterpart theme (not default).

Dark theme applied on initial load. Users switch via theme dropdown in title bar.

**Why:** User request — foundational UI constraint. Clara implements both themes as CSS custom property overrides (.theme-dark and .theme-light on <body>).

---

### 2026-04-05T00:27:26Z: Feature spec naming and workflow

**By:** Fortinbra (via Copilot)

**What:** Feature specs are markdown files in `docs/specs/`. Filename format: `{issue-number}-{feature-slug}.md` (e.g., `42-campaign-management.md`). The thin GitHub issue is the work ticket; the markdown file is the detailed spec.

Specs are approved by The Doctor before implementation. Danny reads the Test Scenarios section to write failing tests before implementation begins. GitHub issues are thin work tickets referencing the spec file.

**Why:** User directive — spec-based approach enables TDD-first development and clearer architectural review.

---

### 2026-04-04T19:41:35Z: User directives — NuGet licensing, library choices, API standards

**By:** Fortinbra (via Copilot)

**What:**

1. **NuGet licensing:** All NuGet packages must be MIT, Apache 2.0, or a compatible permissive licence. Any package with a different licence requires explicit approval before use.

2. **No FluentAssertions:** Transitioning to a paid licence. Do not use under any circumstances. Use `Shouldly` or plain xUnit assertions instead.

3. **No AutoMapper:** Transitioning to a paid licence. Do not use under any circumstances. Write explicit mapping methods or use `Mapperly` (source-generator based, MIT) if mapping is needed.

4. **MediatR — restricted use:** Do not add MediatR unless the project will fully utilise the library (pipelines, notifications, and request/response patterns throughout). CQRS can be implemented directly without it. Default is NO MediatR.

5. **CQRS + REST best practices on all APIs:** Every API endpoint must follow CQRS principles (commands mutate state, queries read state — no mixing) and standard REST conventions (correct HTTP verbs, status codes, resource naming).

6. **Moq is the mocking library:** Use `Moq` for all unit test mocks and stubs. No NSubstitute, FakeItEasy, or other mocking libraries.

7. **StyleCop — latest beta/preview:** Use the latest available beta or preview version of `StyleCop.Analyzers` (not the stable release). Update `Directory.Build.props` accordingly.

8. **No copyright headers:** StyleCop's `SA1633` (file header required) must be disabled. Do not generate or require copyright header comments at the top of any source file.

**Why:** User request — captured for team memory and copilot-instructions enforcement.

---

## Architectural Decision Records (ADRs)

### 2026-04-04: Approval of Foundation Specs #1 and #2

**Date:** 2026-04-04  
**Author:** The Doctor  
**Status:** Approved

**Summary:** Both Spec #1 (Solution Structure) and Spec #2 (GitHub Actions CI/CD) are architecturally approved for implementation.

#### Spec #1: Solution Structure — APPROVED

- ✅ Project naming follows conventions: Core, Shared, Api, Web, Bot, Infrastructure
- ✅ Layer dependency rules are sound (Core has no deps, Infrastructure references Core only, etc.)
- ✅ No banned libraries: MinVer, StyleCop, xUnit, bUnit, Moq all approved
- ✅ Test project structure covers all 5 areas (Api, Web, Bot, Core, Infrastructure)
- ✅ CQRS directive respected (no MediatR introduced)
- ✅ Code-behind pattern enforced via placeholder App.razor + App.razor.cs
- ✅ Mirrors BudgetExperiment proven pattern

**Watch Points:**
1. `Directory.Build.props` applies `TreatWarningsAsErrors=true` — no warnings permitted
2. `SA1633` (copyright headers) explicitly disabled in `stylecop.json`
3. MinVer uses `v*` prefix and `preview` pre-release identifier
4. `DungeonMaster.Core` truly has zero package references (domain purity gate)
5. bUnit placeholder test actually compiles and runs

#### Spec #2: GitHub Actions CI/CD — APPROVED

- ✅ Dockerfile base image is `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` (hardened, non-root)
- ✅ Multi-arch builds cover `linux/amd64` AND `linux/arm64` (Pi 5 arm64 requirement)
- ✅ MinVer is used for versioning (git tag driven)
- ✅ CI workflow enforces coverage threshold (80% line / 90% branch)
- ✅ Pi 5 deploy step uses SSH secrets (not hardcoded)
- ✅ BudgetExperiment patterns followed faithfully

**Watch Points:**
1. `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false` is set in runtime stage (activates ICU)
2. `concurrency` groups prevent resource waste on stale builds
3. `docker buildx imagetools create` correctly merges amd64 + arm64 manifests
4. NuGet cache key includes both `*.csproj` AND `Directory.Build.props`
5. Coverage exclusions in `coverlet.runsettings` cover migrations, generated code, and `Program.cs`
6. Test category exclusions: `E2E`, `Performance`, `ExternalDependency` must be filtered in CI
7. `dotnet publish` uses `UseAppHost=false` (framework-dependent deployment for chiseled images)
8. `Dockerfile.prebuilt` entry point is `DungeonMaster.Api.dll` (not `dotnet DungeonMaster.Api.dll`)

**Consequences:**
- Foundation is architecturally sound and consistent with all project standards
- Clean architecture enables independent feature development across layers
- TDD gates enforced from day one (test projects exist before any production code)
- CI/CD pipeline mirrors proven BudgetExperiment pattern (de-risked)
- Multi-arch Docker support enables Pi 5 deployment from the start

---

### 2026-04-05: ADR — Specs #3–6 — UI Foundation and Content Management Architecture

**Date:** 2026-04-05  
**Author:** The Doctor  
**Status:** Draft — pending approval with specs

**Summary:** Four foundational feature specs (#3–6) establish the management UI and content authoring capabilities for DungeonMaster. Architectural patterns are documented here.

**Specs covered:**
- #3: UI Shell — Navigation, Title Bar, Themes, Panels
- #4: World Building — Configure the World for the AI Dungeon Master
- #5: Ruleset Management — D&D Rulesets and Custom Rules
- #6: Item Catalog — Custom Items, Spells, Weapons, and Armor

**Key Architectural Decisions:**

1. **Custom CSS Framework** — Zero third-party UI libraries. All styling via CSS custom properties (CSS variables). Themes define contract set of variables.

2. **Blazor Code-Behind Pattern** — Mandatory `.razor` + `.razor.cs` separation. No C# logic in `.razor` files. Danny gates all PRs for violations.

3. **CQRS Without MediatR** — Direct handler invocation. Commands mutate, queries read. No mixing. No MediatR unless full pipelines/notifications utilized.

4. **Repository Pattern** — All data access interfaces in Core, EF Core implementations in Infrastructure. Core remains dependency-free.

5. **Data Model Patterns:**
   - Singleton entities (World, HouseRules) — single-row tables, no DELETE, GET initializes if missing
   - Many-to-many relationships use explicit join tables with metadata
   - Item catalog uses EF Core TPH (single table, discriminator column) for weapons/armor/spells/misc

6. **Markdown Everywhere** — All rich-text fields use markdown syntax. UI provides textarea + preview. Ollama receives markdown verbatim. Markdig parser (MIT) for rendering. XSS tests mandatory.

7. **IsAvailable Flag** — All manageable content has boolean `IsAvailable`. Missy only sees `IsAvailable=true` content. DM can disable without deleting.

8. **Unsaved Changes Warning** — Client-side only via `window.onbeforeunload`. No server-side dirty tracking.

**Cross-Spec Dependencies:**
- Spec #3 provides foundation (shell, nav, themes)
- Specs #4, #5, #6 depend on #3 structure, parallelizable otherwise
- Shared UI patterns: list/detail pages, search/filter, markdown preview, rarity badges

**Risks & Mitigations:**
- **CSS maintenance:** Strict custom property contract prevents drift; escape hatch is CSS-in-JS if needed
- **TPH nullable sprawl:** Limit item types to 4; escape hatch to TPT if column count exceeds ~30
- **Markdown XSS:** Markdig with `DisableHtml()` option; Danny includes XSS injection tests

---

### 2026-04-05: VS Code Theme System — Color Mapping Decision

**Date:** 2026-04-05  
**Author:** Clara  
**Status:** Implemented (commit bf69b46)

**Summary:** Adopted VS Code's dark+ and light+ color palettes as the foundation for the custom CSS framework's theme system.

#### Design Token Mapping

**Dark Theme (Default)**
- Primary blue: `#007acc`, Surface: `#1e1e1e`, Sidebar: `#252526`, Panel: `#2d2d30`, Active: `#37373d`
- Text: `#d4d4d4`, Muted: `#858585`, Border: `#3e3e42`, Selection: `#264f78`

**Light Theme**
- Primary blue: `#007acc` (consistent), Surface: `#ffffff`, Sidebar: `#f3f3f3`, Panel: `#ececec`, Active: `#e4e6f1`
- Text: `#333333`, Muted: `#717171`, Border: `#e0e0e0`, Selection: `#add6ff`

#### New Tokens Introduced
- `--dm-color-surface-active` — for active/selected items
- `--dm-color-selection` — for text selection backgrounds

#### Theme Class Structure
1. `:root` (tokens.css) — defaults to dark theme
2. `.theme-dark` (themes/dark.css) — explicit dark override
3. `.theme-light` (themes/light.css) — light override

#### File Changes
- Renamed `themes/default.css` → `themes/dark.css`
- Class renamed `.theme-default` → `.theme-dark`
- Updated `dm-framework.css` to import both themes
- Updated `tokens.css` to use VS Code dark+ colors

#### Rationale
- Developer familiarity: VS Code users already know the palette
- Proven accessibility: WCAG-compliant contrast ratios
- Professional aesthetic: Clean, modern look
- No breaking changes: Token names preserved

#### Consequences
- Dark theme works without any class applied (default)
- Theme switcher applies `.theme-dark` or `.theme-light` to `<body>`
- All components automatically respect active theme via CSS custom properties

---

### 2026-04-05: Campaign & Player Management Architecture (Specs #7–9 ADR)

**Date:** 2026-04-05  
**Author:** The Doctor  
**Status:** Draft (pending spec approval)

**Summary:** Architectural decisions for Discord-facing campaign management (#7), player enrollment (#8), and character sheet setup (#9).

#### Key Decisions

1. **Discord Modal Multi-Step Pattern**
   - Character creation uses two-step modal flow (Step 1: identity fields, Step 2: ability scores)
   - Discord platform limit: 5 fields per modal
   - Multi-step is standard UX for Discord; alternatives (comma-separated input) rejected as error-prone

2. **AbilityScores as EF Core Owned Entity**
   - Implemented as immutable `record` (value object)
   - Mapped to 6 columns with `AbilityScores_` prefix (no separate table)
   - Modifier calculation: `(score - 10) / 2` (floor division)
   - Domain logic stays in value object, not service layer

3. **Campaign-Channel Binding as Mutable Field**
   - `Campaign.DiscordChannelId` can be updated via management UI
   - Not immutable or event-sourced (overkill at this stage)
   - Rationale: Discord servers reorganize; forcing recreation is bad UX

4. **Bot Command Authorization**
   - Discord role check in Bot command handler BEFORE Core services
   - Authorization is entry-point concern, not domain concern
   - Core services are authorization-agnostic

5. **One Active Campaign Per Channel**
   - Enforced via Postgres unique partial index: `CREATE UNIQUE INDEX idx_campaigns_active_channel ON Campaigns (DiscordGuildId, DiscordChannelId) WHERE Status = 'Active';`
   - Also domain-validated in `InitializeCampaignCommandHandler`
   - Draft/Paused/Completed campaigns can coexist (no cross-channel conflict)

#### Consequences
- Bot stores intermediate modal state (5-minute expiration recommended)
- Partial data discarded if user abandons step 1 (acceptable UX trade-off)
- Campaign history does NOT track previous channel IDs
- Unique constraint ensures only one active campaign per channel (even after moves)

#### Watch Points
- Step 1 → step 2 transition timeout reasonable (recommend 5 minutes)
- EF Core owned entity configuration uses `OwnsOne` with column prefixes
- Postgres unique partial index syntax validation
- Ability score modifier edge cases (scores 1, 7, 10, 11, 20, 30)
- Button interaction security (only invited user can accept their own invite)
- "Dungeon Master" Discord role check is FIRST validation step

---

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here (ADRs in this section)
- Keep history focused on work, decisions focused on direction

---

## copilot-directive-audit-cadence.md

### 2026-04-05T01:28:44Z: User directive
**By:** Fortinbra
**What:** Every 10th issue is a full audit of the prior 10 specs: compliance with copilot-instructions.md, completion verification, and next-direction proposals. Issue #10 covers #1-#9.

---

## copilot-directive-character-options.md

### 2026-04-05T01:21:54Z: User directive
**By:** Fortinbra (via Copilot)
**What:** Character sheet creation must use constrained selection lists — players choose from pre-defined options for class, race, spells, and any other character-building choices. Free-text is NOT permitted for these fields.
**Rules:**
- Character options (class, race, available spells, etc.) are stored as managed reference data in the database
- The Human DM controls what options are available — adding, editing, enabling/disabling entries
- Ship with placeholder seed data initially (e.g., Fighter/Wizard/Rogue for class, Human/Elf/Dwarf for race, a handful of placeholder spells)
- Real D&D 5e SRD data populated later by the Human DM via the management UI
- The `IsAvailable` flag pattern (already established in spec #6 for Item Catalog) applies here: DM can gate what players can actually select
**Implications:**
- Spec #9 (Character Sheets) must be updated: class and race fields become FK references to `CharacterClass` and `CharacterRace` tables, not strings
- Spec #5 (Ruleset Management) or spec #4 (World Building) may need `CharacterClass` and `CharacterRace` as managed entities
- Discord modal for character creation must present select menus (Discord `SelectMenuComponent`), not text inputs, for constrained fields
- Seed data migration must be included in spec #9 or the Infrastructure project
**Why:** User request — fundamental constraint on character creation UX and data integrity.

---

## the-doctor-character-options-adr.md

# ADR: Character Options Architecture — Constrained Selection with Managed Reference Data

**Date:** 2025-01-21
**Author:** The Doctor
**Status:** Approved

### Summary

Character sheet creation now uses constrained selection lists instead of free-text input. Players choose from pre-defined options for class and race stored as managed reference data in the database. The Human DM controls what options are available via the management UI. The system ships with placeholder seed data and will be populated with full D&D 5e SRD data later.

### Context

**User Directive (Fortinbra):**
> Character sheet creation must use constrained selection lists. Players choose from pre-defined options for class, race, spells, and other character-building choices. Free-text is NOT permitted for these fields.
> - Character options stored as managed reference data in the database
> - The Human DM controls what options are available (add/edit/enable/disable)
> - Ship with placeholder seed data (e.g., Fighter/Wizard/Rogue for class, Human/Elf/Dwarf for race)
> - Real D&D 5e SRD data populated later by the Human DM via the management UI
> - The `IsAvailable` flag pattern (from spec #6 Item Catalog) applies
> - Discord modals must use SelectMenuComponent for constrained fields, not TextInputComponent

**Problem:**
The original spec #9 design used free-text fields (`Race: string`, `Class: string`) on the `CharacterSheet` entity. This creates several issues:
1. **No validation**: Players could enter invalid or nonsensical values
2. **No DM control**: No way for DM to gate which classes/races are available
3. **Inconsistency**: Different spellings/capitalization
4. **No metadata**: No place to store class hit die, race traits, descriptions
5. **Poor AI context**: Ollama receives inconsistent free-text instead of structured data

**Constraints:**
- Discord API limitation: `SelectMenuComponent` cannot appear inside modals (only `TextInputComponent` allowed in modals)
- Discord `SelectMenuComponent` has a 25-option limit
- Must follow the `IsAvailable` pattern from spec #6 (Item Catalog)
- Must ship with minimal placeholder seed data (full SRD data is future work)

### Decisions

#### 1. CharacterClass and CharacterRace Placement — Option B: Standalone Reference Data in Core Domain

**Decision:** CharacterClass and CharacterRace are standalone reference data entities in the Core domain, independent of rulesets.

**Option B: Standalone reference data in Core domain** ✅ CHOSEN
- Classes/races are independent reference data managed via their own CRUD APIs
- Simpler queries: `SELECT * FROM CharacterClasses WHERE IsAvailable = true`
- Easier to manage: DM has dedicated UI for character options
- Aligns with SOLID (SRP — character options are distinct from ruleset rules)

**Rejected alternatives:**
- **Option A (Part of Ruleset Management):** Over-engineered. D&D 5e SRD is the only ruleset planned. Adds unnecessary coupling.
- **Option C (Part of spec #9):** Violates SRP. Character sheet setup should not own reference data.

#### 2. Discord SelectMenuComponent Outside Modals Constraint

**Decision:** Character creation flow is split into 3 steps to work within Discord API constraints.

1. **Step 1 Modal:** Name (text), Background (text)
2. **Step 2 Message Components:** Class (SelectMenuComponent), Race (SelectMenuComponent)
3. **Step 3 Modal:** STR, DEX, CON, INT, WIS, CHA (6 integer text inputs)

#### 3. IsAvailable Flag Pattern Applied to Character Reference Data

**Decision:** CharacterClass and CharacterRace entities include `IsAvailable` boolean field (default true). Same pattern as spec #6 Item Catalog.

#### 4. Seed Data Strategy — Minimal Placeholder Data

**Decision:** Ship with 5 placeholder classes (Fighter, Wizard, Rogue, Cleric, Ranger) and 5 placeholder races (Human, Elf, Dwarf, Halfling, Half-Orc). Full D&D 5e SRD data populated later by Human DM.

#### 5. Available Spells — Reference Item Catalog (Spec #6)

**Decision:** Character spells stored as `KnownSpells` JSON array of spell names (text array). Migration to FK references is future work.

### Consequences

**Positive:** Data integrity, DM control, consistency, better AI context, extensibility, reusability.
**Negative:** 3 new tables, migration complexity, 3-step Discord flow.
**Risks:** Discord 25-option limit (mitigate: truncate alphabetically, log warning); ruleset-specific classes in future (mitigate: add `RulesetId` FK in future migration).

---

## the-doctor-spec-review-adr.md

# ADR: Spec Review Pass — Status Updates and Cross-Spec Alignment

**Date:** 2026-04-05
**Author:** The Doctor
**Status:** Approved

### Summary

All 9 feature specs reviewed for architectural soundness, cross-spec consistency, and alignment with team decisions. 2 specs implemented (#1, #2), 7 specs approved for implementation (#3–#9).

### Review Outcomes

**Specs #1 and #2 — IMPLEMENTED ✓**
- Spec #1 (Solution Structure): Done. Commits: c6a61bb, 6c24eb4, 870c00a. GitHub issue #1 closed.
- Spec #2 (GitHub Actions CI/CD): Done. Commit: f8f074e. GitHub issue #2 closed.

**Specs #3–#9 — APPROVED FOR IMPLEMENTATION ✓**
All passed architectural review with no blocking issues.

| Spec | Title | Status | GitHub Issue |
|---|---|---|---|
| #1 | Solution Structure | ✅ Done | Closed |
| #2 | GitHub Actions CI/CD | ✅ Done | Closed |
| #3 | UI Shell | ✅ Approved | Open |
| #4 | World Building | ✅ Approved | Open |
| #5 | Ruleset Management | ✅ Approved | Open |
| #6 | Item Catalog | ✅ Approved | Open |
| #7 | Campaign Initialization | ✅ Approved | Open |
| #8 | Player Enrollment | ✅ Approved | Open |
| #9 | Character Sheet Setup | ✅ Approved | Open |

### Cross-Spec Dependency Order

- **Tier 1 (No deps):** Specs #3, #4, #5, #6
- **Tier 2:** Spec #7 (depends on #4, #5)
- **Tier 3:** Spec #8 (depends on #4, #7)
- **Tier 4:** Spec #9 (depends on #4, #8)

### Watch Points

1. Spec #3: CSS custom property contract enforced (no hardcoded values)
2. Spec #4: Singleton (World) upsert pattern works correctly
3. Spec #5: Base rulesets have no PUT/DELETE endpoints
4. Spec #6: Markdig with `DisableHtml()` — XSS injection tests mandatory
5. Spec #7: Postgres unique partial index syntax validated in migration
6. Spec #8: Discord button security — only invited user can accept their own invite
7. Spec #9: Discord SelectMenu population from CharacterClasses/CharacterRaces; IsAvailable gating tested

**Next phase:** Danny's TDD kickoff for specs #3–#9, Rory/Clara implementation to pass tests.

---

## the-doctor-auth-db-adr.md

# ADR: Authentication Provider, API Auth Strategy, and EF Core Repository Pattern

**Date:** 2026-04-06  
**Author:** The Doctor  
**Status:** Accepted  
**Context:** Specs #11 (EF Core Infrastructure) and #12 (OIDC/Authentik Auth)

### 1. Authentik as OIDC Provider (self-hosted)

**Decision:** Authentik is the identity provider for all user authentication. Runs as a Docker service alongside the application on the Pi 5.

**Rationale:** Self-hosted (no SaaS dependency), OIDC-compliant (discovery document eliminates hardcoded endpoints), supports group-to-role mapping via Property Mappings (`roles` JWT claim array), actively maintained with official Docker Compose support. Specified by Fortinbra.

**Consequences:** River adds Authentik services to `docker-compose.pi.yml`. All authority URLs and client credentials are environment variables — never in source.

---

### 2. JWT Bearer for API Authentication (not cookie-based)

**Decision:** The API authenticates exclusively via JWT Bearer tokens. Cookie-based auth is not used.

**Rationale:** REST APIs are stateless; JWT Bearer works natively with Blazor WASM, Discord bots, and future clients. OIDC discovery auto-configures JWKS validation. Clock skew: 5 minutes. Audience + issuer + lifetime all enforced.

**Consequences:** `Microsoft.AspNetCore.Authentication.JwtBearer` added to `DungeonMaster.Api`. `AddAppAuthentication` maps `roles` claim to `ClaimTypes.Role`. `AUTHENTIK_AUDIENCE` and `AUTHENTIK_AUTHORITY` from environment only.

---

### 3. OIDC + Blazor WASM Authentication (redirect flow)

**Decision:** Blazor WASM uses `Microsoft.AspNetCore.Components.WebAssembly.Authentication` for OIDC sign-in (standard redirect-based flow → Authentik → auth code → token exchange → tokens in browser session storage).

**Rationale:** Microsoft-supported library, ships with .NET 10 Blazor WASM. Handles silent token renewal, logout, and `AuthenticationStateProvider` integration automatically. No custom token storage needed.

**Consequences:** `LoginDisplay` component + four authentication callback pages required. Theme dropdown in app shell MUST NOT be wrapped in `AuthorizeView` — always accessible.

---

### 4. No Authentication on Discord Bot

**Decision:** `DungeonMaster.Bot` does NOT use OIDC or JWT. Discord.Net handles bot authentication via Discord bot token.

**Rationale:** Discord bots authenticate to Discord gateway with a static bot token — standard Discord.Net pattern. Bot authorization uses Discord role checks in command handlers (established ADR from specs #7/#8), not OIDC claims.

**Consequences:** Bot token stored as `DISCORD_TOKEN` env var. Core services remain authorization-agnostic.

---

### 5. Authentik Role Claim Path: `roles` Array

**Decision:** Roles are extracted from the `roles` claim in the JWT (Authentik group names as JSON array). ASP.NET Core maps to multiple `ClaimTypes.Role` values.

**Rationale:** Authentik default group claim path. Array claim → multiple `ClaimTypes.Role` is standard JWT behavior when `RoleClaimType` is set correctly. No custom claim transformation middleware needed.

**Consequences:** `JwtBearerOptions.TokenValidationParameters.RoleClaimType = "roles"` set in `AddAppAuthentication`. Role constants in `DungeonMaster.Shared.AppRoles`: `dungeon-master`, `player`, `admin`.

---

### 6. EF Core Repository Pattern — Core Interfaces, Infrastructure Implementations

**Decision:** All repository interfaces in `DungeonMaster.Core` (zero EF Core references). Concrete implementations in `DungeonMaster.Infrastructure` using `DungeonMasterDbContext`.

**Rationale:** Keeps Core as a pure domain layer. Enables unit testing of handlers with Moq without a database. Consistent with established pattern (ADR `the-doctor-specs-3-6-adr.md`). `EfRepository<T>` is thin; entity-specific repositories override only what they need. Entity configs in `IEntityTypeConfiguration<T>` classes (one per entity). No data annotations on domain entities.

**Consequences:** `DungeonMaster.Core` csproj must never reference EF Core — enforced at PR review. Fluent API configuration only. `Id` is always `Guid` with `ValueGeneratedOnAdd()` and `gen_random_uuid()` DB default.

---

### 7. Migrations: Startup in Development, Manual in Production

**Decision:** `MigrateAsync()` called at startup in `Development`. In `Production` (Pi 5), migrations applied manually via `dotnet ef database update` before deploying.

**Rationale:** Auto-migration in dev eliminates friction. Auto-migration in production risks table locks, partial failure with no rollback, and unannounced downtime. Production deploys are low-frequency; manual control is safe and appropriate. CI should output pending migration list to PR description.

**Consequences:** `Program.cs` gates `MigrateAsync()` with `if (app.Environment.IsDevelopment())`. Comment block documents production strategy. River documents `dotnet ef database update` in the Pi 5 deployment runbook.
