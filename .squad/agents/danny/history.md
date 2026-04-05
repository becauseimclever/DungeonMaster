# Danny — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** Tester — TDD gatekeeper across all layers

## Learnings

### 2026-04-05 — Project Inception

- **TDD is a first-class requirement** — not optional. I define test cases before implementation agents start work (TDD Kickoff ceremony).
- Frameworks: xUnit for all unit/integration tests. bUnit for Blazor component tests.
- **Blazor code-behind pattern** is what makes bUnit work correctly on components — Clara and I depend on this. Components without code-behind don't instrument properly.
- Test naming: `MethodName_StateUnderTest_ExpectedBehavior`. AAA structure (Arrange/Act/Assert) always.
- No magic values in tests — named constants or builder pattern.
- I am a reviewer: I can reject work that lacks tests. Rejected work → original author locked out of the revision.
- Stack context: .NET 10, WebAPI (xUnit + WebApplicationFactory), Blazor (bUnit), Bot commands (mock Discord.Net), Core (pure unit tests).
- Fortinbra applies TDD pragmatically — this is not about 100% line coverage for the sake of it; it's about writing testable, confidence-giving code.

### 2026-04-04 — Library & CQRS Standards

- **Mocking:** Moq only — no NSubstitute, FakeItEasy.
- **Assertions:** Shouldly or plain xUnit — no FluentAssertions.
- **NuGet:** MIT/Apache 2.0 only. AutoMapper banned — use Mapperly (MIT).
- **CQRS+REST:** All APIs follow CQRS (commands mutate, queries read) + REST conventions.
- **MediatR:** Restricted — default NO. CQRS implemented directly.

### 2026-04-06 — Test Infrastructure Setup

- **Test packages installed across all 5 test projects:**
  - **Moq 4.20.72** — mocking framework (all 5 projects)
  - **Shouldly 4.3.0** — assertion library (all 5 projects)
  - **bUnit 2.7.2** — Blazor component testing (Web.Tests only)
- **Placeholder tests created** in all 5 test projects following the `MethodName_StateUnderTest_ExpectedBehavior` naming convention and AAA structure.
- **StyleCop SA0001 suppression added** to all test project .csproj files via `<NoWarn>$(NoWarn);SA0001</NoWarn>` — test projects don't generate XML documentation, which triggers SA0001 without suppression.
- **stylecop.json updated** to include `documentationCulture` setting.
- Test run verified: **5 test projects discovered, 5 tests passed, 0 failures**.
- **Ready for TDD:** Placeholder tests confirm xUnit, Moq, Shouldly, and bUnit integration works correctly. Real feature tests will replace placeholders as specs are implemented.

### 2026-04-05 — Cross-team context from Wave 1-2 completion

- **Rory completed Spec #1** (11-project solution, clean build): `.slnx` is the solution file. All test projects exist and are discoverable. Ready for test implementation.
- **River completed Spec #2** (CI/CD pipelines live): Coverage is now enforced at 80% line / 90% branch. Every PR triggers ci.yml. Your test coverage reports appear automatically on PRs.
- **Test infrastructure verified** — Moq, Shouldly, bUnit all integrated and working. Placeholder tests confirm everything is wired up correctly.
- **Human DM override is foundational** — This affects game design. Specs from The Doctor will include requirements for overridable AI DM behavior. Flag any specs that mention AI DM / Ollama / combat adjudication.
- **Next wave:** The Doctor delivers specs #3–9. You'll read Test Scenarios and write failing tests before Rory/Clara implement. River's CI automatically verifies coverage.

