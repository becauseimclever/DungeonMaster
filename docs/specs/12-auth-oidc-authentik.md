# Feature Spec: Authentication & Authorization (OIDC / Authentik)

> **Filename convention:** `{issue-number}-{feature-slug}.md` (e.g., `12-auth-oidc-authentik.md`)

| Field | Value |
|---|---|
| **Feature** | Authentication & Authorization (OIDC / Authentik) |
| **Issue** | [#12](https://github.com/becauseimclever/DungeonMaster/issues/12) |
| **Status** | Draft |
| **Author** | The Doctor |
| **Date** | 2026-04-06 |

---

## Overview

### What it does
Secures all API endpoints with JWT Bearer token validation and wires up Blazor WASM with an OIDC sign-in/sign-out flow — both backed by a self-hosted **Authentik** instance. Defines three application roles (`dungeon-master`, `player`, `admin`) and the authorization policies that enforce them.

### Why it's needed
Every implementation spec (#3–#9) exposes API endpoints that the audit (spec #10) flagged as having **no authentication**. Without this spec the entire API surface is open. The Blazor management UI also has no identity context, making role-based UI gating impossible. This spec is a gate for all feature implementation work.

### Out of scope
- Discord Bot authentication — the bot uses its own Discord token; no OIDC or JWT is involved (Discord.Net handles this natively)
- User management UI inside DungeonMaster — users and roles are managed in the Authentik admin console
- Refresh token storage or rotation — the Blazor WASM OIDC library handles silent token refresh automatically
- API-to-API service accounts — no machine-to-machine flow required at this stage
- Multi-tenant support

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — JWT Bearer middleware, authorization policies, CORS, `AddAppAuthentication` / `AddAppAuthorization` extension methods in `Program.cs`
- [x] `DungeonMaster.Web` — OIDC client configuration, `LoginDisplay` component, `AuthorizeView` gates, `[Authorize]` on pages
- [ ] `DungeonMaster.Bot` — not touched; Discord.Net handles bot authentication independently
- [ ] `DungeonMaster.Core` — not touched; no auth types in domain
- [ ] `DungeonMaster.Infrastructure` — not touched
- [ ] `DungeonMaster.Shared` — role name constants may be added here as `public static class AppRoles`

### Architecture decisions

#### OIDC via Authentik (self-hosted)
Authentik is deployed as a Docker service alongside the application. The OIDC discovery document (`/.well-known/openid-configuration`) auto-configures issuer, JWKS endpoint, and supported scopes — no hardcoded certificate thumbprints or endpoint URLs beyond the base authority URL.

#### JWT Bearer for API (not cookie-based)
The API is stateless REST. Cookies would require same-site / CORS wrangling and add complexity. JWT Bearer is the correct choice for a REST API consumed by Blazor WASM and (future) mobile / external clients. Tokens are short-lived; the Blazor WASM OIDC library handles silent renewal.

#### Blazor WASM OIDC (redirect flow)
Standard `Microsoft.AspNetCore.Components.WebAssembly.Authentication` library. Redirect to Authentik → user authenticates → redirect back to Blazor app with authorization code → library exchanges for tokens → tokens stored in browser session storage (library default). No custom token storage.

#### Roles extracted from `roles` claim array
Authentik places group memberships in a `roles` claim as a JSON array. ASP.NET Core's JWT handler maps array claims to multiple `ClaimsIdentity` role claims automatically when the token role claim type is mapped to `ClaimTypes.Role`. This must be configured explicitly in `AddAuthentication`.

#### CORS: explicit origin only
`BLAZOR_ORIGIN` env var defines the single allowed origin for the Blazor WASM app. No wildcard origins — ever. The Discord bot makes no cross-origin calls to the API.

#### Clock skew
JWT lifetime validation allows a 5-minute clock skew. This tolerates minor clock drift between the Pi 5 host and Authentik container without creating security holes.

### New interfaces in `DungeonMaster.Core`
None — authentication is an infrastructure/API concern. Core domain entities do not carry user identity.

### Data flow

```
Blazor WASM                                       Authentik (Docker)
  → User clicks Login                               ← OIDC redirect
  → Authentik login page                            → auth code
  → Blazor WASM exchanges code for tokens           ← id_token + access_token

Blazor WASM → HTTP request with Bearer token
  → DungeonMaster.Api JwtBearerMiddleware
      → validates against Authentik JWKS endpoint
      → extracts roles from `roles` claim array
      → maps to ClaimTypes.Role
    → AuthorizationMiddleware checks policy
      → 401 if no/invalid token
      → 403 if wrong role
    → Controller action
```

### Integration points with existing systems
- **Authentik** (Docker Compose, spec #2 / River): new service added to `docker-compose.pi.yml`
- **DungeonMaster.Api** `Program.cs`: `UseAuthentication()` + `UseAuthorization()` middleware must appear in correct pipeline order (after routing, before endpoints)
- **Spec #3 (UI Shell)**: `LoginDisplay` component integrates with `AuthenticationStateProvider`; theme dropdown (spec #3) must remain accessible without authentication

---

## API Contract *(Rory)*

### Endpoint protection policy

All API endpoints are protected by `[Authorize]` applied globally via `AddAuthorization` default policy. Endpoints that must be public are decorated with `[AllowAnonymous]`. There are **no unprotected endpoints by default**.

### Authorization policies

```csharp
// In DungeonMaster.Api
options.AddPolicy("RequireDungeonMaster", policy =>
    policy.RequireRole(AppRoles.DungeonMaster));

options.AddPolicy("RequirePlayer", policy =>
    policy.RequireRole(AppRoles.Player, AppRoles.DungeonMaster));

options.AddPolicy("RequireAdmin", policy =>
    policy.RequireRole(AppRoles.Admin));
```

```csharp
// In DungeonMaster.Shared
public static class AppRoles
{
    public const string DungeonMaster = "dungeon-master";
    public const string Player = "player";
    public const string Admin = "admin";
}
```

### Service interface signatures

```csharp
// In DungeonMaster.Api — authentication/authorization extension methods

public static class AuthenticationServiceExtensions
{
    public static IServiceCollection AddAppAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Reads AUTHENTIK_AUTHORITY and AUTHENTIK_AUDIENCE from configuration
        // Configures JwtBearer with OIDC discovery
        // Maps roles claim to ClaimTypes.Role
        // Clock skew: 5 minutes
        // Validates: audience, issuer, lifetime, signing key (from JWKS)
    }

    public static IServiceCollection AddAppAuthorization(
        this IServiceCollection services)
    {
        // Registers RequireDungeonMaster, RequirePlayer, RequireAdmin policies
        // Sets global default policy to require authenticated user
    }

    public static IServiceCollection AddAppCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Reads BLAZOR_ORIGIN; adds named CORS policy "BlazorOrigin"
        // No wildcard origins
    }
}
```

### New environment variables (API)

| Variable | Description | Example |
|---|---|---|
| `AUTHENTIK_AUTHORITY` | Authentik base URL (OIDC authority) | `https://auth.dungeonmaster.local` |
| `AUTHENTIK_AUDIENCE` | Expected JWT audience claim | `dungeonmaster-api` |
| `BLAZOR_ORIGIN` | Allowed CORS origin for Blazor WASM | `https://app.dungeonmaster.local` |

---

## UI Specification *(Clara)*

### Page / component breakdown
- `LoginDisplay` — top-right corner of app shell (spec #3 title bar); shows login button or user name + logout button
- `Authentication/Login` page — Blazor WASM redirect handler (`authentication/login`)
- `Authentication/Logout` page — redirect handler (`authentication/logout`)
- `Authentication/LoginCallback` page — OIDC callback handler (`authentication/login-callback`)
- `Authentication/LogoutCallback` page — OIDC logout callback

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `LoginDisplay` | `LoginDisplay.razor` / `.razor.cs` | Shows auth state: login button or username + logout. Placed in title bar. |
| `LoginPage` | `Pages/Authentication/Login.razor` / `.razor.cs` | Initiates OIDC redirect to Authentik |
| `LogoutPage` | `Pages/Authentication/Logout.razor` / `.razor.cs` | Initiates OIDC logout redirect |
| `LoginCallbackPage` | `Pages/Authentication/LoginCallback.razor` / `.razor.cs` | Handles OIDC authorization code return |
| `LogoutCallbackPage` | `Pages/Authentication/LogoutCallback.razor` / `.razor.cs` | Handles post-logout redirect |

All components follow the mandatory `.razor` + `.razor.cs` code-behind pattern. No C# logic in `.razor` files.

### Theme / styling requirements
- `LoginDisplay` button and username text use `var(--color-text-primary)` and `var(--color-surface-raised)`
- Login/logout buttons use `var(--color-interactive)` for background and `var(--color-interactive-text)` for label
- Auth callback pages display a themed loading spinner using `var(--color-primary)` — reuse existing spinner component if available from spec #3
- **Theme dropdown from spec #3 MUST remain accessible when unauthenticated** — do not wrap it in `<AuthorizeView>`

### User interaction flow
1. User opens the Blazor management app — title bar shows **Login** button
2. User clicks **Login** → browser redirects to Authentik login page
3. User authenticates in Authentik → browser redirects back to `/authentication/login-callback`
4. OIDC library exchanges authorization code for tokens → user is authenticated
5. Title bar now shows username (from `name` claim) and a **Logout** button
6. User clicks **Logout** → OIDC end-session request sent to Authentik → tokens cleared → redirect to `/authentication/logout-callback`
7. Title bar returns to showing **Login** button

---

## NLP / AI Behaviour *(Missy)*

> Not applicable.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** an unauthenticated HTTP request  
   **When** the request is sent to any API endpoint (e.g., `GET /api/worlds`)  
   **Then** the response status is `401 Unauthorized`

2. **Given** a valid JWT with `dungeon-master` role, signed by the configured JWKS key  
   **When** the request is sent to a `RequireDungeonMaster` endpoint  
   **Then** the response status is `200 OK`

3. **Given** a valid JWT with `player` role  
   **When** the request is sent to a `RequirePlayer` endpoint  
   **Then** the response status is `200 OK`

4. **Given** a valid JWT with `dungeon-master` role  
   **When** the request is sent to a `RequirePlayer` endpoint  
   **Then** the response status is `200 OK` (dungeon-master satisfies player policy)

5. **Given** a Blazor WASM `AuthorizeView` with `Roles="dungeon-master"` and an authenticated user with `dungeon-master` role  
   **When** the component renders  
   **Then** the `Authorized` content is shown and `NotAuthorized` content is hidden (bUnit test with mocked auth state)

6. **Given** an unauthenticated Blazor state  
   **When** `LoginDisplay` renders  
   **Then** the Login button is visible and no username is shown

7. **Given** an authenticated Blazor state with username `"Fortinbra"`  
   **When** `LoginDisplay` renders  
   **Then** the username `"Fortinbra"` is displayed and the Logout button is visible

### Edge cases

1. **Given** a JWT with `player` role  
   **When** the request is sent to a `RequireDungeonMaster` endpoint  
   **Then** the response status is `403 Forbidden`

2. **Given** a JWT with `admin` role only  
   **When** the request is sent to a `RequireDungeonMaster` endpoint  
   **Then** the response status is `403 Forbidden` (admin ≠ dungeon-master)

3. **Given** a valid JWT whose `exp` claim is in the past  
   **When** the request is sent to any protected endpoint  
   **Then** the response status is `401 Unauthorized`

4. **Given** a JWT signed with a different private key (not the Authentik JWKS key)  
   **When** the request is sent to any protected endpoint  
   **Then** the response status is `401 Unauthorized`

5. **Given** a JWT with an incorrect `aud` claim  
   **When** the request is sent to any protected endpoint  
   **Then** the response status is `401 Unauthorized`

### Error / failure cases

1. **Given** `AUTHENTIK_AUTHORITY` is not configured  
   **When** the API starts  
   **Then** an `InvalidOperationException` is thrown at startup (fail fast; never serve unauthenticated)

2. **Given** a CORS preflight request from an origin other than `BLAZOR_ORIGIN`  
   **When** the request reaches the API  
   **Then** the response does NOT include `Access-Control-Allow-Origin` for that origin

3. **Given** a CORS preflight request from `BLAZOR_ORIGIN`  
   **When** the request reaches the API  
   **Then** the response includes `Access-Control-Allow-Origin: <BLAZOR_ORIGIN>`

---

## Acceptance Criteria

### Functional
- [ ] All API endpoints return `401` without a valid Bearer token
- [ ] `RequireDungeonMaster` endpoints return `403` when called with a `player`-only JWT
- [ ] `RequirePlayer` endpoints accept both `player` and `dungeon-master` JWTs
- [ ] Blazor WASM can complete the full OIDC sign-in redirect flow with Authentik in a running environment
- [ ] `LoginDisplay` shows correct state for authenticated and unauthenticated users
- [ ] Theme dropdown in the app shell is accessible without authentication (no `AuthorizeView` wrapper)
- [ ] No hardcoded secrets, client secrets, or Authentik URLs in source code

### Non-functional
- [ ] Security: JWT validation enforces audience + issuer + lifetime + signature (clock skew ≤ 5 min)
- [ ] Security: CORS allows only `BLAZOR_ORIGIN`; no wildcard origins
- [ ] Security: `AUTHENTIK_AUTHORITY` and `AUTHENTIK_AUDIENCE` sourced exclusively from environment/config
- [ ] Accessibility: Login/logout buttons are keyboard-focusable and have ARIA labels

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios (WebApplicationFactory + bUnit) | Spec approved |
| Rory | Implement JWT Bearer middleware, CORS, authorization policies, `AddAppAuthentication` / `AddAppAuthorization` / `AddAppCors` | Danny's tests |
| Clara | Implement `LoginDisplay` component + authentication callback pages in Blazor WASM | Rory's API auth |
| River | Add Authentik service to `docker-compose.pi.yml`; document `AUTHENTIK_AUTHORITY`, `AUTHENTIK_AUDIENCE`, `BLAZOR_ORIGIN` env vars | Rory + Clara |
| Danny | Confirm all tests pass | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] No hardcoded values — all Authentik config via environment variables
- [ ] SOLID principles respected — auth configuration in dedicated extension methods, not inline in `Program.cs`
- [ ] Blazor components use code-behind pattern (`.razor` + `.razor.cs`)
- [ ] CSS uses custom properties only (`var(--...)`)
- [ ] GitHub issue closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
| Variable | Description | Example value |
|---|---|---|
| `AUTHENTIK_AUTHORITY` | Authentik OIDC authority URL | `https://auth.dungeonmaster.local` |
| `AUTHENTIK_AUDIENCE` | JWT audience claim for DungeonMaster API | `dungeonmaster-api` |
| `BLAZOR_ORIGIN` | Allowed CORS origin for Blazor WASM app | `https://app.dungeonmaster.local` |

### Docker / Compose changes
- Add `authentik-server` and `authentik-worker` services to `docker-compose.pi.yml` (reference Authentik's official Compose snippet)
- Add `authentik-postgresql` and `authentik-redis` services (Authentik dependencies)
- `api` service: inject `AUTHENTIK_AUTHORITY`, `AUTHENTIK_AUDIENCE`, `BLAZOR_ORIGIN` via environment block
- `web` service: inject `AUTHENTIK_AUTHORITY` and `AUTHENTIK_AUDIENCE` into `wwwroot/appsettings.json` at container start (or via environment-specific `appsettings.Production.json`)

### Migration strategy
> Not applicable — no schema changes in this spec.

### First-time Authentik setup (operator steps)
1. Start Authentik, navigate to admin console
2. Create an **OAuth2/OpenID Provider** with:
   - Client type: Confidential (for API back-channel) or Public (for Blazor WASM SPA)
   - Redirect URIs: `<BLAZOR_ORIGIN>/authentication/login-callback`
   - Post-logout redirect: `<BLAZOR_ORIGIN>/authentication/logout-callback`
   - Scopes: `openid profile email roles`
3. Create an **Application** bound to the provider; note the `Client ID` and `Client Secret`
4. Create user **Groups** named `dungeon-master`, `player`, `admin`
5. Configure a **Property Mapping** that maps group names to the `roles` JWT claim as an array
6. Store `Client ID` / `Client Secret` in environment — never in source
