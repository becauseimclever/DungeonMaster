# ADR: Campaign & Player Management Architecture (Specs #7, #8, #9)

**Date:** 2026-04-05  
**Author:** The Doctor  
**Status:** Draft (pending spec approval)  
**Related Specs:** #7 (Campaign Initialization), #8 (Player Enrollment), #9 (Character Sheet Setup)

---

## Context

Specs #7, #8, and #9 introduce the core Discord-facing features for the DungeonMaster project: campaign initialization, player enrollment, and character sheet management. These features establish the foundation for AI-driven D&D sessions in Discord, linking Discord users to in-game characters and campaigns. Several architectural decisions were required to balance Discord platform constraints, clean architecture principles, and the project's SOLID/TDD standards.

---

## Decisions

### 1. Discord Modal Multi-Step Pattern for Character Creation

**Decision:** Character sheet creation (`/character create`) uses a two-step Discord modal flow:
- **Step 1 modal:** Name, Race, Class, Level, Backstory (5 text fields)
- **Step 2 modal:** STR, DEX, CON, INT, WIS, CHA (6 integer fields)

**Rationale:**
- Discord platform limitation: modals support a maximum of 5 input fields per submission.
- Character sheets require 11+ core fields (5 identity fields + 6 ability scores + proficiencies/equipment).
- Multi-step modals are a standard Discord UX pattern for complex data entry.
- Alternative (single-command with 11 slash command options) would be extremely cumbersome and error-prone.

**Consequences:**
- Bot must store intermediate state between step 1 and step 2 submissions (in-memory or short-lived cache).
- If user abandons step 1 (doesn't complete step 2), partial data is discarded (acceptable UX trade-off).
- Future enhancements (proficiencies, equipment) can add step 3+ if needed.

**Watch Points:**
- Ensure step 1 → step 2 transition timeout is reasonable (recommend 5 minutes).
- Validate all fields in step 1 before showing step 2 (fail fast).

---

### 2. `AbilityScores` as an EF Core Owned Entity (Value Object)

**Decision:** `AbilityScores` is implemented as a value object (immutable `record` in C#) and mapped to the `CharacterSheets` table as an owned entity with 6 separate columns (`AbilityScores_Strength`, `AbilityScores_Dexterity`, etc.).

**Rationale:**
- Ability scores are always used as a cohesive set — they have no identity independent of the character sheet.
- Value object semantics enforce immutability and encapsulate modifier calculations (`GetModifier(score) = (score - 10) / 2`).
- EF Core owned entities keep the data in the parent table (no joins required) while maintaining clean domain modeling.
- Alternative (6 scalar properties on `CharacterSheet`) would leak domain logic into the entity and reduce cohesion.
- Alternative (separate `AbilityScores` table with FK) would introduce unnecessary joins for a value that's always loaded with the character sheet.

**Consequences:**
- EF Core configuration must use `OwnsOne` with column name prefixes to avoid naming conflicts.
- Migrations will generate 6 columns in `CharacterSheets` table: `AbilityScores_Strength`, etc.
- Modifier calculations live in the value object, not in the entity or service layer (domain logic stays in the domain).

**Watch Points:**
- Ensure EF Core deserialization correctly reconstructs the `AbilityScores` record on query.
- Confirm modifier calculations are tested in unit tests (edge cases: score=1, score=30, score=10, score=11).

---

### 3. Campaign-Channel Binding as a Mutable Field

**Decision:** `Campaign.DiscordChannelId` is a mutable field that can be updated via the management UI (`PUT /api/campaigns/{id}/channel`). The binding is not immutable or event-sourced in this spec.

**Rationale:**
- Real-world scenario: Discord servers reorganize channels, channels get deleted, or campaigns need to move.
- Immutable channel binding would require creating a new campaign and migrating all player data (bad UX).
- Management UI override provides DM flexibility without losing campaign state (players, character sheets, session history).
- Event sourcing (recording channel change as a domain event) is overkill for this feature at this stage.

**Consequences:**
- Campaign history does NOT track previous channel IDs — only the current binding is stored.
- Bot must handle channel change notifications (future: event bus or polling).
- Unique constraint (`DiscordGuildId`, `DiscordChannelId`, `Status`) where `Status = 'Active'` ensures only one active campaign per channel even after moves.

**Watch Points:**
- If a campaign is moved to a new channel, bot must start listening there and stop listening in the old channel.
- Future spec: consider adding a `CampaignChannelHistory` table if audit trail is required.

---

### 4. Bot Command Authorization: Discord Role Check in Command Handler

**Decision:** All Discord slash commands that require DM permissions (`/campaign start`, `/campaign invite`, etc.) validate the "Dungeon Master" Discord role in the bot command handler BEFORE calling any Core services.

**Rationale:**
- Discord.Net provides role membership context in the command interaction — no need to round-trip to the API.
- Core services are authorization-agnostic — they assume the caller has already been authenticated/authorized.
- Thin bot pattern: authorization is an entry-point concern, not a domain concern.
- Alternative (passing Discord user ID to Core and validating there) would leak Discord-specific logic into Core.

**Consequences:**
- Discord role check logic lives in `DungeonMaster.Bot` command handlers, NOT in `DungeonMaster.Core`.
- Management UI (Web) will have separate authorization (JWT bearer token with role claims in future spec).
- Discord users without the "Dungeon Master" role receive ephemeral error messages immediately (fail fast).

**Watch Points:**
- Ensure all DM-only commands have role check as the FIRST validation step.
- Document that the "Dungeon Master" role is a custom Discord server role, not a bot role (must be created by server admin).

---

### 5. One Active Campaign Per Channel Enforcement (Domain Invariant)

**Decision:** The system enforces a hard limit of one active campaign per Discord channel via:
1. **Database unique partial index:** `CREATE UNIQUE INDEX idx_campaigns_active_channel ON Campaigns (DiscordGuildId, DiscordChannelId) WHERE Status = 'Active';`
2. **Domain validation in `InitializeCampaignCommandHandler`:** Check for existing active campaign before creating a new one.

**Rationale:**
- Multiple active campaigns in the same channel would create ambiguity: which campaign does a player command target?
- Draft/Paused/Completed campaigns in the same channel are allowed (DM can prepare a new campaign while the old one is paused).
- Unique partial index enforces the constraint at the database level (defense in depth).
- Domain validation provides a better error message ("This channel already has an active campaign") vs. a database constraint violation.

**Consequences:**
- DM must end or pause a campaign before starting a new one in the same channel.
- Draft campaigns CAN coexist with active campaigns in different channels (no cross-channel conflict).
- Database index only applies to `Status = 'Active'` — multiple Draft/Paused/Completed campaigns in the same channel are allowed.

**Watch Points:**
- Ensure API validation returns 409 Conflict (not 500) when attempting to create a second active campaign.
- Clarify in user documentation: "Only one active campaign per channel; draft and completed campaigns can coexist."

---

## Alternatives Considered

### Alternative 1: Single Discord Modal with Comma-Separated Ability Scores
**Rejected:** UX would be terrible (e.g., "Enter ability scores as STR,DEX,CON,INT,WIS,CHA"). Error-prone, no field validation, no labeled inputs.

### Alternative 2: Separate `AbilityScores` Table
**Rejected:** Introduces unnecessary joins for data that's always loaded with the character sheet. No domain benefit over owned entity.

### Alternative 3: Immutable Campaign-Channel Binding
**Rejected:** Would require campaign migration or recreation on channel reorganization — bad DM experience.

### Alternative 4: Authorization in Core Services
**Rejected:** Would leak Discord-specific concepts (role checks) into domain layer. Thin bot pattern keeps authorization at entry point.

### Alternative 5: Allow Multiple Active Campaigns Per Channel
**Rejected:** Creates ambiguity in bot command routing. Simpler UX to enforce one active campaign per channel.

---

## Implementation Notes

- **Rory:** EF Core owned entity configuration for `AbilityScores` must use `OwnsOne` with `.ToTable("CharacterSheets")` to avoid separate table creation.
- **Rory:** Postgres unique partial index syntax: `WHERE Status = 'Active'` (not all databases support partial indexes — document this as a Postgres-specific feature).
- **Rory:** Discord modal step 1 → step 2 flow: store intermediate state in bot's in-memory cache with 5-minute expiration.
- **Clara:** HpTracker component must call `PATCH /hp` immediately on +/- button click (no Save button) for real-time updates.
- **Danny:** Unit tests for `AbilityScores.GetModifier()` must cover edge cases: scores 1, 7, 10, 11, 20, 30 (verify correct floor division).

---

## Future Considerations

- **Event Sourcing for Campaign Channel Changes:** If audit trail becomes a requirement, add `CampaignChannelHistory` table and publish domain events on channel updates.
- **Cross-Server Player Enrollment:** Current design assumes single Discord guild. Multi-guild support would require `DiscordGuildId` in player queries and campaign routing logic.
- **Discord User Picker for Invites:** Management UI currently uses text input for Discord user IDs. Future: integrate Discord OAuth + user picker widget.
- **Automated Stat Calculation:** Proficiency bonus, spell save DC, initiative modifier — currently stored as raw values. Future spec: calculate and display derived stats in UI.

---

## Approval

- [ ] The Doctor (Lead Architect)  
- [ ] Fortinbra (Project Owner)  

**Next Steps:**
1. Specs #7, #8, #9 reviewed and approved by The Doctor.
2. ADR moved from `inbox/` to `approved/` directory.
3. Danny begins writing failing tests from spec test scenarios.
