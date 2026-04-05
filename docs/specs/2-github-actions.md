# Feature Spec: GitHub Actions CI/CD — build, test, Docker publish, Pi 5 deploy

| Field | Value |
|---|---|
| **Feature** | GitHub Actions CI/CD |
| **Issue** | [#2](https://github.com/becauseimclever/DungeonMaster/issues/2) |
| **Status** | Draft |
| **Author** | Fortinbra |
| **Date** | 2026-04-04 |

---

## Overview

### What it does
Establishes three GitHub Actions workflows — CI (build + test + coverage on every PR and push to `main`), Docker multi-arch build-and-publish (triggered on `v*` tags, publishes to GHCR for `linux/amd64` and `linux/arm64`), and Release (git-cliff changelog + GitHub Release). Also delivers the root Docker and tooling files required by the workflows.

### Why it's needed
Automated CI/CD is the foundation of the team's workflow. All feature work depends on green CI, and all Pi 5 deployments depend on the Docker publish pipeline. This spec mirrors the BudgetExperiment patterns that are already successfully deploying to the same Pi 5, adapted for DungeonMaster's multi-host structure.

### Out of scope
- Staging or demo environment deployment
- E2E or performance test jobs in CI (added per later spec when tests exist)
- Playwright browser installation
- Pi 5 `docker-compose.pi.yml` runtime secrets and volume mounts (defined here but full Pi 5 ops guide is a separate doc)
- DungeonMaster.Bot Docker image — the Bot is a separate process; this spec containerises `DungeonMaster.Api` only. A separate Bot image spec will follow.

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — Published and containerised. Docker entry point is `DungeonMaster.Api.dll`. Blazor WASM static files are included in the Api publish output (hosted Blazor pattern).
- [ ] `DungeonMaster.Web` — No separate workflow; WASM output is embedded in the Api publish artifact.
- [ ] `DungeonMaster.Bot` — Out of scope for this spec. Separate Docker image in a future spec.
- [ ] `DungeonMaster.Core` — Not directly touched.
- [ ] `DungeonMaster.Infrastructure` — Not directly touched.
- [ ] `DungeonMaster.Shared` — Not directly touched.

### Workflows

#### `ci.yml` — triggers on PR + push to `main`
1. Checkout (fetch-depth: 0 for MinVer)
2. Setup .NET 10
3. NuGet cache (keyed on `*.csproj` + `Directory.Build.props`)
4. Restore → Build → Test (XPlat Code Coverage; excludes `E2E`, `ExternalDependency`, `Performance` categories)
5. ReportGenerator — merge Cobertura XML, produce `MarkdownSummaryGithub`
6. Publish coverage summary to step summary
7. `irongut/CodeCoverageSummary` — enforce 80% line / 90% branch threshold
8. `marocchino/sticky-pull-request-comment` — sticky coverage comment on PR
9. Upload TRX artefacts (7-day retention) + Cobertura XML (30-day retention)
10. `dorny/test-reporter` — publish test results to Checks tab
11. `concurrency` group: cancel in-progress runs on same branch/PR

#### `docker-build-publish.yml` — triggers on `v*` tags + `workflow_dispatch`
1. **`build-and-test` job** — identical to `ci.yml` steps 1–7 (green tests gate the build)
2. MinVer CLI calculates version from tag → output `version`
3. `dotnet publish DungeonMaster.Api` (framework-dependent, `UseAppHost=false`, `MinVerVersionOverride`)
4. Upload publish artifact
5. **`docker-build` matrix job** (parallel, needs `build-and-test`)
   - Matrix: `linux/amd64` on `ubuntu-latest`, `linux/arm64` on `ubuntu-24.04-arm`
   - Download publish artifact
   - `docker/setup-buildx-action`
   - Login to GHCR with `GITHUB_TOKEN`
   - `docker/metadata-action`
   - `docker/build-push-action` with `Dockerfile.prebuilt`, push by digest, GHA cache per platform
   - Export and upload digest artifact
6. **`docker-merge` job** (needs `docker-build`)
   - Download all digests
   - Create multi-arch manifest with `docker buildx imagetools create`
   - Tags: `{{version}}`, `{{major}}.{{minor}}`, `{{major}}`, SHA, `latest` (on tag), `preview` (on dispatch)
7. **`deploy-pi` job** (needs `docker-merge`, only on tag push)
   - SSH into Pi 5 (`appleboy/ssh-action@v1`)
   - `cd ${{ secrets.PI_DEPLOY_PATH }} && docker compose -f docker-compose.pi.yml pull && docker compose -f docker-compose.pi.yml up -d`

#### `release.yml` — triggers on `v*` tags
1. Checkout (fetch-depth: 0)
2. `orhun/git-cliff-action@v4` with `cliff.toml` — generate changelog for latest tag
3. `softprops/action-gh-release@v2` — create GitHub Release; mark as pre-release for `-alpha`/`-beta`/`-rc` tags

### Root files required

| File | Purpose |
|---|---|
| `Dockerfile` | Multi-stage build-from-source (for local verification; CI uses `Dockerfile.prebuilt`) |
| `Dockerfile.prebuilt` | Single-stage: copies pre-built `./publish` artifact into chiseled runtime image |
| `.dockerignore` | Excludes `obj/`, `bin/`, `TestResults/`, `.git/`, etc. from Docker context |
| `cliff.toml` | git-cliff configuration for conventional-commits changelog (mirrors BudgetExperiment) |
| `coverlet.runsettings` | Coverage collection config — excludes generated code, migrations, Program.cs |
| `stylecop.json` | StyleCop rules (already in scope of spec #1 but River confirms it's present) |
| `.editorconfig` | Code style enforcement, mirrors BudgetExperiment `.editorconfig` |
| `docker-compose.pi.yml` | Pi 5 production Compose file — pulls from GHCR, maps ports, mounts Postgres data volume |

### Runtime image
- Base: `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra`
- Rationale: distroless Ubuntu Noble, non-root (UID 1654), ICU globalization data included, no shell or package manager
- `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false` — required to activate ICU in chiseled-extra
- No `HEALTHCHECK` in Dockerfile (no shell/curl available) — health monitoring via `/health` endpoint through Compose or external probe
- Supports `linux/arm64` natively for Pi 5 (Cortex-A76)

### Data flow

```
git tag v1.0.0
  → release.yml: git-cliff → GitHub Release
  → docker-build-publish.yml:
      build-and-test (dotnet test ✓)
        → dotnet publish → artifact
      docker-build matrix (amd64 + arm64 parallel)
        → push by digest to GHCR
      docker-merge
        → multi-arch manifest at ghcr.io/becauseimclever/dungeonmaster:{tags}
      deploy-pi
        → SSH: docker compose pull + up -d on Pi 5
```

### Integration points with existing systems
- **GHCR** — `ghcr.io/becauseimclever/dungeonmaster`. Auth via `GITHUB_TOKEN` (no additional secrets).
- **Pi 5 SSH** — requires `PI_HOST`, `PI_USERNAME`, `PI_SSH_KEY`, `PI_DEPLOY_PATH` GitHub secrets.
- **MinVer** — reads git tags; version calculated in GHA, overridden via `MinVerVersionOverride` in `dotnet publish`.
- **coverlet** — XPlat Code Coverage collector; results merged by ReportGenerator.

---

## API Contract *(Rory)* — N/A

No API changes. Infrastructure/workflow spec only.

---

## UI Specification *(Clara)* — N/A

No UI changes.

---

## NLP / AI Behaviour *(Missy)* — N/A

No Ollama integration.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** These scenarios are workflow integration tests, verified by inspecting actual GitHub Actions run results.
> They cannot be unit-tested locally. Danny verifies them on the first real runs after River delivers the workflows.

### Happy path

1. **Given** a PR is opened against `main`  
   **When** CI workflow runs  
   **Then** all jobs complete green, a sticky coverage comment appears on the PR, and test results are visible in the Checks tab

2. **Given** all tests pass and coverage is ≥ 80% line / 90% branch  
   **When** CI runs on a PR  
   **Then** the coverage enforcement step exits 0 and the PR check is green

3. **Given** a git tag `v1.0.0` is pushed  
   **When** `docker-build-publish.yml` runs  
   **Then** GHCR contains a multi-arch manifest for `linux/amd64` and `linux/arm64` tagged `1.0.0`, `1.0`, `1`, the commit SHA, and `latest`

4. **Given** a git tag `v1.0.0` is pushed  
   **When** `release.yml` runs  
   **Then** a GitHub Release exists at `v1.0.0` with a git-cliff-generated changelog body, marked as full release (not pre-release)

5. **Given** a git tag `v1.0.0-beta.1` is pushed  
   **When** `release.yml` runs  
   **Then** the GitHub Release is marked as pre-release

6. **Given** `docker-merge` job succeeds on a tag push  
   **When** `deploy-pi` job runs  
   **Then** the Pi 5 is running the new container version (verified via health endpoint response)

### Edge cases

1. **Given** two PRs push to their branches simultaneously  
   **When** CI runs for both  
   **Then** `concurrency` group ensures each branch has at most one in-progress run; a newer push cancels a stale one on the same branch

2. **Given** a `workflow_dispatch` is triggered on `docker-build-publish.yml`  
   **When** the workflow runs  
   **Then** the image is tagged `preview` and the commit SHA; `latest` tag is NOT applied

3. **Given** the NuGet cache key matches a previous run  
   **When** CI runs  
   **Then** the restore step uses the cache and skips network downloads

### Error / failure cases

1. **Given** test coverage drops below the 80% line threshold  
   **When** CI runs  
   **Then** the `irongut/CodeCoverageSummary` step fails the workflow; no Docker image is produced

2. **Given** `dotnet build` fails  
   **When** `docker-build-publish.yml` runs  
   **Then** the `docker-build` matrix job never starts (`needs: build-and-test` gate)

3. **Given** the Pi 5 is unreachable  
   **When** `deploy-pi` SSH step runs  
   **Then** the step fails with a clear SSH error; the GHCR image is still published (deploy failure does not roll back the image)

---

## Acceptance Criteria

### Functional
- [ ] `.github/workflows/ci.yml` exists and triggers on PR + push to `main`
- [ ] `.github/workflows/docker-build-publish.yml` exists and triggers on `v*` tags + `workflow_dispatch`
- [ ] `.github/workflows/release.yml` exists and triggers on `v*` tags
- [ ] `cliff.toml` exists with conventional-commits configuration
- [ ] `coverlet.runsettings` exists with exclusions for generated code, EF migrations, and `Program.cs`
- [ ] `Dockerfile` builds successfully from source (multi-stage, no test projects included)
- [ ] `Dockerfile.prebuilt` uses `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` as runtime base
- [ ] `docker-compose.pi.yml` present with service pulling from `ghcr.io/becauseimclever/dungeonmaster`
- [ ] CI workflow runs green on the first PR after solution scaffold (spec #1) is merged
- [ ] Docker images published to GHCR with correct multi-arch manifest on `v*` tag push
- [ ] GitHub Release created with changelog on `v*` tag push
- [ ] Pi 5 deploy step defined; required secrets documented in `DEPLOY-QUICKSTART.md` (or equivalent)

### Non-functional
- [ ] All workflows use `concurrency` groups to cancel stale in-progress runs
- [ ] NuGet packages cached across runs (cache key includes `*.csproj` and `Directory.Build.props`)
- [ ] Docker layer cache uses GHA cache scoped per platform (`linux/amd64`, `linux/arm64`)
- [ ] `E2E`, `Performance`, and `ExternalDependency` test categories excluded from CI run
- [ ] `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false` set in `Dockerfile` runtime stage
- [ ] No hardcoded image names, version strings, or registry URLs in workflow files (use `env:` or `github.repository_owner`)

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Review test scenarios; confirm workflow verification approach | Spec approved |
| River | Write `cliff.toml` and `coverlet.runsettings` (copy + adapt from BudgetExperiment) | Spec approved |
| River | Write `.editorconfig` (copy + adapt from BudgetExperiment) | Spec approved |
| River | Write `Dockerfile` and `Dockerfile.prebuilt` (adapt BudgetExperiment; entry point `DungeonMaster.Api.dll`) | Spec #1 complete |
| River | Write `.dockerignore` | Dockerfile done |
| River | Write `.github/workflows/ci.yml` (adapt BudgetExperiment `ci.yml` for DungeonMaster solution) | Spec #1 complete |
| River | Write `.github/workflows/docker-build-publish.yml` (adapt BudgetExperiment; add `deploy-pi` job) | Dockerfile done |
| River | Write `.github/workflows/release.yml` (identical pattern to BudgetExperiment) | — |
| River | Write `docker-compose.pi.yml` | Dockerfile done |
| Danny | Open a test PR; verify CI runs green, coverage comment appears, test results in Checks | All River tasks done |
| Danny | Push a `v0.1.0-alpha.1` tag; verify Docker images in GHCR and pre-release created | CI green |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] CI workflow runs green on first PR after spec #1 merge
- [ ] Multi-arch Docker manifest verified in GHCR (`docker buildx imagetools inspect`)
- [ ] GitHub Release created on tag push with git-cliff changelog body
- [ ] Pi 5 deploy step functional (or blocked with clear documentation if SSH secrets are not yet configured)
- [ ] Coverage threshold enforced: CI fails if below 80% line / 90% branch
- [ ] No hardcoded values in any workflow file
- [ ] GitHub issue [#2](https://github.com/becauseimclever/DungeonMaster/issues/2) closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables

| Variable | Description | Example value |
|---|---|---|
| `PI_HOST` | Pi 5 IP or hostname (GitHub secret) | `192.168.1.100` |
| `PI_USERNAME` | SSH username on Pi 5 (GitHub secret) | `pi` |
| `PI_SSH_KEY` | Private SSH key for Pi 5 access (GitHub secret) | `-----BEGIN OPENSSH PRIVATE KEY-----...` |
| `PI_DEPLOY_PATH` | Path on Pi 5 where docker-compose files live (GitHub secret) | `/home/pi/dungeonmaster` |
| `ASPNETCORE_ENVIRONMENT` | Set in `docker-compose.pi.yml` | `Production` |
| `ConnectionStrings__AppDb` | PostgreSQL connection string (Pi 5 secret, not GitHub) | `Host=localhost;Database=dungeonmaster;...` |

### Docker / Compose changes
- `Dockerfile` — multi-stage build-from-source; copies `Directory.Build.props`, `stylecop.json`, then project files for layer-cached restore, then full source; `dotnet publish` with `MinVerVersionOverride`; runtime base is `aspnet:10.0-noble-chiseled-extra`
- `Dockerfile.prebuilt` — single stage; `COPY --from` is not used; receives pre-built `./publish` artifact from GHA upload; entry point `DungeonMaster.Api.dll`
- `docker-compose.pi.yml` — pulls `ghcr.io/becauseimclever/dungeonmaster:latest`; maps port 8080; environment block for connection strings; postgres service with named volume for data persistence

### Migration strategy
N/A for this spec. EF Core `MigrateAsync` is called in `Program.cs` on startup, so schema changes are applied automatically when the container starts on Pi 5. Full migration strategy is defined in the Infrastructure spec.
