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

### 2026-04-04 — CI/CD Infrastructure (Spec #2)

- Successfully delivered all CI/CD workflows following BudgetExperiment patterns
- **Files created for spec #2:**
  - `.github/workflows/ci.yml` — PR and main branch CI with coverage enforcement
  - `.github/workflows/docker-build-publish.yml` — Multi-arch Docker build and Pi 5 deploy
  - `.github/workflows/release.yml` — Automated changelog and GitHub Releases
  - `Dockerfile` — Multi-stage build from source for local verification
  - `Dockerfile.prebuilt` — Single-stage using GHA publish artifact (used in CI)
  - `.dockerignore` — Excludes build artifacts, tests, docs from Docker context
  - `cliff.toml` — git-cliff conventional-commits changelog configuration
  - `coverlet.runsettings` — Coverage exclusions for generated code and migrations
  - `.editorconfig` — Code style enforcement (SA1633 disabled per project standards)
  - `docker-compose.pi.yml` — Pi 5 production compose with Postgres and API
  - `docs/DEPLOY-QUICKSTART.md` — Complete Pi 5 deployment guide

- **BudgetExperiment patterns used:**
  - All workflows adapted from BudgetExperiment reference repository
  - Runtime image: `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` (distroless, non-root, ICU support)
  - Multi-arch builds via matrix strategy: `linux/amd64` on `ubuntu-latest`, `linux/arm64` on `ubuntu-24.04-arm`
  - Build-by-digest pattern with final multi-arch manifest merge
  - Coverage threshold: 80% line / 90% branch enforced via `irongut/CodeCoverageSummary@v1.3.0`
  - Sticky PR coverage comments via `marocchino/sticky-pull-request-comment@v2`
  - Test results published to Checks tab via `dorny/test-reporter@v1`

- **GitHub Actions versions used:**
  - `actions/checkout@v4`
  - `actions/setup-dotnet@v4`
  - `actions/cache@v4`
  - `actions/upload-artifact@v4`
  - `actions/download-artifact@v4`
  - `docker/setup-buildx-action@v3`
  - `docker/login-action@v3`
  - `docker/metadata-action@v5`
  - `docker/build-push-action@v6`
  - `danielpalme/ReportGenerator-GitHub-Action@5`
  - `irongut/CodeCoverageSummary@v1.3.0`
  - `marocchino/sticky-pull-request-comment@v2`
  - `dorny/test-reporter@v1`
  - `orhun/git-cliff-action@v4`
  - `softprops/action-gh-release@v2`
  - `appleboy/ssh-action@v1`

- **Adaptations from BudgetExperiment:**
  - Image name: `ghcr.io/${{ github.repository_owner }}/dungeonmaster` (lowercase, dynamic)
  - Entry point: `DungeonMaster.Api.dll` (not BudgetExperiment.Api.dll)
  - Added `OLLAMA_BASE_URL` and `DISCORD_BOT_TOKEN` to docker-compose.pi.yml
  - Added `extra_hosts` to enable host.docker.internal access for Ollama on host PC
  - Coverage exclusions adapted for DungeonMaster namespaces (migrations, generated code, Program.cs)
  - Excluded test filter: `Category!=E2E&Category!=ExternalDependency&Category!=Performance`

- **No merge conflicts:** Rory's solution structure files (Directory.Build.props, stylecop.json, src/, tests/) and my CI/CD files (workflows, Dockerfiles, root configs) are completely separate.

- **Danny verification checklist for first CI run:**
  1. Open a test PR and verify CI workflow runs green
  2. Confirm coverage comment appears on PR
  3. Verify test results visible in Checks tab
  4. Push a `v0.1.0-alpha.1` tag and verify multi-arch images appear in GHCR
  5. Confirm GitHub Release is created with changelog
  6. Verify Pi 5 deploy step runs (may fail if SSH secrets not configured yet — document clearly)

### 2026-04-05 — Cross-team context from Wave 1-2 completion

- **Rory completed Spec #1** (11-project solution, Directory.Build.props, StyleCop): Solution is build-clean (0 errors, 0 warnings). `.slnx` is the solution file format for .NET 10.
- **Danny completed test infrastructure** (Moq 4.20.72, Shouldly 4.3.0, bUnit 2.7.2): All test projects discoverable and running. 5 placeholder tests passing. CI workflows will verify coverage on each PR.
- **CI/CD is live** — Danny will verify first PR runs workflows green. Coverage comments will appear automatically on PRs.
- **Human DM override is foundational** — Make sure specs touching AI DM (Missy's work) include override mechanisms. Relevant for Ollama integration in docker-compose.pi.yml and deployment guides.
- **Next wave:** Clara replaces Bootstrap. The Doctor delivers specs. Danny writes failing tests from specs. Your CI/CD pipelines verify them automatically.

