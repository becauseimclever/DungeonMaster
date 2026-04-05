# Feature Spec: Solution Structure — scaffold .NET 10 multi-project solution

| Field | Value |
|---|---|
| **Feature** | Solution Structure |
| **Issue** | [#1](https://github.com/becauseimclever/DungeonMaster/issues/1) |
| **Status** | Draft |
| **Author** | Fortinbra |
| **Date** | 2026-04-04 |

---

## Overview

### What it does
Scaffolds the complete .NET 10 multi-project solution for DungeonMaster, establishing clean architecture layers, test project structure, and shared build configuration at the repository root.

### Why it's needed
Before any feature development can begin, the solution must have a consistent, buildable structure that all agents can work within. This spec establishes the project layout, shared `Directory.Build.props`, and all test projects wired up for TDD from day one. It mirrors the BudgetExperiment pattern that is already proven in production.

### Out of scope
- Any actual feature implementation (no domain entities, no API controllers, no Blazor pages)
- EF Core `DbContext` or database migrations — that is the Infrastructure setup spec
- Docker, CI/CD, and GitHub Actions — covered in spec [#2](https://github.com/becauseimclever/DungeonMaster/issues/2)
- NuGet packages beyond structural bootstrapping (MinVer, StyleCop, xUnit, bUnit)
- Ollama, Discord.Net, or PostgreSQL wiring

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched

All projects are new — this IS the architecture.

**Source projects (`src/`):**

| Project | Layer | Description |
|---|---|---|
| `DungeonMaster.Api` | Host | ASP.NET Core 10 WebAPI. Hosts the management API and serves the Blazor WASM static files. Entry point for Docker image. |
| `DungeonMaster.Web` | Host | Blazor WebAssembly client. Management UI for the Discord bot. All components use the code-behind pattern (`.razor` + `.razor.cs`). |
| `DungeonMaster.Bot` | Host | Discord bot console host. Connects to Discord via Discord.Net and handles slash commands. Thin — delegates immediately to Core services. |
| `DungeonMaster.Core` | Domain + Application | Domain entities, aggregates, value objects, domain events, repository interfaces, and application services / use cases. Zero external dependencies. |
| `DungeonMaster.Infrastructure` | Infrastructure | EF Core + PostgreSQL, Ollama HTTP client, Discord.Net adapters. Implements interfaces defined in `DungeonMaster.Core`. |
| `DungeonMaster.Shared` | Contracts | DTOs, API request/response models, enums, constants shared between `Api`, `Web`, and `Bot`. No Core or Infrastructure references. |

**Test projects (`tests/`):**

| Project | Framework | Tests |
|---|---|---|
| `DungeonMaster.Api.Tests` | xUnit | Controller + minimal API endpoint integration tests |
| `DungeonMaster.Web.Tests` | xUnit + bUnit | Blazor component tests (code-behind pattern required for test instrumentation) |
| `DungeonMaster.Bot.Tests` | xUnit | Discord command handler unit tests |
| `DungeonMaster.Core.Tests` | xUnit | Domain entity and application service unit tests |
| `DungeonMaster.Infrastructure.Tests` | xUnit | EF Core repository tests against test Postgres or in-memory substitute |

### New interfaces in `DungeonMaster.Core`
None for this spec — structure only. Interfaces are defined per feature spec.

### Data flow
None — this is structural scaffolding only. Data flow is defined per feature spec.

### Integration points with existing systems
None — this spec is the foundation. All future specs depend on this structure being in place.

---

## API Contract *(Rory)* — N/A

No API endpoints in this spec. Structural scaffolding only.

---

## UI Specification *(Clara)* — N/A

No UI components in this spec. The Blazor project is created empty with the code-behind pattern enforced by a placeholder `App.razor` + `App.razor.cs`.

---

## NLP / AI Behaviour *(Missy)* — N/A

No Ollama integration in this spec.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a clean checkout of the repository  
   **When** `dotnet build DungeonMaster.sln --configuration Release` is run  
   **Then** all 11 projects compile with zero errors and zero warnings (`TreatWarningsAsErrors=true` in `Directory.Build.props`)

2. **Given** all source and test projects exist in the solution  
   **When** `dotnet test DungeonMaster.sln` is run  
   **Then** the test runner discovers all 5 test projects and reports zero failures (empty test suites pass by convention)

3. **Given** `Directory.Build.props` defines `Nullable=enable` and `ImplicitUsings=enable`  
   **When** any project is compiled  
   **Then** nullable reference types and implicit usings are enforced solution-wide without per-project declarations

4. **Given** `DungeonMaster.Web.Tests` references bUnit  
   **When** a placeholder Razor component test class is compiled and run  
   **Then** bUnit resolves without errors and the empty test class reports as passed

### Edge cases

1. **Given** `DungeonMaster.Infrastructure` references `DungeonMaster.Core`  
   **When** a developer attempts to add a reference from `DungeonMaster.Core` to `DungeonMaster.Infrastructure`  
   **Then** the build fails with a circular reference error (enforced by project reference direction)

2. **Given** `DungeonMaster.Shared` has no reference to `DungeonMaster.Core` or `DungeonMaster.Infrastructure`  
   **When** the solution is built  
   **Then** `DungeonMaster.Shared` compiles independently with no layer violations

### Error / failure cases

1. **Given** a `.razor` file is added to `DungeonMaster.Web` without a corresponding `.razor.cs` code-behind  
   **When** `dotnet build` is run  
   **Then** the build succeeds but Danny's code review gate rejects the PR (enforced by PR checklist — compiler cannot statically enforce this)

---

## Acceptance Criteria

### Functional
- [ ] `DungeonMaster.sln` exists at repo root and references all 6 source projects and all 5 test projects
- [ ] `dotnet build DungeonMaster.sln --configuration Release` exits 0 with no errors and no warnings
- [ ] `dotnet test DungeonMaster.sln` exits 0 with all 5 test projects discovered and passing
- [ ] `Directory.Build.props` applies `Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`, `AnalysisLevel=latest`, `EnforceCodeStyleInBuild=true`, MinVer, and StyleCop.Analyzers to all projects
- [ ] `coverlet.runsettings` present and mirrors BudgetExperiment configuration (coverage exclusions for generated code)
- [ ] `stylecop.json` present and mirrors BudgetExperiment configuration
- [ ] `DungeonMaster.Core` has no references to `DungeonMaster.Infrastructure`, `DungeonMaster.Api`, `DungeonMaster.Web`, or `DungeonMaster.Bot`
- [ ] `DungeonMaster.Shared` has no references to `DungeonMaster.Core` or `DungeonMaster.Infrastructure`
- [ ] `DungeonMaster.Web` contains a placeholder `App.razor` + `App.razor.cs` code-behind pair

### Non-functional
- [ ] Solution structure mirrors BudgetExperiment layout: `src/` and `tests/` as top-level directories, solution at repo root
- [ ] No hardcoded version numbers — MinVer drives versioning from git tags (`v*` prefix, `preview` pre-release identifier)
- [ ] StyleCop.Analyzers enabled on all projects via `Directory.Build.props` (not per-project)
- [ ] `GenerateDocumentationFile=true` in `Directory.Build.props`

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Review test scenarios and confirm they are testable; note bUnit placeholder test requirement | Spec approved |
| Rory | Create `DungeonMaster.sln`, all 6 `src/` projects, `Directory.Build.props`, `stylecop.json`, `coverlet.runsettings` | Spec approved |
| Clara | Add placeholder `App.razor` + `App.razor.cs` to `DungeonMaster.Web`; verify bUnit test project compiles | Rory's projects exist |
| Danny | Run `dotnet build` + `dotnet test`; confirm all acceptance criteria green | Rory + Clara done |
| River | Verify `.gitignore` covers all new build artefacts (`bin/`, `obj/`, `TestResults/`) | Spec approved |
| Danny | Final pass — confirm no layer violations, confirm code-behind placeholder present | All tasks done |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] `dotnet build DungeonMaster.sln --configuration Release` exits 0, no warnings
- [ ] `dotnet test DungeonMaster.sln` exits 0
- [ ] All 11 projects present in solution (6 `src/` + 5 `tests/`)
- [ ] Code reviewed and approved by The Doctor
- [ ] `Directory.Build.props` settings apply to all projects without per-project overrides
- [ ] Blazor `App` component uses code-behind pattern (`.razor` + `.razor.cs`)
- [ ] Layer dependency rules satisfied (Core has no external deps, Shared is independent)
- [ ] GitHub issue [#1](https://github.com/becauseimclever/DungeonMaster/issues/1) closed and linked to merged PR

---

## Deployment Notes *(River)* — N/A

No infrastructure changes in this spec. Docker and CI/CD are in spec [#2](https://github.com/becauseimclever/DungeonMaster/issues/2).
