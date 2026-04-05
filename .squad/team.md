# Squad Team

> DungeonMaster

## Coordinator

| Name | Role | Notes |
|------|------|-------|
| Squad | Coordinator | Routes work, enforces handoffs and reviewer gates. |

## Members

| Name | Role | Charter | Status |
|------|------|---------|--------|
| The Doctor | Lead / Architect | .squad/agents/the-doctor/charter.md | ✅ active |
| Rory | Backend Dev | .squad/agents/rory/charter.md | ✅ active |
| Clara | Frontend Dev | .squad/agents/clara/charter.md | ✅ active |
| Danny | Tester | .squad/agents/danny/charter.md | ✅ active |
| Missy | AI/NLP Engineer | .squad/agents/missy/charter.md | ✅ active |
| River | DevOps | .squad/agents/river/charter.md | ✅ active |
| Scribe | Session Logger | .squad/agents/scribe/charter.md | ✅ active |
| Ralph | Work Monitor | — | 🔄 Monitor |

## Project Context

- **Project:** DungeonMaster
- **Created:** 2026-04-05
- **Owner:** Fortinbra
- **Universe:** Doctor Who

### Stack

- .NET 10 — WebAPI, Blazor WASM, Discord Bot
- Discord.Net — Discord library
- PostgreSQL — database (EF Core)
- Ollama — local LLM/NLP (host PC, not containerised)
- Custom CSS framework — themeable via CSS custom properties (no third-party frameworks)
- Docker — hardened images, Raspberry Pi 5 deployment only (no Docker for local dev)

### Standards

- TDD: tests before implementation, all layers including Blazor UI
- Blazor: code-behind pattern mandatory (`.razor` + `.razor.cs` — no logic in `.razor` files)
- SOLID + clean code (pragmatic)
- xUnit (unit/integration) + bUnit (component tests)
- Slash commands for Discord bot (Discord.Net interaction framework)
