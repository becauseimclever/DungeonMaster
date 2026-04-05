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
