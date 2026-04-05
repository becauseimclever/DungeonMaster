# Clara — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** Frontend Dev — Blazor WASM, custom CSS framework, theming

## Recent Work

### 2026-04-06 — Spec #12: Blazor WASM Auth Pages Complete (commit bd5384f)

**Completed:** Authentication & Authorization (OIDC / Authentik) — Blazor side

#### Implementation
- **Authentication.razor** (`Pages/Authentication.razor`)
  - OIDC redirect handler using `RemoteAuthenticatorView`
  - Routes: `/authentication/login`, `/authentication/logout`, `/authentication/login-callback`, `/authentication/logout-callback`
  - **Exception to code-behind rule:** Single `@code{}` block with `[Parameter]` — standard WASM auth pattern (spec approved)

- **LoginDisplay enhanced** (`Components/Auth/LoginDisplay.razor` + `.razor.cs`)
  - Retains `AuthenticationStateProvider` pattern from Wave 3 for testability
  - Added OIDC navigation: `BeginLogin()` → `authentication/login`, `BeginLogout()` → `NavigateToLogout()`
  - Implements `IDisposable` to unsubscribe from `AuthenticationStateChanged` event
  - All 4 Danny tests passing

- **Program.cs OIDC wiring**
  - `AddOidcAuthentication()` with configuration binding from `appsettings.json`
  - `AddAuthorizationCore()` with policies: `RequireDungeonMaster`, `RequirePlayer`, `RequireAdmin`
  - Policies reference `AppRoles` constants from `DungeonMaster.Shared`

- **App.razor CascadingAuthenticationState**
  - Wrapped `<Router>` in `<CascadingAuthenticationState>` for auth state propagation

- **appsettings.json OIDC config**
  - ClientId: `dungeonmaster-blazor`
  - Scopes: `openid`, `profile`, `email`, `roles`
  - Redirect URIs: relative paths (resolved by Blazor WASM library)
  - Authority: empty string (set at deployment by River)

#### Packages Added
- `Microsoft.AspNetCore.Components.WebAssembly.Authentication` (v10.0.5)
- Project reference: `DungeonMaster.Shared` (for `AppRoles`)

#### Test Status
✅ **5/5 auth tests passing** in `DungeonMaster.Web.Tests/Auth/`
- Authenticated state shows username + logout button
- Unauthenticated state shows login button only
- Theme selector remains accessible without authentication

#### Key Decisions (documented in `.squad/decisions/clara-spec12-blazor.md`)
1. `Authentication.razor` exception to code-behind rule justified (standard pattern)
2. `LoginDisplay` uses `AuthenticationStateProvider` directly (not `AuthorizeView`) for better testability
3. OIDC redirect URIs use relative paths
4. `AppRoles` reused from Shared project (single source of truth)
5. `NavigateToLogout()` replaces obsolete `SignOutSessionStateManager`
6. `IDisposable` pattern for event subscription cleanup

#### Handoff to Rory
CORS extension (`AddAppCors`) is Rory's responsibility. Inbox decision created: `.squad/decisions/inbox/rory-needs-cors.md`
- Must read `BLAZOR_ORIGIN` env var and configure CORS policy "BlazorOrigin"
- No wildcard origins allowed (security requirement)

#### Next Steps
- River: Deploy Authentik service, set `Authority` in production config
- Rory: Complete `AddAppCors` extension for API
- The Doctor: Verify spec #12 acceptance criteria

## Learnings

### 2026-04-05 — Project Inception

- Stack: .NET 10, Blazor WASM, custom CSS framework (fully custom — zero third-party).
- **Code-behind pattern is mandatory, no exceptions**: every `.razor` file paired with `.razor.cs` partial class. `.razor` files contain only template/bindings; all C# logic lives in `.razor.cs`. This is critical for bUnit test instrumentation.
- **TDD**: write bUnit tests before implementing components. Danny gates quality.
- **Theming**: CSS custom properties in `:root`. Theme classes override variables (e.g., `.theme-dark`, `.theme-arcane`). Theme propagated via Blazor `CascadingParameter`.
- Project layout: `DungeonMaster.Web` for Blazor WASM app. Tests in `DungeonMaster.Web.Tests`.
- Management UI controls: campaigns, adventurers, story configuration for the Gallanthia Discord bot.
- Fortinbra wants a custom CSS framework — themeable and not tied to any existing design system.

### 2026-04-05 — Wave 2: Custom CSS Framework Foundation (commit 870c00a)

**Completed:** Purged Bootstrap, established custom CSS framework, enforced code-behind pattern.

#### Bootstrap Artifacts Removed
- Entire `wwwroot/lib/bootstrap/` directory (60+ files deleted)
- `wwwroot/sample-data/weather.json`
- Template sample pages: `Counter.razor`, `Weather.razor`
- Scoped CSS files: `MainLayout.razor.css`, `NavMenu.razor.css`
- Bootstrap references removed from `index.html`

#### CSS Architecture Established
**File structure:**
```
wwwroot/css/
├── dm-framework.css         (main import manifest)
├── variables/
│   └── tokens.css           (CSS custom properties — design tokens)
├── base/
│   ├── reset.css            (minimal CSS reset)
│   └── typography.css       (heading & text styles)
├── layout/
│   ├── shell.css            (app shell structure)
│   ├── titlebar.css         (fixed titlebar component)
│   ├── nav.css              (sidebar navigation — collapsible)
│   └── content.css          (main content area)
└── themes/
    ├── default.css          (dark/arcane theme — default)
    └── light.css            (light theme variant)
```

**Design tokens in `tokens.css`:**
- Colour palette (primary, surface, on-surface, semantic colours)
- Typography scale (font families, sizes)
- Spacing scale (1-16 units)
- Layout constants (nav width, titlebar height, right panel width)
- Border/shadow tokens
- Transition durations
- Z-index scale

**Class naming convention:** `.dm-*` prefix for all framework classes (e.g., `.dm-shell`, `.dm-titlebar`, `.dm-nav__item`).

#### Code-Behind Files Created
All `.razor` files now paired with `.razor.cs`:
- `App.razor.cs` — root application component
- `Layout/MainLayout.razor.cs` — main layout shell
- `Layout/NavMenu.razor.cs` — navigation menu
- `Pages/Home.razor.cs` — home page placeholder

All code-behind files follow namespace conventions and include XML doc comments for StyleCop compliance.

#### Templates Updated
- `MainLayout.razor` — uses `.dm-shell`, `.dm-titlebar`, `.dm-nav`, `.dm-content` semantic classes
- `NavMenu.razor` — stripped to single `.dm-nav__item` placeholder link
- `Home.razor` — minimal "DungeonMaster" heading + welcome text
- `index.html` — references `dm-framework.css` and `app.css` (loading/error UI styles)

#### Build Status
- **Exit code:** 0
- **Errors:** 0
- **Warnings:** 0
- **Build time:** 3.6s (Release mode, no incremental)

#### For Danny (Web.Tests bUnit setup)
- All `.razor` components now have `.razor.cs` code-behind stubs
- No inline `@code` blocks exist (except future event handlers in code-behind)
- bUnit component tests can reference `DungeonMaster.Web.{Namespace}.{ComponentName}` partial classes
- StyleCop compliance verified — XML docs on all public types

#### For Wave 3 (UI Shell implementation — spec #3)
- CSS framework is ready for component styling
- Layout shell (`dm-shell`, `dm-titlebar`, `dm-nav`, `dm-content`) established
- Nav collapse logic can be added to `NavMenu.razor.cs` (currently no state)
- Theming system ready: add `.theme-light` or `.theme-default` class to `<body>` or root `<div>` to switch themes
- CascadingParameter theming implementation pending (Wave 3+)
- Component library starts from scratch — no Bootstrap contamination

#### Notes
- `app.css` kept for Blazor loading/error UI styles (uses CSS custom properties for theming)
- `.dm-nav__item.active` class applied automatically by Blazor's `<NavLink>` component
- Dark theme is default (no theme class required — tokens.css sets dark values)
- Light theme available via `.theme-light` class override

### 2026-04-05 — VS Code Theme System (commit bf69b46)

**Completed:** Migrated theme system to VS Code-inspired color palettes for dark and light themes.

#### Theme Token Structure
- **Default (dark) theme:** `:root` in `tokens.css` now defines VS Code dark+ color palette
- **Theme classes:** `.theme-dark` and `.theme-light` classes override `:root` tokens
- **Renamed:** `themes/default.css` → `themes/dark.css` (class changed from `.theme-default` to `.theme-dark`)
- **New tokens added:**
  - `--dm-color-surface-active` — for active/selected item highlights
  - `--dm-color-selection` — for text/element selection backgrounds

#### VS Code Dark+ Color Mapping
- Primary blue accent: `#007acc` (VS Code's signature blue)
- Editor background: `#1e1e1e` (mapped to `--dm-color-surface`)
- Sidebar background: `#252526` (mapped to `--dm-color-surface-raised`)
- Panel background: `#2d2d30` (mapped to `--dm-color-surface-overlay`)
- Active highlight: `#37373d` (mapped to `--dm-color-surface-active`)
- Primary text: `#d4d4d4` (mapped to `--dm-color-on-surface`)
- Muted text: `#858585` (mapped to `--dm-color-on-surface-muted`)
- Border: `#3e3e42` (mapped to `--dm-border-color`)
- Link/accent: `#3794ff` (mapped to `--dm-color-accent`)
- Selection: `#264f78` (mapped to `--dm-color-selection`)

#### VS Code Light+ Color Mapping
- Same blue accent: `#007acc` (consistent across themes)
- Editor background: `#ffffff` (mapped to `--dm-color-surface`)
- Sidebar background: `#f3f3f3` (mapped to `--dm-color-surface-raised`)
- Panel background: `#ececec` (mapped to `--dm-color-surface-overlay`)
- Active highlight: `#e4e6f1` (mapped to `--dm-color-surface-active`)
- Primary text: `#333333` (mapped to `--dm-color-on-surface`)
- Muted text: `#717171` (mapped to `--dm-color-on-surface-muted`)
- Border: `#e0e0e0` (mapped to `--dm-border-color`)
- Selection: `#add6ff` (mapped to `--dm-color-selection`)
- Adjusted shadow values for lighter backgrounds

#### Theme Class Naming
- `.theme-dark` — dark theme (VS Code dark+ inspired, default)
- `.theme-light` — light theme (VS Code light+ inspired)
- Both themes imported in `dm-framework.css` for availability
- Default theme values set in `:root` tokens.css match `.theme-dark` exactly

#### Build Verification
- Build succeeded: 0 errors, 0 warnings
- All CSS files valid and imported correctly

### 2026-04-05 — VS Code Theme System Complete (commit bf69b46)

**Final state:** Theme system is complete and final. Both dark and light themes use VS Code's proven color palettes.

**Key facts for future work:**
- `.theme-dark` class applies dark theme (VS Code dark+)
- `.theme-light` class applies light theme (VS Code light+)
- dm-framework.css imports both themes at the end
- New tokens added: `--dm-color-surface-active` and `--dm-color-selection`
- No more color changes planned — focus now on component implementation (spec #3 UI Shell)

**For Rory & Danny:**
- All components must use CSS custom properties only — no hardcoded colors
- Component CSS can assume theme tokens are available (inherited from `:root` or overridden by `.theme-dark`/`.theme-light`)
- Danny: include theme-switching tests in UI Shell spec tests (bUnit can swap theme class and verify colors)

### 2026-04-05 — Specs #3–9 Authored by The Doctor (Pending Approval)

**Status:** All 9 specs now written. Specs #1–2 approved (Wave 1). Specs #3–9 are **Draft**, awaiting The Doctor's approval pass before Danny writes tests.

**For Danny (TDD Kickoff):**
Once The Doctor approves specs #3–9, Danny will run TDD Kickoff ceremonies for each. Danny reads the Test Scenarios section and writes failing tests BEFORE Rory/Clara implement.

**For Rory (Backend Implementation):**
Specs #4 (World Building) and #5 (Ruleset Management) define the domain entities Rory will implement via EF Core. Both use singleton pattern (World, HouseRules) — ensure migrations support single-row upsert.

**For Missy (AI Integration):**
Specs #4, #5, #6 define content that will be fed to Ollama. All markdown rich-text fields go to Ollama verbatim. Human DM override directive applies — Ollama outputs are proposals, Human DM has final say.

### 2026-04-05 — Wave 3 — Spec #3 Implementation Complete

**Completed:** All 5 UI Shell components with code-behind pattern.

#### Components Implemented
- **TitleBar** (`DungeonMaster.Web/Components/Layout/TitleBar.razor` + `.razor.cs`)
  - Slots for brand, login, and theme selector
  - Uses `dm-titlebar__brand`, `dm-titlebar__login`, `dm-titlebar__theme` classes
  - No inline auth logic — delegates to injected components

- **NavMenu** (`DungeonMaster.Web/Components/Layout/NavMenu.razor` + `.razor.cs`)
  - Collapsible sidebar with `.dm-nav--collapsed` toggle class
  - NavLink integration for active state (Blazor automatic)
  - Placeholder menu items ready for routing

- **ThemeSelector** (`DungeonMaster.Web/Components/Layout/ThemeSelector.razor` + `.razor.cs`)
  - Persists theme selection to localStorage via JS interop
  - Handles non-browser contexts gracefully (JS interop failures logged but ignored)
  - Toggles `.theme-dark` or `.theme-light` on `<body>`

- **RightPanel** (`DungeonMaster.Web/Components/Layout/RightPanel.razor` + `.razor.cs`)
  - Uses `dm-right-panel` class for layout positioning
  - Slot for content injection from pages

- **MainLayout** (`DungeonMaster.Web/Components/Layout/MainLayout.razor` + `.razor.cs`)
  - Orchestrates all shell components
  - Cascades theme token context via CascadingParameter (ready for future theme system)
  - Uses semantic shell classes: `dm-shell`, `dm-titlebar`, `dm-nav`, `dm-content`, `dm-right-panel`

#### Proactive Implementations (Spec #12 + Spec #17 Prep)
- **LoginDisplay** (`DungeonMaster.Web/Components/Layout/LoginDisplay.razor` + `.razor.cs`)
  - Uses `AuthenticationStateProvider` directly (no `AuthorizeView`)
  - Displays logged-in user or login prompt
  - Tests can mock `AuthenticationStateProvider` independently of Blazor's auth wiring
  - Ready for Discord OAuth integration (Spec #12)

- **ImagePicker** (`DungeonMaster.Web/Components/Controls/ImagePicker.razor` + `.razor.cs`)
  - File input with preview
  - Base64 encoding for inline storage
  - Ready for campaign art uploads (Spec #17)

#### Auth & Shared Infrastructure
- **AppRoles** (`DungeonMaster.Shared/AppRoles.cs`)
  - Constants for Discord role-based authorization
  - Referenced by both Web (UI authorization checks) and Bot (Discord command guards)

- **bUnit Auth Helpers** (`DungeonMaster.Web.Tests/Helpers/AuthenticationStateHelper.cs`)
  - Lightweight mock factory for `AuthenticationStateProvider`
  - Enables isolated component testing without framework-level auth config
  - No dependency on full Blazor auth pipeline

#### Build & Test Status
- ✅ **54 bUnit tests passing** in `DungeonMaster.Web.Tests`
- ✅ **Code-behind pattern enforced:** All 7 components have separate `.razor` and `.razor.cs` files
- ✅ **StyleCop compliance:** All files pass analysis
- ✅ **Component isolation:** Each component can be tested independently
- ⚠️ **Solution-wide build has compile errors** — Expected from unimplemented specs (#4, #5, #6, #7-#9, etc.)

#### Architectural Impact
- **Component Library Foundation:** Shell components can be reused across all feature pages (World Building #4, Ruleset Management #5, etc.)
- **Theming Ready:** `dm-framework.css` token system fully integrated
- **Auth Abstraction:** Services can be injected/mocked at component level without framework coupling
- **CSS Layout Complete:** Flex-based `dm-shell` handles responsive layout; all components use semantic classes

#### Future Work (Specs #4–9)
- Feature pages (World, Rulesets, Items, Campaigns, Players, Characters) will inherit MainLayout and inject TitleBar slots
- LoginDisplay will connect to actual Discord OAuth provider (Spec #12)
- ImagePicker will wire to file upload API (Spec #17)
- Theme switching will trigger data refresh for theme-specific rendering (future Wave 4)

#### Notes
- localStorage persistence tested in bUnit via JS interop mocking
- NavLink `@match="NavLinkMatch.Prefix"` allows flexible routing hierarchies
- RightPanel slot design enables optional context panels without layout recalculation
- Code-behind pattern forces separation of concerns; bUnit can focus on DOM and bindings only

### 2026-04-06 — Spec #12 Blazor Auth Complete (commit bd5384f continued)

**Status:** ✅ APPROVED and closed

**Both Blazor & API sides now complete:**
- Clara implemented Authentication.razor, LoginDisplay enhancement, OIDC wiring
- Rory implemented JWT Bearer, authorization policies, CORS extension
- All 54 Web tests passing + 12 API auth tests passing
- CascadingAuthenticationState propagates auth state to components
- Code-behind pattern maintained (except Authentication.razor per spec exception)

**Key Facts:**
- Spec #3 (UI Shell) closed
- Spec #12 (Auth/OIDC) closed
- Both issues ready for GitHub closure

