### Clara: Spec #12 Blazor WASM Auth — Implementation Decisions

**Date:** 2026-04-06  
**Status:** Complete (Blazor side); Rory CORS pending  
**Commit:** bd5384f

#### Context
Completed Blazor WASM authentication pages for spec #12 (Authentication & Authorization OIDC / Authentik). Danny verified spec and identified Blazor auth pages as missing. Implemented full OIDC flow integration.

#### Key Decisions

**1. Authentication.razor exception to code-behind rule**
- `Pages/Authentication.razor` uses `@code{}` block with single `[Parameter]`
- **Rationale:** This is the standard WASM auth pattern; it's a thin wrapper around `RemoteAuthenticatorView`, not a component with logic
- **Exception justified:** Spec explicitly allows this pattern; no testable logic to extract

**2. LoginDisplay uses AuthenticationStateProvider directly (not AuthorizeView)**
- Retained Clara's original pattern from Wave 3 (spec #3 implementation)
- **Rationale:** Better testability — bUnit can mock `AuthenticationStateProvider` independently of framework auth wiring
- Clara's history (Wave 3) explicitly noted this design choice for test isolation
- All Danny's tests pass with this approach

**3. OIDC redirect URIs use relative paths**
- `appsettings.json` specifies `authentication/login-callback` and `authentication/logout-callback` (relative)
- **Rationale:** Blazor WASM OIDC library resolves these relative to the app origin; no hardcoded base URL needed
- Matches spec requirement for `Authentication/{action}` route pattern

**4. AppRoles reused from DungeonMaster.Shared**
- Authorization policies reference `AppRoles.DungeonMaster`, `AppRoles.Player`, `AppRoles.Admin`
- Added Shared project reference to Web project
- **Rationale:** Single source of truth for role names; shared between API (Rory) and Web (Clara)

**5. NavigateToLogout replaces obsolete SignOutSessionStateManager**
- Used `NavigationManager.NavigateToLogout()` extension method
- **Rationale:** `SignOutSessionStateManager` is marked obsolete in .NET 10; new extension method is the recommended approach

**6. IDisposable implementation on LoginDisplay**
- Subscribes to `AuthenticationStateProvider.AuthenticationStateChanged` event
- Unsubscribes in `Dispose()` to prevent memory leaks
- **Rationale:** Component lifecycle best practice; event handlers must be cleaned up

#### Implementation Summary

**Files Created:**
- `Pages/Authentication.razor` — OIDC redirect handler (login, logout, callbacks)
- `wwwroot/appsettings.json` — OIDC configuration (Authority, ClientId, Scopes, Redirect URIs)

**Files Modified:**
- `Program.cs` — Added `AddOidcAuthentication()` and `AddAuthorizationCore()` with policies
- `App.razor` — Wrapped `<Router>` in `<CascadingAuthenticationState>`
- `LoginDisplay.razor` / `.razor.cs` — Enhanced with OIDC navigation methods (BeginLogin, BeginLogout)
- `DungeonMaster.Web.csproj` — Added `Microsoft.AspNetCore.Components.WebAssembly.Authentication` package and Shared project reference

#### Test Results
✅ All 5 auth tests in `DungeonMaster.Web.Tests/Auth/LoginDisplayTests.cs` passing:
- LoginDisplay_WhenUnauthenticated_ShowsLoginButton
- LoginDisplay_WhenUnauthenticated_DoesNotShowUserName
- LoginDisplay_WhenAuthenticated_ShowsUserNameAndLogoutButton
- LoginDisplay_WhenAuthenticated_ShowsCorrectUserName
- ThemeSelectorTests.Render_Always_AccessibleWithoutAuthentication

#### Handoff to Rory
CORS extension (`AddAppCors`) is Rory's responsibility per spec #12 division of labor.  
See: `.squad/decisions/inbox/rory-needs-cors.md`

**Required:**
- `AddAppCors(IServiceCollection, IConfiguration)` extension method
- Reads `BLAZOR_ORIGIN` env var (default: `http://localhost:5173`)
- Configures CORS policy "BlazorOrigin" allowing only that origin
- Register in `Program.cs`: `services.AddAppCors(configuration)` + `app.UseCors("BlazorOrigin")`
- Danny's CORS tests must pass

#### Configuration Notes

**appsettings.json OIDC section:**
```json
{
  "Oidc": {
    "Authority": "",  // Set via environment/deployment (Authentik URL)
    "ClientId": "dungeonmaster-blazor",
    "DefaultScopes": ["openid", "profile", "email", "roles"],
    "PostLogoutRedirectUri": "authentication/logout-callback",
    "RedirectUri": "authentication/login-callback"
  }
}
```

**Authority** must be set at deployment time (empty string is placeholder for River's deployment config).

#### Future Work
- River: Deploy Authentik service, configure `Authority` in production appsettings
- River: Set `BLAZOR_ORIGIN` env var for API CORS policy
- Rory: Complete CORS extension for API
- The Doctor: Verify spec #12 acceptance criteria once Rory completes API side

#### Spec Compliance
- ✅ Blazor authentication pages complete (Login, Logout, LoginCallback, LogoutCallback)
- ✅ OIDC wiring in `Program.cs` with authorization policies
- ✅ `CascadingAuthenticationState` wraps app
- ✅ Theme selector accessible without authentication (spec requirement)
- ✅ All Blazor components use code-behind pattern (Authentication.razor exception documented)
- ✅ CSS uses custom properties (dm-login__* classes already defined in Wave 3)
- ⏳ CORS extension pending (Rory)
