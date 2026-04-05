# Clara — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** Frontend Dev — Blazor WASM, custom CSS framework, theming

## Learnings

### 2026-04-05 — Project Inception

- Stack: .NET 10, Blazor WASM, custom CSS framework (fully custom — zero third-party).
- **Code-behind pattern is mandatory, no exceptions**: every `.razor` file paired with `.razor.cs` partial class. `.razor` files contain only template/bindings; all C# logic lives in `.razor.cs`. This is critical for bUnit test instrumentation.
- **TDD**: write bUnit tests before implementing components. Danny gates quality.
- **Theming**: CSS custom properties in `:root`. Theme classes override variables (e.g., `.theme-dark`, `.theme-arcane`). Theme propagated via Blazor `CascadingParameter`.
- Project layout: `DungeonMaster.Web` for Blazor WASM app. Tests in `DungeonMaster.Web.Tests`.
- Management UI controls: campaigns, adventurers, story configuration for the Gallanthia Discord bot.
- Fortinbra wants a custom CSS framework — themeable and not tied to any existing design system.
