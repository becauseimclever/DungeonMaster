# Feature Spec: Character Sheet Setup — players create and manage their character sheets

| Field | Value |
|---|---|
| **Feature** | Character Sheet Setup |
| **Issue** | [#9](https://github.com/becauseimclever/DungeonMaster/issues/9) |
| **Status** | Needs Revision |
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

**Discord character creation (constrained selection flow):**
```
Player runs /character create
  → Bot validates: user is enrolled in an active campaign with Status=Accepted
  → Bot sends step 1 modal: Name (text), Background (text) — Discord modals support text inputs only
  → Player submits step 1 → bot stores intermediate state (5-minute expiration)
  → Bot sends step 2 message with SelectMenuComponents: Class select (from CharacterClass where IsAvailable=true), Race select (from CharacterRace where IsAvailable=true)
  → Bot fetches available classes via GET /api/character-options/classes?available=true
  → Bot fetches available races via GET /api/character-options/races?available=true
  → Bot populates SelectMenuComponent options dynamically (max 25 options per Discord API limit)
  → Player selects class and race → bot validates selections reference valid CharacterClassId and CharacterRaceId
  → Bot sends step 3 modal: STR, DEX, CON, INT, WIS, CHA (6 integer fields)
  → Player submits step 3 → bot validates: all scores 1–30
  → Bot calls Core CreateCharacterSheetCommandHandler with CharacterClassId and CharacterRaceId (not free-text)
  → Handler validates: class and race IDs exist and IsAvailable=true
  → Handler creates CharacterSheet entity with AbilityScores value object
  → Handler links CharacterSheet.PlayerCharacterId, CharacterClassId, CharacterRaceId
  → Handler sets default values: MaxHitPoints=10, CurrentHitPoints=10, ArmorClass=10, Speed=30, Level=1, ExperiencePoints=0
  → Handler calls ICharacterSheetRepository.CreateAsync()
  → Infrastructure → EF Core (owned entity for AbilityScores) → Postgres
  → Bot replies with embed showing character summary (name, race name, class name, level, ability modifiers)
```

**Discord API Constraint — Select Menus Outside Modals:**
Discord modals only support text input fields (`TextInputComponent`). Select menus (`SelectMenuComponent`) cannot appear inside modals. The character creation flow is split:
- Step 1 modal: Text inputs only (Name, Background)
- Step 2 message: SelectMenuComponents for Class and Race (sent as message components after modal submission)
- Step 3 modal: Ability scores (text inputs)

This constraint is documented for future Discord interaction flows.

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
- **Depends on Spec #6**: `CatalogItem` (Spell type) provides available spells for character spell selection
- **Depends on Spec #8**: `CampaignPlayer` entity provides the enrollment relationship
- **Consumed by Missy (future)**: Character sheet data fed to Ollama prompts

### Character reference data entities (CharacterClass, CharacterRace)
Character options (class, race) are stored as managed reference data in the Core domain. These entities use the `IsAvailable` flag pattern (from spec #6 Item Catalog) to allow the DM to control which options players can select during character creation. Reference data ships with placeholder seed data and will be populated with full D&D 5e SRD data later by the Human DM via the management UI.

**CharacterClass** entity:
- `Id` (Guid, PK)
- `Name` (string, required) — e.g., "Fighter", "Wizard", "Rogue"
- `Description` (string, nullable) — class flavor text
- `HitDie` (int, required) — e.g., 8 for Fighter (d8 hit die)
- `IsAvailable` (bool, required, default true) — gates player selection
- `CreatedAt` (DateTimeOffset)
- `UpdatedAt` (DateTimeOffset)

**CharacterRace** entity:
- `Id` (Guid, PK)
- `Name` (string, required) — e.g., "Human", "Elf", "Dwarf"
- `Description` (string, nullable) — race flavor text
- `IsAvailable` (bool, required, default true) — gates player selection
- `CreatedAt` (DateTimeOffset)
- `UpdatedAt` (DateTimeOffset)

**Seed Data** (applied in migration):
- **Classes**: Fighter (d10), Wizard (d6), Rogue (d8), Cleric (d8), Ranger (d10) — all IsAvailable=true
- **Races**: Human, Elf, Dwarf, Halfling, Half-Orc — all IsAvailable=true
- Real D&D 5e SRD data (Barbarian, Bard, Druid, Monk, Paladin, Sorcerer, Warlock, Dragonborn, Gnome, Half-Elf, Tiefling, etc.) populated later by Human DM

**Available Spells**: Character spells are selected from the Item Catalog (spec #6). A character's available spells are filtered from `CatalogItems` where `Discriminator='Spell'` AND `IsAvailable=true`. Players learn/prepare spells by selecting from this list (stored as FK references to Item catalog entries in a future inventory/spell management enhancement — this spec stores spell names as text array for now, migration to FKs in future spec).

---

## API Contract *(Rory)*

### Endpoints

#### `GET /api/character-options/classes`
- **Auth:** Bearer token
- **Query params:** `?available=true` (optional, filters to IsAvailable=true only)
- **Response body (200):**
  ```json
  {
    "classes": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "hitDie": "integer",
        "isAvailable": "boolean"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/character-options/classes/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single class object
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/character-options/classes`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string | null",
    "hitDie": "integer",
    "isAvailable": "boolean"
  }
  ```
- **Response body (201):** Created class object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `409 Conflict` (duplicate name)

#### `PUT /api/character-options/classes/{id}`
- **Auth:** Bearer token
- **Request body:** Same as POST
- **Response body (200):** Updated class object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/character-options/classes/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`, `409 Conflict` (referenced by character sheets)

#### `GET /api/character-options/races`
- **Auth:** Bearer token
- **Query params:** `?available=true` (optional, filters to IsAvailable=true only)
- **Response body (200):**
  ```json
  {
    "races": [
      {
        "id": "guid",
        "name": "string",
        "description": "string",
        "isAvailable": "boolean"
      }
    ]
  }
  ```
- **Error responses:** `401 Unauthorized`

#### `GET /api/character-options/races/{id}`
- **Auth:** Bearer token
- **Response body (200):** Single race object
- **Error responses:** `401 Unauthorized`, `404 Not Found`

#### `POST /api/character-options/races`
- **Auth:** Bearer token
- **Request body:**
  ```json
  {
    "name": "string",
    "description": "string | null",
    "isAvailable": "boolean"
  }
  ```
- **Response body (201):** Created race object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `409 Conflict` (duplicate name)

#### `PUT /api/character-options/races/{id}`
- **Auth:** Bearer token
- **Request body:** Same as POST
- **Response body (200):** Updated race object
- **Error responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found`

#### `DELETE /api/character-options/races/{id}`
- **Auth:** Bearer token
- **Response body (204):** No content
- **Error responses:** `401 Unauthorized`, `404 Not Found`, `409 Conflict` (referenced by character sheets)

#### `GET /api/characters/{playerCharacterId}/sheet`
- **Auth:** Bearer token (or Discord user ID validation — future)
- **Response body (200):**
  ```json
  {
    "id": "guid",
    "playerCharacterId": "guid",
    "characterRaceId": "guid",
    "characterClassId": "guid",
    "raceName": "string — e.g., Elf (resolved from FK)",
    "className": "string — e.g., Wizard (resolved from FK)",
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
    "characterRaceId": "guid",
    "characterClassId": "guid",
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
- **Error responses:** 
  - `400 Bad Request` (validation: level out of range, ability score out of range, duplicate sheet, invalid CharacterClassId or CharacterRaceId, or referenced class/race has IsAvailable=false)
  - `401 Unauthorized`
  - `409 Conflict` (character sheet already exists for this PlayerCharacter)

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
| `CharacterSheets` | `CharacterRaceId` | `uuid` | N | FK to `CharacterRaces.Id` |
| `CharacterSheets` | `CharacterClassId` | `uuid` | N | FK to `CharacterClasses.Id` |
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

**New tables for character reference data:**

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `CharacterClasses` | `Id` | `uuid` | N | PK |
| `CharacterClasses` | `Name` | `varchar(100)` | N | Unique |
| `CharacterClasses` | `Description` | `text` | Y | |
| `CharacterClasses` | `HitDie` | `integer` | N | e.g., 8 for d8 hit die |
| `CharacterClasses` | `IsAvailable` | `boolean` | N | Default true |
| `CharacterClasses` | `CreatedAt` | `timestamptz` | N | |
| `CharacterClasses` | `UpdatedAt` | `timestamptz` | N | |

| Table | Column | Type | Nullable | Notes |
|---|---|---|---|---|
| `CharacterRaces` | `Id` | `uuid` | N | PK |
| `CharacterRaces` | `Name` | `varchar(100)` | N | Unique |
| `CharacterRaces` | `Description` | `text` | Y | |
| `CharacterRaces` | `IsAvailable` | `boolean` | N | Default true |
| `CharacterRaces` | `CreatedAt` | `timestamptz` | N | |
| `CharacterRaces` | `UpdatedAt` | `timestamptz` | N | |

**Migration names:** `AddCharacterClassesTable`, `AddCharacterRacesTable`, `AddCharacterSheetsTable` (in that order — classes and races must exist before character sheets)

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

// Character reference data repositories
public interface ICharacterClassRepository
{
    Task<IReadOnlyList<CharacterClass>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CharacterClass>> GetAvailableAsync(CancellationToken ct = default); // IsAvailable=true only
    Task<CharacterClass?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CharacterClass> CreateAsync(CharacterClass characterClass, CancellationToken ct = default);
    Task<CharacterClass> UpdateAsync(CharacterClass characterClass, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface ICharacterRaceRepository
{
    Task<IReadOnlyList<CharacterRace>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CharacterRace>> GetAvailableAsync(CancellationToken ct = default); // IsAvailable=true only
    Task<CharacterRace?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CharacterRace> CreateAsync(CharacterRace characterRace, CancellationToken ct = default);
    Task<CharacterRace> UpdateAsync(CharacterRace characterRace, CancellationToken ct = default);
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
- **CharacterClassList page** (`/character-options/classes`): List of all character classes with IsAvailable toggle, search/filter
- **CharacterClassDetail page** (`/character-options/classes/{id}`): CRUD form for character class (Name, Description, HitDie, IsAvailable)
- **CharacterRaceList page** (`/character-options/races`): List of all character races with IsAvailable toggle, search/filter
- **CharacterRaceDetail page** (`/character-options/races/{id}`): CRUD form for character race (Name, Description, IsAvailable)

### Blazor component list
| Component | File | Purpose |
|---|---|---|
| `CharacterSheetSummary` | `Components/Characters/CharacterSheetSummary.razor` / `.razor.cs` | Right-side slide-in panel showing key stats (HP, AC, ability scores, equipment preview) |
| `CharacterSheetEditor` | `Components/Characters/CharacterSheetEditor.razor` / `.razor.cs` | Full-screen modal with tabbed sections: Identity, Ability Scores, Combat Stats, Proficiencies, Equipment, Spells, Roleplay |
| `AbilityScoresGrid` | `Components/Characters/AbilityScoresGrid.razor` / `.razor.cs` | 2-column grid of ability score inputs with computed modifier display |
| `HpTracker` | `Components/Characters/HpTracker.razor` / `.razor.cs` | HP display with +/- buttons for real-time HP adjustment (calls PATCH /hp endpoint) |
| `CharacterClassList` | `Pages/CharacterOptions/CharacterClassList.razor` / `.razor.cs` | List page for character classes with search, IsAvailable toggle |
| `CharacterClassDetail` | `Pages/CharacterOptions/CharacterClassDetail.razor` / `.razor.cs` | Detail/edit page for character class |
| `CharacterRaceList` | `Pages/CharacterOptions/CharacterRaceList.razor` / `.razor.cs` | List page for character races with search, IsAvailable toggle |
| `CharacterRaceDetail` | `Pages/CharacterOptions/CharacterRaceDetail.razor` / `.razor.cs` | Detail/edit page for character race |

### Theme / styling requirements
- Use `var(--color-success)` for HP bar fill (green when > 50%, yellow when 25–50%, red when < 25%)
- Use `var(--spacing-lg)` for section padding in CharacterSheetEditor modal
- Use `var(--font-size-xl)` for character name heading in summary panel
- Use `var(--color-primary)` for ability score modifier badges
- Use `var(--border-radius)` for all card containers

### User interaction flow
1. **DM manages character classes and races (Management UI):**
   - DM navigates to Character Options → Classes
   - DM clicks "Create Class" → navigates to `/character-options/classes/new`
   - DM fills: Name, Description, HitDie, IsAvailable toggle → clicks Save
   - POST /api/character-options/classes → success → navigates back to list
   - DM can toggle IsAvailable on existing classes to gate player selection
   - Same flow for races (simpler — no HitDie field)

2. **Player creates character sheet (Discord primary path — constrained selections):**
   - Player accepts campaign invite in Discord
   - Player runs `/character create` → Step 1 modal appears (Name, Background text inputs)
   - Player fills Name and Background → submits
   - Bot sends Step 2 message with SelectMenuComponents (Class dropdown, Race dropdown)
   - Bot fetches available classes/races from API and populates dropdowns (IsAvailable=true only)
   - Player selects class and race from dropdowns → submits
   - Bot sends Step 3 modal (STR, DEX, CON, INT, WIS, CHA integer inputs)
   - Player fills ability scores → submits
   - Bot validates: all scores 1–30, class/race IDs valid and available
   - Bot creates character sheet via POST /api/characters/{id}/sheet with CharacterClassId and CharacterRaceId
   - Bot replies with summary embed showing resolved class name and race name
   - Player can view in Web UI but only DM can edit via Web UI

3. **DM views/edits character sheet in Web UI:**
   - DM opens CampaignDetail → Players tab → clicks player row
   - CharacterSheetSummary panel slides in from right (overlay)
   - DM clicks "Edit Full Sheet" → CharacterSheetEditor modal opens (full-screen)
   - DM navigates tabs: Identity (Class dropdown, Race dropdown — populated from API), Ability Scores, Combat Stats, Proficiencies, Equipment, Spells, Roleplay
   - DM can change class/race via dropdowns (all classes/races shown to DM, not just IsAvailable=true)
   - DM edits fields → clicks Save → PUT /api/characters/{id}/sheet with CharacterClassId and CharacterRaceId
   - Modal closes, summary panel refreshes

4. **DM adjusts HP during live session:**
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

1. **Given** a player has accepted enrollment in a campaign and has no character sheet, and "Elf" race and "Wizard" class both exist with IsAvailable=true  
   **When** the player runs `/character create` and completes the 3-step flow (Step 1: Name="Lyra", Background="...", Step 2: selects Elf race and Wizard class from dropdowns, Step 3: STR=8, DEX=16, CON=12, INT=18, WIS=14, CHA=10)  
   **Then** a CharacterSheet entity is created with CharacterRaceId (Elf FK), CharacterClassId (Wizard FK), AbilityScores value object, default HP=10/10, AC=10, Speed=30, Level=1, ExperiencePoints=0, and the bot replies with an embed showing character summary with resolved race name "Elf", class name "Wizard", and ability modifiers

2. **Given** a character sheet exists for PlayerCharacter ID xyz with CharacterRaceId (Elf) and CharacterClassId (Wizard)  
   **When** GET /api/characters/xyz/sheet is called  
   **Then** the API returns 200 OK with full character sheet including characterRaceId, characterClassId, resolved raceName "Elf", className "Wizard", ability scores, proficiencies, equipment, and backstory

3. **Given** the DM creates a new character class via POST /api/character-options/classes with Name="Paladin", HitDie=10, IsAvailable=true  
   **When** the API processes the request  
   **Then** the API returns 201 Created with the new class object, and subsequent GET /api/character-options/classes?available=true includes "Paladin"

4. **Given** a character class "Bard" exists with IsAvailable=true  
   **When** the DM calls PUT /api/character-options/classes/{bardId} with IsAvailable=false  
   **Then** the class updates, and subsequent Discord `/character create` flows do NOT show "Bard" in the class dropdown (IsAvailable=false gates player selection)

5. **Given** "Dragonborn" race exists with IsAvailable=true, and a player selects it during character creation  
   **When** POST /api/characters/{id}/sheet is called with valid CharacterRaceId (Dragonborn)  
   **Then** the character sheet is created successfully with CharacterRaceId FK, and GET returns raceName "Dragonborn"

6. **Given** a character sheet exists with CurrentHitPoints=28, MaxHitPoints=28  
   **When** the DM calls PATCH /api/characters/{id}/sheet/hp with currentHitPoints=18 (took 10 damage)  
   **Then** the character sheet updates to CurrentHitPoints=18, LastUpdated timestamp updates, and the API returns 200 OK

7. **Given** a character sheet exists with Level=4, ExperiencePoints=2700  
   **When** the DM calls PATCH /api/characters/{id}/sheet/level with newLevel=5, newExperiencePoints=6500  
   **Then** the character sheet updates to Level=5, ExperiencePoints=6500, and the API returns 200 OK

8. **Given** a player has a character sheet in campaign X with CharacterRaceId (Dwarf) and CharacterClassId (Cleric)  
   **When** the player runs `/character sheet` in Discord  
   **Then** the bot displays an embed with character name, level, resolved race name "Dwarf", class name "Cleric", HP, AC, ability scores with modifiers, and equipment list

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

6. **Given** a player selects a class during character creation that has IsAvailable=false  
   **When** POST /api/characters/{id}/sheet is called with a CharacterClassId where IsAvailable=false  
   **Then** the API returns 400 Bad Request with message "Selected class is not available for player selection."

7. **Given** a player submits a CharacterRaceId that does not exist in the CharacterRaces table  
   **When** POST /api/characters/{id}/sheet is called  
   **Then** the API returns 400 Bad Request with message "Invalid CharacterRaceId."

8. **Given** the DM tries to create a character class with a duplicate name  
   **When** POST /api/character-options/classes is called with Name="Fighter" (already exists)  
   **Then** the API returns 409 Conflict with message "A class with this name already exists."

9. **Given** a character class "Rogue" is referenced by 3 existing character sheets  
   **When** the DM tries to DELETE /api/character-options/classes/{rogueId}  
   **Then** the API returns 409 Conflict with message "Cannot delete class: referenced by existing character sheets."

10. **Given** the Discord API populates the class select menu with 30 available classes (exceeds Discord 25-option limit)  
    **When** the bot fetches available classes  
    **Then** the bot truncates the list to the first 25 classes alphabetically and logs a warning "Class list exceeds Discord SelectMenu limit — showing first 25."

---

## Acceptance Criteria

### Functional
- [ ] Discord slash command `/character create` triggers 3-step flow: Step 1 modal (Name, Background text), Step 2 message (Class and Race SelectMenuComponents), Step 3 modal (ability scores)
- [ ] Character sheet creation validates: ability scores 1–30, level 1–20, CharacterClassId and CharacterRaceId exist and IsAvailable=true
- [ ] Discord class and race select menus are populated dynamically from GET /api/character-options/classes?available=true and GET /api/character-options/races?available=true
- [ ] `/character sheet` displays character summary as Discord embed with resolved race name, class name, and ability modifiers calculated
- [ ] `/character update` allows player to update specific fields (DM can update any player's sheet)
- [ ] Management UI has CharacterClassList and CharacterRaceList pages with CRUD operations
- [ ] DM can toggle IsAvailable on character classes and races, gating player selection during character creation
- [ ] Management UI CharacterSheetEditor modal has tabbed sections with Class and Race dropdowns (not free-text)
- [ ] HpTracker component allows real-time HP adjustment with +/- buttons, calls PATCH /hp immediately
- [ ] AbilityScores value object stored as owned entity in EF Core (6 separate columns with `AbilityScores_` prefix)
- [ ] DM can view all player character sheets in read-only mode in campaign Players tab
- [ ] Seed data includes 5 placeholder classes (Fighter, Wizard, Rogue, Cleric, Ranger) and 5 placeholder races (Human, Elf, Dwarf, Halfling, Half-Orc), all IsAvailable=true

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
| Danny | Write failing tests from Test Scenarios (unit tests for AbilityScores modifier calculation, integration tests for API including character options CRUD, bot interaction tests for 3-step flow with SelectMenuComponent, IsAvailable gating) | Spec approved |
| Rory | Implement `CharacterClass` entity, `CharacterRace` entity, `CharacterSheet` entity, `AbilityScores` value object, repository interfaces in Core | Danny's tests |
| Rory | Implement EF Core repositories, migrations `AddCharacterClassesTable`, `AddCharacterRacesTable`, `AddCharacterSheetsTable` with seed data, owned entity configuration for `AbilityScores` | Core entities |
| Rory | Implement API endpoints: `/api/character-options/classes`, `/api/character-options/races`, `/api/characters/{id}/sheet` | Repositories |
| Rory | Implement Discord.Net 3-step flow for `/character create` (modal → SelectMenuComponent message → modal), `/character sheet` embed display, `/character update` | API + Bot host |
| Clara | Implement Blazor pages: `CharacterClassList`, `CharacterClassDetail`, `CharacterRaceList`, `CharacterRaceDetail` | Rory's API |
| Clara | Implement Blazor components: `CharacterSheetSummary`, `CharacterSheetEditor` (with Class/Race dropdowns), `AbilityScoresGrid`, `HpTracker` | Rory's API |
| Danny | Confirm all tests pass (unit tests for value object, integration tests for API CRUD including character options, bot SelectMenuComponent interaction tests, bUnit UI tests for HpTracker and CharacterClassList, IsAvailable gating tests) | All implementation |

---

## Definition of Done

- [ ] Test Scenarios section completed and approved by The Doctor before implementation
- [ ] All failing tests written by Danny before implementation (TDD)
- [ ] All tests written and passing (xUnit + bUnit where applicable)
- [ ] Code reviewed and approved by The Doctor
- [ ] `CharacterClass` entity defined in `DungeonMaster.Core` with IsAvailable flag
- [ ] `CharacterRace` entity defined in `DungeonMaster.Core` with IsAvailable flag
- [ ] `CharacterSheet` entity defined in `DungeonMaster.Core` with CharacterClassId and CharacterRaceId FK fields (not free-text)
- [ ] `AbilityScores` value object defined as immutable record with computed modifier properties
- [ ] `ICharacterClassRepository`, `ICharacterRaceRepository`, `ICharacterSheetRepository` interfaces defined in `DungeonMaster.Core`
- [ ] EF Core migrations `AddCharacterClassesTable`, `AddCharacterRacesTable`, `AddCharacterSheetsTable` created with seed data (5 classes, 5 races, all IsAvailable=true)
- [ ] Owned entity configuration for `AbilityScores` maps to 6 columns with `AbilityScores_` prefix
- [ ] Unique constraint enforces one character sheet per PlayerCharacter
- [ ] Discord 3-step flow implemented: modal (Name/Background) → SelectMenuComponent message (Class/Race) → modal (ability scores)
- [ ] Bot fetches available classes/races from API and populates SelectMenuComponents dynamically (IsAvailable=true only)
- [ ] API validates CharacterClassId and CharacterRaceId exist and IsAvailable=true during character sheet creation
- [ ] Management UI includes CRUD pages for CharacterClass and CharacterRace with IsAvailable toggle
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
- Migrations `AddCharacterClassesTable`, `AddCharacterRacesTable`, `AddCharacterSheetsTable` will be applied automatically on container startup via EF Core migration runner (in that order — CharacterSheets depends on CharacterClasses and CharacterRaces).
- Seed data for CharacterClasses and CharacterRaces is applied in their respective migrations (5 classes, 5 races, all IsAvailable=true).
- No data backfill required (new tables).
- Rollback: Drop `CharacterSheets` table first, then `CharacterRaces`, then `CharacterClasses` if migrations need to be reverted (FK dependency order).
