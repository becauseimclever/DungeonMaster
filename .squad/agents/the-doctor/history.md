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
