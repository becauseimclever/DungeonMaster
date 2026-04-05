# Feature Spec: UI Shell — Navigation, Title Bar, Themes, Panels

| Field | Value |
|---|---|
| **Feature** | UI Shell — Navigation, Title Bar, Themes, Panels |
| **Issue** | [#3](https://github.com/becauseimclever/DungeonMaster/issues/3) |
| **Status** | Approved |
| **Author** | Fortinbra |
| **Date** | 2025-01-21 |

---

## Overview

### What it does
Provides the core management UI chrome: collapsible left navigation panel, fixed title bar with branding and user controls, themeable design system via CSS custom properties, and an optional slide-in right panel for contextual advanced configuration.

### Why it's needed
All feature UIs need a consistent shell to wrap content pages. This establishes navigation, theme switching, authentication UI, and the layout framework that every subsequent UI feature will build upon. Without this, there is no management UI structure.

### Out of scope
- Content pages (Dashboard, World Building detail pages, etc.) — those are separate specs
- Authentication implementation (login/logout logic, JWT handling) — auth endpoints exist, this spec only consumes them
- User management or role-based access control
- Mobile-specific native app shell (this is WASM web, responsive only)
- Third-party CSS frameworks (explicitly prohibited)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — provides `/api/auth/me`, `/api/themes`, `/api/auth/preferences` endpoints
- [x] `DungeonMaster.Web` — all shell components, layouts, theme provider, CSS
- [ ] `DungeonMaster.Bot` — not touched
- [x] `DungeonMaster.Core` — `IUserPreferencesService`, `IThemeService` interfaces
- [x] `DungeonMaster.Infrastructure` — implements `UserPreferencesService`, `ThemeService`, stores preferences in Postgres
- [x] `DungeonMaster.Shared` — DTOs for `UserInfoDto`, `ThemeDto`, `UserPreferencesDto`

### New interfaces in `DungeonMaster.Core`
- `IThemeService` — loads available themes, validates theme selection
- `IUserPreferencesService` — reads and persists user preferences (theme, nav collapse state)

### Data flow

```
User clicks theme dropdown
  → TitleBar.razor.cs OnThemeChanged()
  → HttpClient PUT /api/auth/preferences { theme: "dark" }
  → Api PreferencesController
  → Core IUserPreferencesService.UpdateThemeAsync()
  → Infrastructure UserPreferencesService → Postgres
  → 200 OK
  → ThemeProvider.OnParametersSetAsync() detects change
  → CascadingParameter<Theme> propagates new Theme object
  → All components re-render with new CSS class on <body>
```

### Integration points with existing systems
- **Auth**: Assumes `GET /api/auth/me` returns authenticated user info. Auth implementation is a future spec — this spec expects the endpoint contract only.
- **LocalStorage**: Nav collapse state persists to browser localStorage via Blazor JSInterop.
- **CSS Custom Properties**: All themes define a contract set of variables (e.g., `--color-primary`, `--spacing-md`, `--font-family-base`). Components reference only variables, never hardcoded values.

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/auth/me`
- **Auth:** Bearer token (JWT)
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "userId": "guid",
    "username": "string — display name",
    "avatarUrl": "string — URL to avatar image or null",
    "preferredTheme": "string — theme slug"
  }
  ```
- **Error responses:** 
  - `401 Unauthorized` — no token or invalid token
  - `404 Not Found` — user not found

#### `GET /api/themes`
- **Auth:** Bearer token
- **Request body:** None
- **Response body (200):**
  ```json
  {
    "themes": [
      {
        "slug": "string — e.g., default, dark, arcane, dungeon",
        "displayName": "string — e.g., Default, Dark Mode, Arcane, Dungeon",
        "description": "string — one-sentence description"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `PUT /api/auth/preferences`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "preferredTheme": "string — theme slug"
  }
  ```
- **Response body (200):**
  ```json
  {
    "success": true
  }
  ```
- **Error responses:** 
  - `400 Bad Request` — invalid theme slug
  - `401 Unauthorized`

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `UserPreferences` | `UserId` | `uuid` | N | PK, FK to `Users.Id` |
| `UserPreferences` | `PreferredTheme` | `varchar(50)` | N | Theme slug, defaults to "default" |
| `UserPreferences` | `UpdatedAt` | `timestamp` | N | Last preference change |
| `Themes` | `Id` | `uuid` | N | PK |
| `Themes` | `Slug` | `varchar(50)` | N | Unique, e.g., "dark" |
| `Themes` | `DisplayName` | `varchar(100)` | N | e.g., "Dark Mode" |
| `Themes` | `Description` | `text` | Y | One-sentence description |
| `Themes` | `IsActive` | `boolean` | N | Defaults true; soft-delete flag |

**Migration name:** `AddThemesAndUserPreferences`

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface IThemeService
{
    Task<IReadOnlyList<Theme>> GetAvailableThemesAsync(CancellationToken ct = default);
    Task<Theme> GetThemeBySlugAsync(string slug, CancellationToken ct = default);
}

public interface IUserPreferencesService
{
    Task<UserPreferences> GetPreferencesAsync(Guid userId, CancellationToken ct = default);
    Task UpdateThemeAsync(Guid userId, string themeSlug, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **MainLayout.razor / .razor.cs** — root layout, composes TitleBar, NavMenu, main content area (`@Body`), and conditionally renders RightPanel
- **NavMenu.razor / .razor.cs** — collapsible left navigation, links to all major sections
- **TitleBar.razor / .razor.cs** — fixed top bar, logo + title left, theme picker + user dropdown right
- **RightPanel.razor / .razor.cs** — slide-in panel from right edge, used by child pages for advanced config
- **ThemeProvider.razor / .razor.cs** — wraps the app in a `CascadingValue<Theme>`, loads user's preferred theme on mount

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `MainLayout` | `Shared/MainLayout.razor` / `.razor.cs` | Composes shell structure |
| `NavMenu` | `Shared/NavMenu.razor` / `.razor.cs` | Left navigation panel with collapse toggle |
| `TitleBar` | `Shared/TitleBar.razor` / `.razor.cs` | Top title bar with branding and user controls |
| `RightPanel` | `Shared/RightPanel.razor` / `.razor.cs` | Slide-in right panel for contextual config |
| `ThemeProvider` | `Shared/ThemeProvider.razor` / `.razor.cs` | CascadingValue wrapper for theme propagation |
| `ThemePicker` | `Shared/ThemePicker.razor` / `.razor.cs` | Dropdown component for theme selection |
| `UserMenu` | `Shared/UserMenu.razor` / `.razor.cs` | User avatar + dropdown with logout |

### Theme / styling requirements
- **CSS Custom Properties Contract** (defined in each theme file):
  - `--color-primary`, `--color-secondary`, `--color-accent`
  - `--color-text`, `--color-text-muted`, `--color-background`, `--color-surface`
  - `--color-border`, `--color-focus`, `--color-error`, `--color-success`, `--color-warning`
  - `--spacing-xs`, `--spacing-sm`, `--spacing-md`, `--spacing-lg`, `--spacing-xl`
  - `--font-family-base`, `--font-family-heading`, `--font-size-base`, `--font-size-sm`, `--font-size-lg`
  - `--nav-width-expanded`, `--nav-width-collapsed`, `--titlebar-height`, `--panel-width`
  - `--transition-speed`, `--border-radius`, `--shadow-sm`, `--shadow-md`, `--shadow-lg`

- **Theme Classes** applied to `<body>`:
  - `.theme-default`, `.theme-dark`, `.theme-arcane`, `.theme-dungeon`

- **CSS File Structure**:
  - `wwwroot/css/shell.css` — layout structure (nav, titlebar, panels), references CSS vars only
  - `wwwroot/css/themes/default.css` — default light theme variable definitions
  - `wwwroot/css/themes/dark.css` — dark theme variable definitions
  - `wwwroot/css/themes/arcane.css` — arcane theme (purple/blue mystical palette)
  - `wwwroot/css/themes/dungeon.css` — dungeon theme (stone gray, torch orange accents)

- **Responsive Breakpoints**:
  - Desktop: `>= 1024px` — nav expanded by default, right panel inline
  - Tablet: `768px - 1023px` — nav collapsed by default, right panel overlay
  - Mobile: `< 768px` — nav collapsed, right panel becomes bottom sheet

### User interaction flow
1. User loads app → `ThemeProvider.OnInitializedAsync()` calls `GET /api/auth/me`, retrieves preferred theme, applies theme class to `<body>`
2. User clicks nav toggle button → `NavMenu.ToggleNavAsync()` called, nav width transitions, collapse state saved to localStorage
3. User clicks theme picker dropdown → list of themes from `GET /api/themes` displayed
4. User selects "Dark Mode" → `ThemePicker.OnThemeSelectedAsync()` calls `PUT /api/auth/preferences`, `ThemeProvider` detects change via polling (5s interval) or hub notification (future), applies `.theme-dark` class to `<body>`
5. User clicks avatar in TitleBar → `UserMenu` dropdown appears with username, avatar, logout button
6. Page triggers right panel → `MainLayout.ShowRightPanel(content)` called, panel slides in from right edge with transition
7. User clicks outside right panel → panel slides out, `MainLayout.HideRightPanel()` called

---

## NLP / AI Behaviour *(Missy)* — N/A

No Ollama integration in this spec. This is pure UI shell infrastructure.

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** the app is loaded and the user is authenticated  
   **When** `ThemeProvider` initializes  
   **Then** `GET /api/auth/me` is called, the user's preferred theme is retrieved, and the corresponding theme class (e.g., `.theme-dark`) is applied to the `<body>` element

2. **Given** the nav is expanded  
   **When** the user clicks the collapse toggle button  
   **Then** the nav width transitions to collapsed state, the collapse state is saved to localStorage with key `navCollapsed=true`, and nav icons remain visible

3. **Given** the user has selected "Dark Mode" theme  
   **When** the page is refreshed  
   **Then** the `ThemeProvider` calls `GET /api/auth/me`, retrieves `preferredTheme: "dark"`, and applies `.theme-dark` to `<body>` without flicker

4. **Given** the user is on the Dashboard page  
   **When** the page calls `MainLayout.ShowRightPanel()` with configuration content  
   **Then** the right panel slides in from the right edge with a smooth transition, and the content is rendered inside the panel

5. **Given** the theme picker dropdown is open  
   **When** the user selects "Arcane" theme  
   **Then** `PUT /api/auth/preferences { preferredTheme: "arcane" }` is called, the response is `200 OK`, and the `<body>` class changes to `.theme-arcane` immediately

### Edge cases

1. **Given** the user is on a mobile viewport (< 768px)  
   **When** the app loads  
   **Then** the nav is auto-collapsed and the right panel (if triggered) appears as a bottom sheet instead of a side panel

2. **Given** localStorage contains `navCollapsed=true`  
   **When** the app loads  
   **Then** the nav renders in collapsed state without expanding first (no flicker)

3. **Given** the user has no preferred theme set in the database  
   **When** `GET /api/auth/me` returns `preferredTheme: null`  
   **Then** the `ThemeProvider` defaults to `"default"` theme and applies `.theme-default` to `<body>`

4. **Given** the right panel is open  
   **When** the user navigates to a different page  
   **Then** the right panel closes automatically (state is not preserved across navigation)

### Error / failure cases

1. **Given** the user is not authenticated  
   **When** the `ThemeProvider` calls `GET /api/auth/me`  
   **Then** a `401 Unauthorized` response is returned, the user is redirected to login, and no theme is applied (or default theme is applied as fallback)

2. **Given** the user selects a theme  
   **When** `PUT /api/auth/preferences` fails with `400 Bad Request` (invalid theme slug)  
   **Then** an error message is displayed to the user, and the theme does NOT change on the UI

3. **Given** `GET /api/themes` fails with `500 Internal Server Error`  
   **When** the theme picker dropdown is opened  
   **Then** the dropdown shows "Unable to load themes" message and does not crash the app

4. **Given** the nav toggle button is clicked rapidly 5 times  
   **When** the transitions are still animating  
   **Then** the nav does not flicker or break layout, and the final state reflects the last click (debounced or queued transitions)

---

## Acceptance Criteria

### Functional
- [ ] Nav panel renders with links to: Dashboard, World Building, Rulesets, Item Catalog, Players, Sessions, Settings
- [ ] Nav collapse/expand toggle works and persists state to localStorage
- [ ] Title bar displays "DungeonMaster" text and project icon on the left
- [ ] Title bar displays theme picker dropdown and user menu (avatar + username) on the right
- [ ] Theme picker loads themes from `GET /api/themes` and updates user preference via `PUT /api/auth/preferences`
- [ ] Theme changes propagate to all components via `CascadingParameter<Theme>`
- [ ] Right panel slides in/out when triggered by child pages
- [ ] On mobile viewports, nav auto-collapses and right panel becomes a bottom sheet
- [ ] User's preferred theme is loaded from `GET /api/auth/me` on app initialization
- [ ] Logout button in user menu triggers logout flow (spec does not implement auth, only UI hook)

### Non-functional
- [ ] All components use code-behind pattern (`.razor` + `.razor.cs`)
- [ ] All styles reference CSS custom properties only — zero hardcoded colors, sizes, or fonts
- [ ] Nav collapse/expand transition is smooth (CSS transition duration `var(--transition-speed)`, approx 200ms)
- [ ] Theme switching applies new class to `<body>` without full page reload
- [ ] Nav state persists across page refreshes via localStorage
- [ ] bUnit tests verify all components render without errors and respond to user interactions
- [ ] No third-party CSS frameworks referenced (violation of project standards)

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing bUnit tests for all components from Test Scenarios | Spec approved |
| Rory | Implement `GET /api/auth/me`, `GET /api/themes`, `PUT /api/auth/preferences` endpoints; create migrations; implement `IThemeService`, `IUserPreferencesService` | Danny's tests |
| Clara | Implement all shell Razor components (MainLayout, NavMenu, TitleBar, RightPanel, ThemeProvider, ThemePicker, UserMenu) and all CSS files | Rory's API |
| Missy | N/A | — |
| River | N/A | — |
| Danny | Confirm all tests pass | Clara's implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All bUnit tests passing for all shell components
- [ ] Code reviewed and approved by The Doctor
- [ ] All Razor components use code-behind pattern (`.razor` + `.razor.cs`)
- [ ] All CSS references custom properties only (`var(--...)`) — no inline styles, no hardcoded values
- [ ] Minimum 2 themes (default + dark) implemented and selectable
- [ ] `IThemeService` and `IUserPreferencesService` defined in `DungeonMaster.Core`
- [ ] EF Core migration created and tested for `Themes` and `UserPreferences` tables
- [ ] Nav collapse state persists to localStorage between page loads
- [ ] Theme preference persists to database and loads on app initialization
- [ ] GitHub issue [#3](https://github.com/becauseimclever/DungeonMaster/issues/3) closed and linked to merged PR

---

## Deployment Notes *(River)* — N/A

No infrastructure changes. This is a frontend + simple CRUD API feature.
