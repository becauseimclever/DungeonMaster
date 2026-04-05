# Rory — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** Backend Dev — WebAPI, Discord bot, PostgreSQL, Ollama transport layer

## Learnings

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

