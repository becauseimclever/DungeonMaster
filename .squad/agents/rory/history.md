# Rory — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** Backend Dev — WebAPI, Discord bot, PostgreSQL, Ollama transport layer

## Learnings

### 2026-04-10 — Spec #19 Enemy System

**Status:** ✅ Complete (Core + Infrastructure + API wired)

**What was done:**
- Added Enemy/Encounter entities with CombatStats owned value object and loot tables
- Implemented EnemyService + EncounterService with dice-based loot rolls
- Added EnemyController + EncounterController endpoints and registered services

**Test Results:**
- Enemy/Encounter Core + API tests passing

### 2026-04-09 — Spec #17 Image Management

**Status:** ✅ Complete (Core + Infrastructure + API wired)

**What was done:**
- Added StoredImage EF configuration + DbSet and implemented ImageService (disk storage + Ollama base64 generation)
- Added ImageController endpoints for upload, generate, stream, and delete with auth policies
- Enabled infrastructure image tests and aligned test constants

**Test Results:**
- Infrastructure image tests: 6/6 passing
- Core image tests could not run due to unrelated missing Enemy/Encounter types in Core test project

### 2026-04-08 — Spec #7 Campaign Init (CLOSED)

**Status:** ✅ Closed

**What was done:**
- Added Campaign/CampaignPlayer entities and CampaignStatus enum
- Implemented CampaignService + API CampaignController with DM-only writes
- Configured EF Core mappings with ulong→long conversions for Discord IDs
- Registered campaign DbSets and service DI
- All tests passing

**Decision logged:** `.squad/decisions.md` — Spec #7 EF Conversions (ulong Discord IDs mapped to long)

### 2026-04-08 — Spec #15 AI Action System (CLOSED)

**Status:** ✅ Closed (Core + Infrastructure complete)

**What was done:**
- Implemented AiActionDispatcher with dynamic handler resolution via IServiceProvider + reflection
- Supports extensibility for new actions without switch statement growth
- Missing handler errors converted to failure results
- RollDice handler and other action handlers fully tested

**Test Results:**
- Core + Infrastructure tests: Passing

**Decision logged:** `.squad/decisions.md` — AI Action Dispatcher Resolution Strategy

### 2026-04-08 — Spec #17 Image Management (IN FLIGHT)

**Status:** 🚀 TDD phase pending

**Context:** Spec written by The Doctor. Awaiting Danny's TDD Kickoff ceremony before implementation assignment.

### 2026-04-08 — Spec #18 Ollama Model Config (Retry 2, CLOSED)

**Status:** ✅ Closed

**What was done:**
- Added `GetByConditionAsync` to `IRepository<T>` and EF implementation for registry lookups
- Updated `OllamaModelRegistry` to use the new repository method
- Extended image-capable heuristic to include `sdxl`
- Implemented 3-tier fallback chain (DB → `OLLAMA_MODEL` → `"llama3"`)

**Test Results:**
- Core tests: 12/12 passing
- Infrastructure tests: All passing

**Decision logged:** `.squad/decisions.md` — Spec #18 Ollama Model Configuration (initial + retry notes)

### 2026-04-06 — Spec #4 World Building Test Fixes and Verification

**Status:** ✅ Complete (all 15 tests passing)

**What was done:**
- Fixed StyleCop violations in Danny's World Building tests (SA1200, SA1413)
- Fixed Moq setup callback signatures to match IRepository<T> method signatures (with CancellationToken parameters)
- Verified all World Building implementation already complete (entities, services, infrastructure, API)

**Test Results:**
- WorldServiceTests: 8/8 passing
- WorldControllerTests: 7/7 passing

**Key Fix:** Moq callbacks must match method signatures exactly, including CancellationToken:
```csharp
// Wrong: .ReturnsAsync((World w) => w)
// Right: .ReturnsAsync((World w, CancellationToken ct) => w)
```

**Implementation confirmed working:**
- Core: World, Region, Settlement, Faction, Lore entities with DomainException
- Services: IWorldService, WorldService with full CRUD + region management
- Infrastructure: EF Core configurations, DbSet registrations
- API: WorldController with auth policies, CORS support
- Extensions: AddWorldBuilding(), AddAppCors() wired in Program.cs

Decision file: `.squad/decisions/rory-spec4-worldbuilding.md`

### 2026-04-05 — Solution Scaffold (Spec #1)

- Scaffolded complete .NET 10 solution structure: 6 source projects + 5 test project stubs = 11 total projects in `DungeonMaster.slnx`.
- **Package versions used:**
  - MinVer: 7.0.0 (latest stable)
  - StyleCop.Analyzers: 1.2.0-beta.556 (latest preview as of 2026-04-05)
- **Layer dependencies enforced:**
  - Core: zero external project dependencies (clean domain layer)
  - Shared: independent — no references to Core or Infrastructure
  - Infrastructure: references Core only
  - Api: references Core, Shared, Infrastructure
  - Bot: references Core, Shared
  - Test projects: each references its corresponding source project
- **Directory.Build.props** applies to all projects:
  - `Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`
  - `AnalysisLevel=latest`, `EnforceCodeStyleInBuild=true`
  - `GenerateDocumentationFile=true` (except for test projects)
  - MinVer versioning with `v` tag prefix, `preview` pre-release identifier
  - StyleCop.Analyzers with `stylecop.json` configuration
- **stylecop.json** disables SA1633 (no copyright headers), using directives outside namespace.
- **Build result:** `dotnet build DungeonMaster.slnx --configuration Release` exits 0 with zero errors, zero warnings.
- **Test discovery:** All 5 test projects discovered by `dotnet test` (no tests yet — Danny will add stubs in Wave 2).
- **Issues encountered:**
  - .NET 10 SDK creates `.slnx` format (XML-based) instead of classic `.sln` — adapted commands to use `DungeonMaster.slnx`.
  - Blazor WASM template generated using directives out of alphabetical order — fixed SA1210 violation.
  - Bot placeholder Program.cs initially had only comments (no entry point) — added `await Task.CompletedTask;` for valid Main.
  - Blazor template includes Bootstrap by default — Clara will replace with custom CSS framework in Wave 2.
- **For Wave 2 agents:**
  - **Danny:** Test project stubs exist but are empty (deleted `UnitTest1.cs` files). Add placeholder tests and any missing test packages (e.g., Moq, Shouldly, bUnit for Web.Tests).
  - **Clara:** Blazor Web project includes default template files (Counter, Weather pages, Bootstrap CSS). Replace with custom DungeonMaster CSS framework and clean App.razor with code-behind pattern.
  - **All:** `DungeonMaster.slnx` is the solution file (not `.sln`) — use this in all dotnet commands.

### 2026-04-05 — Cross-team context from Wave 1-2 completion

- **Clara completed Wave 2:** Custom CSS framework built (10 files, complete design token contract), Bootstrap purged (60k lines), code-behind pattern enforced, VS Code dark+ and light+ themes implemented. All UI foundation locked. Focus now on component implementation (specs #3–6 pending approval).
- **Danny completed test infrastructure:** Moq 4.20.72, Shouldly 4.3.0, bUnit 2.7.2 all integrated. Placeholder tests passing (5 test projects discoverable). Ready for feature test implementation.
- **The Doctor completed specs #3–9:** All 9 specs written (specs #3–9 are Draft, pending approval). Specs #4 (World Building) and #5 (Ruleset Management) define domain entities you'll need to implement via EF Core migrations. Both use singleton pattern (World, HouseRules) — ensure migrations support upsert.
- **Specs #4 & #5 domain entities:**
  - Spec #4: World singleton, Regions, Factions, NPCs, Player Characters (all fed to Ollama via markdown fields)
  - Spec #5: D&D 5e base ruleset (pre-seeded, read-only) + custom rulesets + HouseRules singleton
  - Pattern: Singleton entities use GET-initializes-if-missing, PUT-updates pattern (no DELETE)
  - Markdown fields preserved verbatim for Ollama consumption
- **Specs #7–9 depend on your work:** Campaign Initialization (#7) → Player Enrollment (#8) → Character Sheet Setup (#9). All require domain models from specs #4, #5. Spec #9 requires EF Core owned entity for AbilityScores (6 columns with `AbilityScores_` prefix, no separate table).
- **Human DM override is foundational:** This affects your implementation strategy. Ollama outputs are proposals; Human DM can override at any point. Future specs will detail override mechanisms.
- **Next wave:** Danny writes failing tests. You implement to pass. Clara builds UI. River's CI verifies coverage (80% line / 90% branch).

### 2026-04-05 — Wave 2 Complete: All Specs Written, Ready for Approval

**Status:** Foundation is solid. All 9 specs drafted. Specs #3–9 pending The Doctor's approval pass. Once approved, Danny will write failing tests, and you can begin backend implementation.

**Critical dependencies for your implementation:**
- Spec #4 (World Building) and #5 (Ruleset Management) define your core domain
- Both use singleton entity pattern — upsert in migrations
- Markdown fields go to Ollama; preserve verbatim
- Spec #7 (Campaign) requires Postgres unique partial index (`WHERE Status = 'Active'`)
- Spec #9 (Character Sheet) requires EF Core owned entity (AbilityScores)

### 2026-04-05 — Project Inception

- Stack: .NET 10, Discord.Net, PostgreSQL (EF Core), Ollama HTTP (I own the client; Missy owns NLP logic on top).
- **TDD mandatory**: write failing test first, always. Danny reviews and gates test quality.
- Project layout: `DungeonMaster.Api` (WebAPI), `DungeonMaster.Bot` (Discord bot), `DungeonMaster.Core` (interfaces/domain), `DungeonMaster.Infrastructure` (EF Core, repos, Ollama client).
- Discord.Net: slash commands via interaction framework. Commands are thin — delegate to services immediately.
- EF Core: Fluent API for mappings. Never modify existing migrations — always add new ones.
- Constructor DI everywhere. No service locator. Every service has an interface in `Core`.
- Bot token: `DISCORD_BOT_TOKEN` env var. Ollama URL: `OLLAMA_BASE_URL` env var (default `http://localhost:11434`).
- Fortinbra prefers pragmatic SOLID — explain violations, don't gold-plate.

### 2026-04-04 — Library & CQRS Standards

- **NuGet:** MIT/Apache 2.0 only. FluentAssertions and AutoMapper banned. Use Shouldly or Mapperly (MIT).
- **Mocking:** Moq only — no NSubstitute, FakeItEasy.
- **CQRS+REST:** All APIs follow CQRS (commands mutate, queries read) + REST conventions.
- **MediatR:** Restricted — default NO. Implement CQRS directly without it.
- **StyleCop:** Latest beta. SA1633 (copyright headers) disabled.

### 2026-04-06 — Spec #12 API Auth + CORS Complete (commit TBD)

**Status:** ✅ APPROVED and closed

**Completed:** JWT Bearer middleware, authorization policies, CORS extension, OIDC discovery.

**Key Results:**
- 12/12 API auth tests passing
- JWT validation enforces audience + issuer + lifetime + signature
- Three authorization policies: RequireDungeonMaster, RequirePlayer, RequireAdmin
- CORS extension reads BLAZOR_ORIGIN from config (no wildcard origins)
- `RequirePlayer` policy accepts both `player` and `dungeon-master` roles (inheritance model)

**Tests Verified:** API layer fully spec-compliant.

### 2026-04-06 — Spec #6 Item Catalog Complete

**Status:** ✅ COMPLETE

**Implementation:**
- Item/Weapon/Armor/Spell entities with TPH (Table Per Hierarchy) discriminator
- ItemType and ItemRarity enums (7 types, 5 rarities)
- ItemService with full CRUD + SetItemImageAsync (ImageId stub for spec #17)
- ItemController with role-based auth (RequirePlayer for reads, RequireDungeonMaster for writes)
- ItemConfiguration with Fluent API (no data annotations in Core)
- All 17 tests passing (10 Core + 7 API)

**Key Decisions:**
- Item.ImageId is nullable Guid without FK constraint (deferred to spec #17 StoredImage)
- TPH inheritance strategy for Item specializations (single table, ItemType discriminator)
- Duplicate name validation throws DomainException
- ItemDto maps to base Item properties only (type-specific props not in DTO)

**Commit:** Bundled with spec #5 in commit a44d8fa (feat: implement spec #5 Ruleset Management)

### 2026-04-06 — Specs #4, #5, #6 Wave 3 Tier 2 Completion

**Status:** Specs #4, #5, #6 ✅ ALL COMPLETE (45 tests passing)

**Spec #4 (World Building):** ✅ COMPLETE (15/15 tests passing)
- World, Region, Settlement, Faction, Lore entities with EF Core configs
- WorldService + WorldController (DM-only)
- Fixed Moq signature matching (CancellationToken required in callbacks)

**Spec #5 (Ruleset Management):** ✅ COMPLETE (13/13 tests passing)
- Ruleset, Rule, CustomRule entities with priority-based conflict resolution
- RulesetService + RulesetController with authorization policies
- DM-only write access, player read access

**Spec #6 (Item Catalog):** ✅ COMPLETE (17/17 tests passing)
- Item base entity with TPH inheritance (Weapon, Armor, Spell)
- ItemType (7 types) and ItemRarity (5 rarities) enums
- ItemService + ItemController with role-based access
- Item.ImageId deferred FK constraint until Spec #17


