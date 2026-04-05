# Feature Spec: Player Enrollment — DM targets 4-6 Discord users as player characters

| Field | Value |
|---|---|
| **Feature** | Player Enrollment |
| **Issue** | [#8](https://github.com/becauseimclever/DungeonMaster/issues/8) |
| **Status** | Approved |
| **Author** | Fortinbra |
| **Date** | 2026-04-05 |

---

## Overview

### What it does
After a campaign is initialized, the DM selects 4–6 Discord users to become the player characters. The bot sends an invitation to each user via channel mention. Players accept or decline via Discord button interactions. Accepted players are linked to `PlayerCharacter` entities (from spec #4 World Building). The management UI shows enrollment status and allows the DM to invite/remove players.

### Why it's needed
Campaigns require a group of players to participate. This feature creates the link between Discord users and their in-game characters, establishes the party roster, and ensures the DM has control over who participates in the campaign. The 4–6 player constraint reflects standard D&D party size for balanced gameplay.

### Out of scope
- Player waitlist
- Cross-server player enrollment (single guild assumed)
- Player-initiated join requests (DM-invite-only for now)
- Automatic party balancing or role suggestions (e.g., "You need a healer")
- Discord DM notifications (invites sent as channel mentions only)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — CRUD endpoints for campaign players under `/api/campaigns/{id}/players/`
- [x] `DungeonMaster.Web` — campaign detail page "Players" tab with invite/remove UI
- [x] `DungeonMaster.Bot` — Discord slash command `/campaign invite`, Discord button interactions for Accept/Decline, `/campaign players` query
- [x] `DungeonMaster.Core` — `CampaignPlayer` join entity, domain invariants (4–6 players), command handlers
- [x] `DungeonMaster.Infrastructure` — EF Core repository, DbContext configuration, migration
- [x] `DungeonMaster.Shared` — `CampaignPlayerDto`, `EnrollmentStatus` enum

### New interfaces in `DungeonMaster.Core`
- `ICampaignPlayerRepository` — CRUD for campaign players, query by campaign ID, query by Discord user ID

### Data flow

**Discord player invitation:**
```
DM runs /campaign invite user:@alice user:@bob user:@charlie user:@diana
  → Bot command handler validates: DM has "Dungeon Master" role
  → Bot checks: campaign exists in current channel and is active or draft
  → Bot validates: adding 4 users won't exceed 6-player limit
  → Bot calls Core InvitePlayersCommandHandler with campaignId + list of Discord user IDs
  → Handler creates 4 CampaignPlayer records with Status=Invited
  → Handler calls ICampaignPlayerRepository.CreateAsync() for each
  → Infrastructure → Postgres
  → Bot sends message in channel: "@alice @bob @charlie @diana — You've been invited to join 'The Quest for the Lost Crown'! [Accept] [Decline]"
  → Bot registers button interaction handlers
```

**Player accepts invitation:**
```
Alice clicks [Accept] button
  → Discord sends interaction event to bot
  → Bot validates: interaction user ID matches invited user ID (Alice)
  → Bot calls Core UpdatePlayerEnrollmentCommandHandler with playerId + newStatus=Accepted
  → Handler updates CampaignPlayer.EnrollmentStatus, sets RespondedAt timestamp
  → Infrastructure → Postgres
  → Bot edits message to show Alice's acceptance
  → Bot sends ephemeral reply to Alice: "Welcome to the campaign! Use `/character create` to set up your character sheet."
```

**Management UI player management:**
```
DM opens campaign detail → Players tab
  → Web UI calls GET /api/campaigns/{id}/players
  → API returns list of CampaignPlayer DTOs with DiscordUsername, EnrollmentStatus, PlayerCharacter name (if set)
  → DM clicks "Remove Player" next to a player → confirmation dialog → DELETE /api/campaigns/{id}/players/{playerId}
  → API validates: DM has permission, campaign allows removal
  → Player removed from campaign roster
```

### Integration points with existing systems
- **Spec #4 World Building**: `CampaignPlayer.PlayerCharacterId` is FK to `PlayerCharacter.Id`
- **Spec #7 Campaign Initialization**: `CampaignPlayer.CampaignId` is FK to `Campaign.Id`
- **Future Spec #9 Character Sheet Setup**: Accepted players will create/link their character sheets
- **Discord.Net**: Bot sends button interaction components and validates user identity

### Cross-spec dependencies
- **Depends on Spec #4**: `PlayerCharacter` entity must exist for `PlayerCharacterId` FK
- **Depends on Spec #7**: `Campaign` entity must exist for `CampaignId` FK
- **Consumed by Spec #9**: `CampaignPlayer` entity provides the relationship for character sheet linking

---

## API Contract *(Rory)*

### Endpoints

#### `POST /api/campaigns/{id}/players`
- **Auth:** Bearer token (Dungeon Master only)
- **Request body:**
  ```json
  {
    "discordUserIds": ["ulong array — Discord user snowflake IDs"]
  }
  ```
- **Response body (201):**
  ```json
  {
    "invitedPlayers": [
      {
        "id": "guid",
        "campaignId": "guid",
        "playerCharacterId": "guid | null — null until player links character",
        "discordUserId": "ulong",
        "discordUsername": "string — snapshot at invite time",
        "enrollmentStatus": "Invited",
        "invitedAt": "DateTimeOffset",
        "respondedAt": "DateTimeOffset | null"
      }
    ]
  }
  ```
- **Error responses:** `400 Bad Request` (exceeds 6-player limit, user already invited), `401 Unauthorized`, `404 Not Found` (campaign not found)

#### `GET /api/campaigns/{id}/players`
- **Auth:** Bearer token
- **Response body (200):**
  ```json
  {
    "players": [
      {
        "id": "guid",
        "campaignId": "guid",
        "playerCharacterId": "guid | null",
        "playerCharacterName": "string | null — from PlayerCharacter.Name",
        "discordUserId": "ulong",
        "discordUsername": "string",
        "enrollmentStatus": "Invited | Accepted | Declined | Removed",
        "invitedAt": "DateTimeOffset",
        "respondedAt": "DateTimeOffset | null"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `PUT /api/campaigns/{id}/players/{playerId}/status`
- **Auth:** Bearer token (or Discord user ID validation — future)
- **Request body:**
  ```json
  {
    "newStatus": "Accepted | Declined | Removed"
  }
  ```
- **Response body (200):** Updated player object
- **Error responses:** `400 Bad Request` (invalid transition), `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/campaigns/{id}/players/{playerId}`
- **Auth:** Bearer token (Dungeon Master only)
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `CampaignPlayers` | `Id` | `uuid` | N | PK |
| `CampaignPlayers` | `CampaignId` | `uuid` | N | FK to `Campaigns.Id` |
| `CampaignPlayers` | `PlayerCharacterId` | `uuid` | Y | FK to `PlayerCharacters.Id`, null until linked |
| `CampaignPlayers` | `DiscordUserId` | `bigint` | N | Discord user snowflake (ulong) |
| `CampaignPlayers` | `DiscordUsername` | `varchar(100)` | N | Snapshot at enrollment time |
| `CampaignPlayers` | `EnrollmentStatus` | `varchar(50)` | N | Enum: Invited, Accepted, Declined, Removed |
| `CampaignPlayers` | `InvitedAt` | `timestamptz` | N | |
| `CampaignPlayers` | `RespondedAt` | `timestamptz` | Y | Timestamp of Accept/Decline |

**Unique constraint:** `(CampaignId, DiscordUserId)` — a user can only be invited once per campaign (even if declined/removed, they remain in history).

**Migration name:** `AddCampaignPlayersTable`

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface ICampaignPlayerRepository
{
    Task<IReadOnlyList<CampaignPlayer>> GetByCampaignIdAsync(Guid campaignId, CancellationToken ct = default);
    Task<CampaignPlayer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CampaignPlayer?> GetByDiscordUserAsync(Guid campaignId, ulong discordUserId, CancellationToken ct = default);
    Task<CampaignPlayer> CreateAsync(CampaignPlayer player, CancellationToken ct = default);
    Task<CampaignPlayer> UpdateAsync(CampaignPlayer player, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<int> CountAcceptedPlayersAsync(Guid campaignId, CancellationToken ct = default);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **CampaignDetail page** gains a "Players" tab
- **PlayerEnrollmentList component** displays all invited/accepted/declined/removed players with status badges
- **InvitePlayerModal** allows DM to input Discord user IDs or usernames (text input for now; future: Discord user picker)

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `PlayerEnrollmentList` | `Components/Campaigns/PlayerEnrollmentList.razor` / `.razor.cs` | List enrolled players with status badges, Accept/Decline timestamps, Remove button |
| `InvitePlayerModal` | `Components/Campaigns/InvitePlayerModal.razor` / `.razor.cs` | Modal for DM to invite players via Discord user ID input (multi-line text area, one ID per line) |

### Theme / styling requirements
- Use `var(--color-success)` for Accepted status badge
- Use `var(--color-warning)` for Invited status badge
- Use `var(--color-danger)` for Declined status badge
- Use `var(--color-secondary)` for Removed status badge
- Use `var(--spacing-sm)` for badge margins
- Use `var(--font-size-base)` for player list item text

### User interaction flow
1. **DM invites players via Web UI (future — not in spec; use Discord command for now):**
   - DM opens CampaignDetail → Players tab
   - DM clicks "Invite Players" → InvitePlayerModal opens
   - DM enters Discord user IDs (one per line) → clicks Invite
   - Modal calls POST /api/campaigns/{id}/players
   - On success: modal closes, player list refreshes with new invites (status = Invited)
   - **Note:** Bot is not triggered from Web UI in this spec — invites are record-only. Discord command is primary path.

2. **DM views player enrollment status:**
   - DM opens CampaignDetail → Players tab
   - UI displays table: Discord Username | Character Name | Status | Invited At | Responded At
   - Status shown as colored badge

3. **DM removes a player:**
   - DM clicks "Remove" button next to a player
   - Confirmation dialog: "Remove {username} from the campaign?"
   - On confirm: DELETE /api/campaigns/{id}/players/{playerId}
   - Player row updates to status = Removed (not deleted from database — audit trail)

---

## NLP / AI Behaviour *(Missy)* — N/A

No Ollama integration in this spec. Player enrollment data is read-only context for future AI narrative generation (player roster fed to Ollama in future spec).

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a campaign with 0 enrolled players and a DM with "Dungeon Master" role  
   **When** the DM runs `/campaign invite user:@alice user:@bob user:@charlie user:@diana` in the campaign channel  
   **Then** 4 CampaignPlayer records are created with Status=Invited, the bot sends a message mentioning all 4 users with Accept/Decline buttons, and the bot replies with ephemeral confirmation "4 players invited."

2. **Given** a CampaignPlayer record exists for Alice with Status=Invited  
   **When** Alice clicks the [Accept] button in Discord  
   **Then** her CampaignPlayer.EnrollmentStatus updates to Accepted, RespondedAt timestamp is set, and the bot sends her an ephemeral message "Welcome to the campaign! Use `/character create` to set up your character sheet."

3. **Given** a CampaignPlayer record exists for Bob with Status=Invited  
   **When** Bob clicks the [Decline] button in Discord  
   **Then** his CampaignPlayer.EnrollmentStatus updates to Declined, RespondedAt timestamp is set, and the bot edits the message to reflect Bob's decline

4. **Given** a campaign has 4 accepted players  
   **When** the DM calls GET /api/campaigns/{id}/players  
   **Then** the API returns 4 player records with EnrollmentStatus=Accepted

5. **Given** a campaign has 6 accepted players  
   **When** the DM runs `/campaign players` in Discord  
   **Then** the bot displays an embed listing all 6 players with their Discord usernames and enrollment status

### Edge cases

1. **Given** a campaign has 5 accepted players  
   **When** the DM invites 1 more player (total would be 6)  
   **Then** the invitation succeeds (6 is the maximum allowed)

2. **Given** a campaign has 3 accepted players  
   **When** the DM runs `/campaign start-session` (transitioning from Draft to Active)  
   **Then** the bot replies with a warning "Campaign requires 4–6 players. You currently have 3 accepted players." but allows the transition (soft warning, not enforced)

3. **Given** a CampaignPlayer record exists for Charlie with Status=Accepted  
   **When** the DM removes Charlie via DELETE /api/campaigns/{id}/players/{charlieId}  
   **Then** Charlie's EnrollmentStatus updates to Removed (soft delete — record remains for audit trail)

### Error / failure cases

1. **Given** a campaign has 6 accepted players (at maximum)  
   **When** the DM tries to invite 1 more player  
   **Then** the bot replies with an ephemeral error "Campaign maximum is 6 players. Remove a player before inviting new ones."

2. **Given** Alice has been invited to campaign X  
   **When** the DM tries to invite Alice again to the same campaign  
   **Then** the bot replies with an ephemeral error "User @alice is already enrolled in this campaign."

3. **Given** a CampaignPlayer invite exists for Diana with Status=Invited  
   **When** Bob (different user) tries to click Diana's [Accept] button  
   **Then** the Discord button interaction is rejected with ephemeral message "You can only respond to your own invitation."

4. **Given** a non-DM user tries to run `/campaign invite`  
   **When** the bot processes the command  
   **Then** the bot replies with an ephemeral error "You must have the Dungeon Master role to invite players."

5. **Given** the DM runs `/campaign invite` with 0 user mentions  
   **When** the bot validates the command  
   **Then** the bot replies with an ephemeral error "You must mention at least 1 user to invite (maximum 6)."

---

## Acceptance Criteria

### Functional
- [ ] Discord slash command `/campaign invite` creates CampaignPlayer records with Status=Invited
- [ ] Only Discord users with "Dungeon Master" role can run `/campaign invite`
- [ ] Campaign enforces 4–6 player limit: invites are rejected if total would exceed 6
- [ ] Discord button interactions (Accept/Decline) validate user identity (only invited user can respond to their own invite)
- [ ] Accepted players receive ephemeral prompt to create character sheet
- [ ] Management UI "Players" tab displays enrollment status with colored badges
- [ ] DM can remove players via UI → updates EnrollmentStatus to Removed (soft delete)
- [ ] `/campaign players` displays all enrolled players with status in Discord embed

### Non-functional
- [ ] API endpoints respond within 200 ms under normal load
- [ ] Database unique constraint prevents duplicate invites (same user + campaign)
- [ ] Discord button interactions have 15-second timeout (Discord platform limitation — acknowledge within 3 seconds, update within 15)
- [ ] Blazor UI uses `var(--color-*)` for all status badges — no hardcoded colors

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios | Spec approved |
| Rory | Implement `CampaignPlayer` entity, `ICampaignPlayerRepository`, command handlers in Core | Danny's tests |
| Rory | Implement EF Core repository, migration `AddCampaignPlayersTable`, API endpoints in `CampaignsController` | Core entities |
| Rory | Implement Discord.Net slash command `/campaign invite`, button interactions (Accept/Decline), `/campaign players` | API + Bot host |
| Clara | Implement Blazor components: `PlayerEnrollmentList`, `InvitePlayerModal` in campaign detail page Players tab | Rory's API |
| Danny | Confirm all tests pass (unit, integration, bot interaction tests, bUnit UI tests) | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] `CampaignPlayer` entity defined in `DungeonMaster.Core` with no external dependencies
- [ ] `ICampaignPlayerRepository` interface defined in `DungeonMaster.Core`
- [ ] EF Core migration `AddCampaignPlayersTable` created and tested
- [ ] Unique constraint enforces one invite per user per campaign
- [ ] Domain invariant enforces 6-player maximum (enforced in command handler)
- [ ] Discord button interactions validate user identity before updating enrollment status
- [ ] Blazor components use code-behind pattern (`.razor` + `.razor.cs`) — no C# in `.razor` files
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles
- [ ] GitHub issue [#8](https://github.com/becauseimclever/DungeonMaster/issues/8) closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
N/A — no new environment variables for this spec.

### Docker / Compose changes
N/A — no Docker changes for this spec.

### Migration strategy
- Migration `AddCampaignPlayersTable` will be applied automatically on container startup via EF Core migration runner.
- No data backfill required (new table).
- Rollback: Drop `CampaignPlayers` table if migration needs to be reverted (no dependent data yet — character sheets link in spec #9).
