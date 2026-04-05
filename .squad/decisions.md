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

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction
