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

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction
