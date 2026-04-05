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

