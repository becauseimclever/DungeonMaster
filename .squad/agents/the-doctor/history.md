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

