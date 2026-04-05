# Feature Spec: Character Sheet Setup — players create and manage their character sheets

| Field | Value |
|---|---|
| **Feature** | Character Sheet Setup |
| **Issue** | [#9](https://github.com/becauseimclever/DungeonMaster/issues/9) |
| **Status** | Draft |
| **Author** | Fortinbra |
| **Date** | 2026-04-05 |

---

## Overview

### What it does
After a player accepts enrollment in a campaign, they create their character sheet. Character sheets capture the standard D&D-style attributes the AI DM uses during sessions: race, class, level, ability scores (STR/DEX/CON/INT/WIS/CHA), HP, AC, proficiencies, equipment, and backstory. Players can create/edit their sheet via Discord interaction (multi-step modal flow) or the management UI. The AI DM (Ollama) reads the character sheet to personalize narration and adjudicate actions.

### Why it's needed
The AI Dungeon Master requires detailed character information to generate meaningful, personalized narrative responses. Character sheets provide the mechanical foundation (stats, skills, equipment) and narrative context (backstory, personality) needed for Ollama to adjudicate player actions and weave characters into the story. Without character sheets, the AI has no knowledge of player capabilities or motivations.

### Out of scope
- Automated stat calculation (proficiency bonus, spell save DC) — stored as raw values; calculation UI is a future enhancement
- Inventory weight tracking
- Condition tracking (poisoned, stunned, etc.) — future spec
- Character sheet PDF export
- Multi-class support (single primary class for now)
- Integration with D&D Beyond or other external character tools
- Spell slot tracking UI (stored but not actively managed in this spec)

---

## Architecture Notes *(The Doctor)*

### Projects / layers touched
- [x] `DungeonMaster.Api` — CRUD endpoints for character sheets under `/api/characters/{playerCharacterId}/sheet`
- [x] `DungeonMaster.Web` — character sheet detail panel in campaign Players tab, full character sheet editor modal
- [x] `DungeonMaster.Bot` — Discord slash commands `/character create` (multi-step modal), `/character sheet` (display embed), `/character update`
- [x] `DungeonMaster.Core` — `CharacterSheet` entity, `AbilityScores` value object, repository interface, command handlers
- [x] `DungeonMaster.Infrastructure` — EF Core repository with owned entity configuration for `AbilityScores`, DbContext configuration, migration
- [x] `DungeonMaster.Shared` — `CharacterSheetDto`, `AbilityScoresDto`

### New interfaces in `DungeonMaster.Core`
- `ICharacterSheetRepository` — full CRUD for character sheets, query by PlayerCharacterId

### Data flow

**Discord character creation (multi-step modal):**
```
Player runs /character create
  → Bot validates: user is enrolled in an active campaign with Status=Accepted
  → Bot sends step 1 modal: Name, Race, Class, Level, Backstory (5 text fields)
  → Player submits step 1 → bot validates input
  → Bot sends step 2 modal: STR, DEX, CON, INT, WIS, CHA (6 integer fields)
  → Player submits step 2 → bot validates: all scores 1–30
  → Bot calls Core CreateCharacterSheetCommandHandler
  → Handler creates CharacterSheet entity with AbilityScores value object
  → Handler links CharacterSheet.PlayerCharacterId to CampaignPlayer.PlayerCharacterId
  → Handler sets default values: MaxHitPoints=10, CurrentHitPoints=10, ArmorClass=10, Speed=30
  → Handler calls ICharacterSheetRepository.CreateAsync()
  → Infrastructure → EF Core (owned entity for AbilityScores) → Postgres
  → Bot replies with embed showing character summary (name, race, class, level, ability modifiers)
```

**Player views character sheet in Discord:**
```
Player runs /character sheet
  → Bot looks up PlayerCharacter by Discord user ID (from CampaignPlayer)
  → Bot calls GET /api/characters/{playerCharacterId}/sheet
  → API returns CharacterSheetDto
  → Bot formats as Discord embed:
      Title: "{Name} — Level {Level} {Race} {Class}"
      Fields: HP, AC, Speed, Ability Scores (with modifiers), Proficiencies, Equipment (first 5 items)
  → Bot sends embed to channel
```

**Management UI character sheet editor:**
```
DM opens CampaignDetail → Players tab → clicks player row
  → Right-side panel slides in with character sheet summary
  → DM clicks "Edit Character Sheet" → full-screen modal opens
  → Modal has 5 sections: Identity, Ability Scores, Combat Stats, Proficiencies, Equipment, Spells, Roleplay
  → DM edits fields → clicks Save
  → UI calls PUT /api/characters/{playerCharacterId}/sheet
  → API validates: ability scores 1–30, level 1–20, HP >= 0, AC > 0
  → API calls UpdateCharacterSheetCommandHandler
  → Infrastructure → Postgres
  → Modal closes, detail panel refreshes with updated data
```

**AI context integration (notes for Missy — implementation in future Ollama spec):**
```
Future GET /api/campaigns/{id}/context will aggregate:
  → World description (spec #4)
  → Active ruleset rule overrides (spec #5)
  → All accepted player character sheets (this spec)
  → Format for Ollama system prompt:
      "Player Alice is playing Lyra Moonshadow — a level 5 elf wizard.
       Backstory: {backstory text}
       Ability Scores: STR 8 (-1), DEX 16 (+3), CON 12 (+1), INT 18 (+4), WIS 14 (+2), CHA 10 (+0)
       Current HP: 28/28. AC: 13. Known Spells: {spell list}."
```

### Integration points with existing systems
- **Spec #4 World Building**: `CharacterSheet.PlayerCharacterId` is FK to `PlayerCharacter.Id`
- **Spec #8 Player Enrollment**: Character sheet creation triggered after player accepts campaign invite
- **Future Ollama Integration**: Character sheet data is primary context for personalized AI narrative
- **Discord.Net**: Multi-step modal flow (Discord limitation: max 5 fields per modal)

### Cross-spec dependencies
- **Depends on Spec #4**: `PlayerCharacter` entity must exist for `PlayerCharacterId` FK
- **Depends on Spec #8**: `CampaignPlayer` entity provides the enrollment relationship
- **Consumed by Missy (future)**: Character sheet data fed to Ollama prompts

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/characters/{playerCharacterId}/sheet`
- **Auth:** Bearer token (or Discord user ID validation — future)
- **Response body (200):**
  ```json
  {
    "id": "guid",
    "playerCharacterId": "guid",
    "race": "string — e.g., Elf, Dwarf, Human",
    "class": "string — e.g., Wizard, Fighter, Rogue",
    "subclass": "string | null",
    "level": "integer (1–20)",
    "experiencePoints": "integer",
    "maxHitPoints": "integer",
    "currentHitPoints": "integer",
    "armorClass": "integer",
    "speed": "integer — movement speed in feet",
    "abilityScores": {
      "strength": "integer (1–30)",
      "dexterity": "integer (1–30)",
      "constitution": "integer (1–30)",
      "intelligence": "integer (1–30)",
      "wisdom": "integer (1–30)",
      "charisma": "integer (1–30)"
    },
    "savingThrowProficiencies": ["string array — ability names, e.g., Strength, Dexterity"],
    "skillProficiencies": ["string array — skill names, e.g., Stealth, Perception"],
    "equipment": ["string array — item names"],
    "spellSlots": "integer array | null — indexed by spell level (0–9), null for non-casters",
    "knownSpells": ["string array — spell names"],
    "backstory": "string — markdown text",
    "personalityTraits": "string | null",
    "ideals": "string | null",
    "bonds": "string | null",
    "flaws": "string | null",
    "lastUpdated": "DateTimeOffset"
  }
  ```
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/characters/{playerCharacterId}/sheet`
- **Auth:** Bearer token (or Discord user ID validation)
- **Request body:**
  ```json
  {
    "race": "string",
    "class": "string",
    "subclass": "string | null",
    "level": "integer (1–20)",
    "experiencePoints": "integer",
    "maxHitPoints": "integer",
    "currentHitPoints": "integer",
    "armorClass": "integer",
    "speed": "integer",
    "abilityScores": {
      "strength": "integer (1–30)",
      "dexterity": "integer (1–30)",
      "constitution": "integer (1–30)",
      "intelligence": "integer (1–30)",
      "wisdom": "integer (1–30)",
      "charisma": "integer (1–30)"
    },
    "savingThrowProficiencies": ["string array"],
    "skillProficiencies": ["string array"],
    "equipment": ["string array"],
    "spellSlots": "integer array | null",
    "knownSpells": ["string array"],
    "backstory": "string",
    "personalityTraits": "string | null",
    "ideals": "string | null",
    "bonds": "string | null",
    "flaws": "string | null"
  }
  ```
- **Response body (201):** Created character sheet object
- **Error responses:** `400 Bad Request` (validation: level out of range, ability score out of range, duplicate sheet), `401 Unauthorized`, `409 Conflict` (character sheet already exists for this PlayerCharacter)

#### `PUT /api/characters/{playerCharacterId}/sheet`
- **Auth:** Bearer token
- **Request body:** Same as `POST`
- **Response body (200):** Updated character sheet object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `PATCH /api/characters/{playerCharacterId}/sheet/hp`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "currentHitPoints": "integer — new HP value (0 to MaxHitPoints)"
  }
  ```
- **Response body (200):** Updated character sheet object (full object for simplicity)
- **Error responses:** `400 Bad Request` (HP < 0 or HP > MaxHitPoints), `401 Unauthorized`, `404 Not Found`

#### `PATCH /api/characters/{playerCharacterId}/sheet/level`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "newLevel": "integer (1–20)",
    "newExperiencePoints": "integer"
  }
  ```
- **Response body (200):** Updated character sheet object
- **Error responses:** `400 Bad Request` (level out of range, level decreased), `401 Unauthorized`, `404 Not Found`

### Database schema changes

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `CharacterSheets` | `Id` | `uuid` | N | PK |
| `CharacterSheets` | `PlayerCharacterId` | `uuid` | N | FK to `PlayerCharacters.Id`, unique (one-to-one) |
| `CharacterSheets` | `Race` | `varchar(100)` | N | |
| `CharacterSheets` | `Class` | `varchar(100)` | N | |
| `CharacterSheets` | `Subclass` | `varchar(100)` | Y | |
| `CharacterSheets` | `Level` | `integer` | N | 1–20 |
| `CharacterSheets` | `ExperiencePoints` | `integer` | N | Default 0 |
| `CharacterSheets` | `MaxHitPoints` | `integer` | N | |
| `CharacterSheets` | `CurrentHitPoints` | `integer` | N | |
| `CharacterSheets` | `ArmorClass` | `integer` | N | |
| `CharacterSheets` | `Speed` | `integer` | N | Movement speed in feet |
| `CharacterSheets` | `AbilityScores_Strength` | `integer` | N | Owned entity column |
| `CharacterSheets` | `AbilityScores_Dexterity` | `integer` | N | Owned entity column |
| `CharacterSheets` | `AbilityScores_Constitution` | `integer` | N | Owned entity column |
| `CharacterSheets` | `AbilityScores_Intelligence` | `integer` | N | Owned entity column |
| `CharacterSheets` | `AbilityScores_Wisdom` | `integer` | N | Owned entity column |
| `CharacterSheets` | `AbilityScores_Charisma` | `integer` | N | Owned entity column |
| `CharacterSheets` | `SavingThrowProficiencies` | `text` | Y | JSON array stored as text |
| `CharacterSheets` | `SkillProficiencies` | `text` | Y | JSON array stored as text |
| `CharacterSheets` | `Equipment` | `text` | Y | JSON array stored as text |
| `CharacterSheets` | `SpellSlots` | `text` | Y | JSON array stored as text (nullable) |
| `CharacterSheets` | `KnownSpells` | `text` | Y | JSON array stored as text |
| `CharacterSheets` | `Backstory` | `text` | Y | Markdown |
| `CharacterSheets` | `PersonalityTraits` | `text` | Y | |
| `CharacterSheets` | `Ideals` | `text` | Y | |
| `CharacterSheets` | `Bonds` | `text` | Y | |
| `CharacterSheets` | `Flaws` | `text` | Y | |
| `CharacterSheets` | `LastUpdated` | `timestamptz` | N | Auto-updated on modification |

**Unique constraint:** `PlayerCharacterId` (one character sheet per PlayerCharacter).

**Migration name:** `AddCharacterSheetsTable`

### Service interface signatures
```csharp
// In DungeonMaster.Core
public interface ICharacterSheetRepository
{
    Task<CharacterSheet?> GetByPlayerCharacterIdAsync(Guid playerCharacterId, CancellationToken ct = default);
    Task<CharacterSheet?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CharacterSheet> CreateAsync(CharacterSheet sheet, CancellationToken ct = default);
    Task<CharacterSheet> UpdateAsync(CharacterSheet sheet, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

// Value object in DungeonMaster.Core
public record AbilityScores
{
    public int Strength { get; init; }
    public int Dexterity { get; init; }
    public int Constitution { get; init; }
    public int Intelligence { get; init; }
    public int Wisdom { get; init; }
    public int Charisma { get; init; }

    public int GetModifier(int score) => (score - 10) / 2; // Floor division

    public int StrengthModifier => GetModifier(Strength);
    public int DexterityModifier => GetModifier(Dexterity);
    public int ConstitutionModifier => GetModifier(Constitution);
    public int IntelligenceModifier => GetModifier(Intelligence);
    public int WisdomModifier => GetModifier(Wisdom);
    public int CharismaModifier => GetModifier(Charisma);
}
```

---

## UI Specification *(Clara)*

### Page / component breakdown
- **CampaignDetail page → Players tab**: Click player row → right panel slides in with character sheet summary
- **CharacterSheetEditor modal**: Full-screen modal with tabbed sections for editing all character sheet fields

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `CharacterSheetSummary` | `Components/Characters/CharacterSheetSummary.razor` / `.razor.cs` | Right-side slide-in panel showing key stats (HP, AC, ability scores, equipment preview) |
| `CharacterSheetEditor` | `Components/Characters/CharacterSheetEditor.razor` / `.razor.cs` | Full-screen modal with tabbed sections: Identity, Ability Scores, Combat Stats, Proficiencies, Equipment, Spells, Roleplay |
| `AbilityScoresGrid` | `Components/Characters/AbilityScoresGrid.razor` / `.razor.cs` | 2-column grid of ability score inputs with computed modifier display |
| `HpTracker` | `Components/Characters/HpTracker.razor` / `.razor.cs` | HP display with +/- buttons for real-time HP adjustment (calls PATCH /hp endpoint) |

### Theme / styling requirements
- Use `var(--color-success)` for HP bar fill (green when > 50%, yellow when 25–50%, red when < 25%)
- Use `var(--spacing-lg)` for section padding in CharacterSheetEditor modal
- Use `var(--font-size-xl)` for character name heading in summary panel
- Use `var(--color-primary)` for ability score modifier badges
- Use `var(--border-radius)` for all card containers

### User interaction flow
1. **Player creates character sheet (Discord primary path — Web UI is read-only for players):**
   - Player accepts campaign invite in Discord
   - Player runs `/character create` → Step 1 modal appears
   - Player fills: Name, Race, Class, Level, Backstory → submits
   - Step 2 modal appears
   - Player fills: STR, DEX, CON, INT, WIS, CHA → submits
   - Bot creates character sheet and replies with summary embed
   - Player can view in Web UI but only DM can edit via Web UI

2. **DM views/edits character sheet in Web UI:**
   - DM opens CampaignDetail → Players tab → clicks player row
   - CharacterSheetSummary panel slides in from right (overlay)
   - DM clicks "Edit Full Sheet" → CharacterSheetEditor modal opens (full-screen)
   - DM navigates tabs: Identity, Ability Scores, Combat Stats, Proficiencies, Equipment, Spells, Roleplay
   - DM edits fields → clicks Save → PUT /api/characters/{id}/sheet
   - Modal closes, summary panel refreshes

3. **DM adjusts HP during live session:**
   - DM opens CharacterSheetSummary panel
   - DM clicks "+5" button on HpTracker → HP increases by 5 (capped at MaxHitPoints)
   - DM clicks "-10" button → HP decreases by 10 (capped at 0)
   - Each click calls PATCH /api/characters/{id}/sheet/hp immediately (no Save button needed)

---

## NLP / AI Behaviour *(Missy)* — AI Context Integration Notes

### Trigger
Not implemented in this spec. Future spec: AI narrative generation reads character sheet context.

### Context sent to Ollama
Future `GET /api/campaigns/{id}/context` will include:

```
For each accepted player in campaign:
  Player {DiscordUsername} is playing {CharacterSheet.Name} — a level {Level} {Race} {Class}.
  Backstory: {Backstory}
  Personality: {PersonalityTraits}
  Ideals: {Ideals}
  Bonds: {Bonds}
  Flaws: {Flaws}
  Ability Scores: STR {Strength} ({modifier}), DEX {Dexterity} ({modifier}), ...
  Current HP: {CurrentHitPoints}/{MaxHitPoints}
  AC: {ArmorClass}
  Equipment: {Equipment.Join(", ")}
  Known Spells: {KnownSpells.Join(", ")}
```

This context is appended to the Ollama system prompt so the AI knows:
- Each player's capabilities (ability scores, skills, spells)
- Character motivations and personality (backstory, ideals, flaws)
- Current state (HP, equipment)

### Expected behaviour
The AI will:
- Address characters by name
- Personalize narrative based on backstory and personality
- Adjudicate skill checks using ability modifiers
- Track HP during combat (DM updates via HpTracker, AI reads current state)
- Suggest actions aligned with character ideals/bonds

### Edge cases in AI behaviour
- **Empty backstory**: AI generates generic narrative without character-specific hooks
- **HP at 0**: AI should narrate character unconsciousness/death (future: death saving throws)
- **Missing spell slots**: AI assumes unlimited casting (future spec will track slots)

---

## Test Scenarios *(Danny)* ⚠️ COMPLETE BEFORE IMPLEMENTATION

> **TDD Gate:** Danny writes failing tests from this section before any implementation begins.
> This section must be approved by The Doctor before any code is written.

### Happy path

1. **Given** a player has accepted enrollment in a campaign and has no character sheet  
   **When** the player runs `/character create` and completes both modal steps (Name="Lyra", Race="Elf", Class="Wizard", Level=5, Backstory="...", STR=8, DEX=16, CON=12, INT=18, WIS=14, CHA=10)  
   **Then** a CharacterSheet entity is created with AbilityScores value object, default HP=10/10, AC=10, Speed=30, and the bot replies with an embed showing character summary with ability modifiers

2. **Given** a character sheet exists for PlayerCharacter ID xyz  
   **When** GET /api/characters/xyz/sheet is called  
   **Then** the API returns 200 OK with full character sheet including ability scores, proficiencies, equipment, and backstory

3. **Given** a character sheet exists with CurrentHitPoints=28, MaxHitPoints=28  
   **When** the DM calls PATCH /api/characters/{id}/sheet/hp with currentHitPoints=18 (took 10 damage)  
   **Then** the character sheet updates to CurrentHitPoints=18, LastUpdated timestamp updates, and the API returns 200 OK

4. **Given** a character sheet exists with Level=4, ExperiencePoints=2700  
   **When** the DM calls PATCH /api/characters/{id}/sheet/level with newLevel=5, newExperiencePoints=6500  
   **Then** the character sheet updates to Level=5, ExperiencePoints=6500, and the API returns 200 OK

5. **Given** a player has a character sheet in campaign X  
   **When** the player runs `/character sheet` in Discord  
   **Then** the bot displays an embed with character name, level, race, class, HP, AC, ability scores with modifiers, and equipment list

### Edge cases

1. **Given** a character sheet has CurrentHitPoints=5  
   **When** the DM calls PATCH /hp with currentHitPoints=0 (character drops to 0 HP)  
   **Then** the update succeeds and CurrentHitPoints=0 (character is unconscious but record persists)

2. **Given** a character sheet has MaxHitPoints=30, CurrentHitPoints=25  
   **When** the DM calls PATCH /hp with currentHitPoints=35 (overheal attempt)  
   **Then** the API returns 400 Bad Request with message "Current HP cannot exceed Max HP."

3. **Given** an AbilityScore value of 20  
   **When** the modifier is calculated  
   **Then** `GetModifier(20)` returns +5 (correct floor division: (20-10)/2 = 5)

4. **Given** an AbilityScore value of 7  
   **When** the modifier is calculated  
   **Then** `GetModifier(7)` returns -2 (correct floor division: (7-10)/2 = -1.5 → -2)

### Error / failure cases

1. **Given** a player tries to run `/character create` but is not enrolled in any campaign  
   **When** the bot processes the command  
   **Then** the bot replies with an ephemeral error "You are not enrolled in any active campaign."

2. **Given** a character sheet already exists for PlayerCharacter ID xyz  
   **When** POST /api/characters/xyz/sheet is called  
   **Then** the API returns 409 Conflict with message "Character sheet already exists for this player."

3. **Given** a character sheet create request with Strength=35 (out of range)  
   **When** POST /api/characters/{id}/sheet is called  
   **Then** the API returns 400 Bad Request with message "Ability scores must be between 1 and 30."

4. **Given** a character sheet create request with Level=25 (out of range)  
   **When** POST /api/characters/{id}/sheet is called  
   **Then** the API returns 400 Bad Request with message "Level must be between 1 and 20."

5. **Given** a player tries to update another player's character sheet via `/character update`  
   **When** the bot validates the command  
   **Then** the bot replies with an ephemeral error "You can only update your own character sheet."

---

## Acceptance Criteria

### Functional
- [ ] Discord slash command `/character create` triggers multi-step modal flow (2 modals: step 1 with 5 fields, step 2 with 6 ability scores)
- [ ] Character sheet creation validates: ability scores 1–30, level 1–20, all required fields present
- [ ] `/character sheet` displays character summary as Discord embed with ability modifiers calculated
- [ ] `/character update` allows player to update specific fields (DM can update any player's sheet)
- [ ] Management UI CharacterSheetEditor modal has tabbed sections for all character sheet fields
- [ ] HpTracker component allows real-time HP adjustment with +/- buttons, calls PATCH /hp immediately
- [ ] AbilityScores value object stored as owned entity in EF Core (6 separate columns with `AbilityScores_` prefix)
- [ ] DM can view all player character sheets in read-only mode in campaign Players tab

### Non-functional
- [ ] API endpoints respond within 200 ms under normal load
- [ ] Ability score modifiers calculated correctly using floor division: `(score - 10) / 2`
- [ ] EF Core owned entity configuration maps `AbilityScores` value object to 6 table columns
- [ ] Arrays (equipment, spells, proficiencies) stored as JSON text in Postgres, deserialized by EF Core
- [ ] Blazor UI uses `var(--color-*)` for HP bar color gradient based on HP percentage
- [ ] All CSS uses custom properties — no hardcoded colors or sizes

---

## Agent Work Breakdown

| Agent | Task | Depends On |
|---|---|---|
| The Doctor | Approve spec | — |
| Danny | Write failing tests from Test Scenarios (unit tests for AbilityScores modifier calculation, integration tests for API, bot interaction tests for multi-step modal) | Spec approved |
| Rory | Implement `CharacterSheet` entity, `AbilityScores` value object, `ICharacterSheetRepository` interface, command handlers in Core | Danny's tests |
| Rory | Implement EF Core repository with owned entity configuration for `AbilityScores`, migration `AddCharacterSheetsTable`, API endpoints | Core entities |
| Rory | Implement Discord.Net multi-step modal flow for `/character create`, `/character sheet` embed display, `/character update` | API + Bot host |
| Clara | Implement Blazor components: `CharacterSheetSummary`, `CharacterSheetEditor`, `AbilityScoresGrid`, `HpTracker` | Rory's API |
| Danny | Confirm all tests pass (unit tests for value object, integration tests for API CRUD, bot modal interaction tests, bUnit UI tests for HpTracker) | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] `CharacterSheet` entity defined in `DungeonMaster.Core` with no external dependencies
- [ ] `AbilityScores` value object defined as immutable record with computed modifier properties
- [ ] `ICharacterSheetRepository` interface defined in `DungeonMaster.Core`
- [ ] EF Core migration `AddCharacterSheetsTable` created with owned entity configuration for `AbilityScores`
- [ ] Unique constraint enforces one character sheet per PlayerCharacter
- [ ] Discord multi-step modal flow (2 modals) implemented with field validation
- [ ] Ability score modifiers calculated correctly in both API and Discord embed display
- [ ] Blazor components use code-behind pattern (`.razor` + `.razor.cs`) — no C# in `.razor` files
- [ ] CSS uses custom properties only (`var(--...)`) — no inline styles
- [ ] GitHub issue [#9](https://github.com/becauseimclever/DungeonMaster/issues/9) closed and linked to merged PR

---

## Deployment Notes *(River)*

### New environment variables
N/A — no new environment variables for this spec.

### Docker / Compose changes
N/A — no Docker changes for this spec.

### Migration strategy
- Migration `AddCharacterSheetsTable` will be applied automatically on container startup via EF Core migration runner.
- No data backfill required (new table).
- Rollback: Drop `CharacterSheets` table if migration needs to be reverted (no dependent tables).
