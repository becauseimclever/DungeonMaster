# Rory — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** Backend Dev — WebAPI, Discord bot, PostgreSQL, Ollama transport layer

## Learnings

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

- **River completed Spec #2** (ci.yml, docker-build-publish.yml, release.yml, Dockerfiles): CI/CD is live. All PRs now trigger workflows with coverage enforcement (80% line / 90% branch). Build verification happens automatically.
- **Danny completed test infrastructure** (Moq 4.20.72, Shouldly 4.3.0, bUnit 2.7.2): All test projects can now run with proper mocking and assertions. Placeholder tests passing. Ready for feature specs.
- **Solution file is `.slnx` (not `.sln`)** — confirmed native format for .NET 10. All of Danny's and future agents' commands will use `DungeonMaster.slnx`.
- **Human DM override is foundational** — All specs touching AI DM (Missy's work) must include override mechanisms for the Human DM.
- **Next wave:** Clara replaces Bootstrap + enforces code-behind. The Doctor delivers specs #3–9. Danny writes failing tests from Test Scenarios section of specs before implementation.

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

