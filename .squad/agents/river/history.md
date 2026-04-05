# River — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** DevOps — Docker builds, hardened images, Pi 5 deployment

## Learnings

### 2026-04-05 — Project Inception

- Deployment target: **Raspberry Pi 5** running Docker.
- **No Docker for local development** — Fortinbra runs natively with `dotnet run`. Document this clearly in README.
- Multi-stage Dockerfile: SDK build stage → minimal/distroless runtime stage.
- Hardening: non-root user, no secrets in image layers, read-only root filesystem where possible, minimal base (Alpine or distroless).
- Ollama: runs on host machine — NOT containerised. App accesses it via HTTP. Do not try to include Ollama in Docker setup.
- PostgreSQL: containerised with named persistent volume. Never use `latest` tag.
- All secrets via environment variables at runtime: `DISCORD_BOT_TOKEN`, `OLLAMA_BASE_URL`, DB connection string.
- CI/CD: GitHub Actions — build, test, push image.
- Deployment Review ceremony: I review all infra changes with The Doctor and Rory before shipping.
- Stack: .NET 10 applications. Docker compose for Pi 5.

### 2026-04-04 — Library & CQRS Standards

- **NuGet:** MIT/Apache 2.0 only. License audits required.
- **Mocking:** Moq only for all unit tests.
- **CQRS+REST:** All APIs follow CQRS + REST conventions.
- **StyleCop:** Latest beta. SA1633 disabled.

