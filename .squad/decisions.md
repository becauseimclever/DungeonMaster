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
