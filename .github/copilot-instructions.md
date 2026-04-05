# GitHub Copilot Instructions — DungeonMaster

## Project Overview

DungeonMaster is a .NET 10 application with three integrated parts:

- **WebAPI** — management backend for the Discord bot and game state
- **Blazor WASM** — management frontend (campaigns, adventurers, story configuration)
- **Discord Bot** — AI-driven Dungeon Master facilitating stories in the land of Gallanthia

The Discord bot uses **Ollama** (running locally on the host PC) for natural language generation, enabling the bot to act as a living, responsive Dungeon Master.

---

## Tech Stack

| Concern | Technology |
|---------|-----------|
| Runtime | .NET 10 |
| Discord | Discord.Net |
| Database | PostgreSQL (EF Core) |
| NLP/LLM | Ollama (local, HTTP) |
| Frontend | Blazor WASM |
| CSS | Custom-built framework (no third-party) |
| Deployment | Docker → Raspberry Pi 5 (hardened images) |
| Local dev | Native .NET 10 (no Docker locally) |

---

## Non-Negotiable Engineering Standards

### Test-Driven Development (TDD)

- **Write the failing test first. Always. No exceptions.**
- Every feature, endpoint, service, component, and bot command has tests.
- **xUnit** for all non-component tests.
- **bUnit** for all Blazor component tests.
- Test naming convention: `MethodName_StateUnderTest_ExpectedBehavior`
- Arrange / Act / Assert structure — always.
- No magic values in tests — use named constants or builder patterns.

### Blazor Code-Behind Pattern

**Every Razor component MUST use the code-behind pattern.** No exceptions.

```
MyComponent.razor        ← template only (bindings/expressions)
MyComponent.razor.cs     ← partial class with all C# logic
```

This ensures components appear correctly in bUnit test instrumentation. Putting C# logic directly in `.razor` files is a build violation.

### SOLID Principles (Pragmatic)

- **S** — Single Responsibility: one reason to change per class/method
- **O** — Open/Closed: extend via interfaces and abstractions, not modification
- **L** — Liskov Substitution: subtypes must honour their contracts
- **I** — Interface Segregation: small, focused interfaces over fat ones
- **D** — Dependency Inversion: depend on abstractions; inject via constructor

Be pragmatic — don't over-engineer, but explain violations explicitly when they occur.

### Clean Code

- Meaningful, self-documenting names — no abbreviations, no Hungarian notation
- Small functions with a single responsibility
- No magic numbers — named constants or configuration
- Prefer readability over cleverness

---

## CSS Framework Rules

- **Zero third-party CSS frameworks.** No Bootstrap, Tailwind, MudBlazor, Bulma, Ant Design, etc.
- All styles are part of the custom DungeonMaster CSS framework.
- **Full theming support via CSS custom properties (variables).**
- Theme tokens defined in `:root {}` and overridden by theme selector classes (e.g., `.theme-dark`, `.theme-arcane`).
- Blazor components propagate themes via `CascadingParameter`.

---

## Project Structure

```
DungeonMaster/
├── src/
│   ├── DungeonMaster.Api/              # WebAPI (controllers, middleware, program)
│   ├── DungeonMaster.Web/              # Blazor WASM (components, pages, CSS framework)
│   ├── DungeonMaster.Bot/              # Discord Bot (commands, event handlers, hosted service)
│   ├── DungeonMaster.Core/             # Domain models, interfaces, business logic
│   ├── DungeonMaster.Infrastructure/   # EF Core, Postgres, Ollama HTTP client, repositories
│   └── DungeonMaster.Shared/           # DTOs shared between API and Blazor WASM
├── tests/
│   ├── DungeonMaster.Api.Tests/
│   ├── DungeonMaster.Web.Tests/        # bUnit component tests
│   ├── DungeonMaster.Bot.Tests/
│   ├── DungeonMaster.Core.Tests/
│   └── DungeonMaster.Infrastructure.Tests/
├── docker/
│   └── Dockerfile                      # Multi-stage hardened build
├── .github/
│   └── copilot-instructions.md
└── .squad/                             # AI team state (do not hand-edit)
```

---

## Key Domain Concepts

| Term | Meaning |
|------|---------|
| **Gallanthia** | The fantasy world where all stories take place |
| **Adventurer** | A Discord user participating in a story |
| **Campaign** | A running story/adventure in Gallanthia |
| **Session** | A single play session within a campaign |
| **Dungeon Master** | The bot — uses Ollama to generate narrative responses |
| **Story Engine** | The core NLP pipeline: input → prompt → Ollama → formatted response |

---

## Architecture Patterns

### Dependency Injection

All services registered via .NET DI. Constructor injection everywhere. No service locator pattern.

### Repository Pattern

Data access via repositories implementing interfaces from `DungeonMaster.Core`. EF Core implementations live in `DungeonMaster.Infrastructure`.

### Mediator (CQRS-lite)

Commands and queries separated. Use MediatR or a lightweight equivalent to decouple API controllers from business logic.

### Ollama Integration

- Configured via environment variable: `OLLAMA_BASE_URL` (default: `http://localhost:11434`)
- Abstracted behind `INarrativeEngine` interface
- Prompts are strategy objects — not hardcoded strings in business logic
- Conversation context managed explicitly (not relying on Ollama session state)

---

## Deployment Rules

- **Local development**: Run natively with `dotnet run`. No Docker.
- **Production**: Docker container on Raspberry Pi 5.
- **Dockerfile**: Multi-stage. Build stage uses full SDK; runtime stage uses minimal/distroless base.
- **Security**: Non-root user, no secrets in image, read-only filesystem where possible.
- **Ollama**: Runs on the host PC — accessed via HTTP from the app. Not containerised.
- **Postgres**: Containerised with persistent volume. Connection string via environment variable.

---

## EF Core Conventions

- Use migrations. Never modify an existing migration — always add a new one.
- Fluent API for complex mappings (not data annotations).
- `DbContext` per bounded context if the model grows significantly.

---

## Discord Bot Conventions

- Use slash commands (not prefix commands).
- All commands registered via Discord.Net's interaction framework.
- Commands are thin — delegate to services/mediator immediately.
- Bot token via environment variable: `DISCORD_BOT_TOKEN`.
