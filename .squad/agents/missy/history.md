# Missy — History

## Core Context

**Project:** DungeonMaster  
**Owner:** Fortinbra  
**My role:** AI/NLP Engineer — Ollama integration, narrative engine, Dungeon Master AI

## Learnings

### 2026-04-05 — Project Inception

- Ollama runs on the host PC (not in Docker). Base URL via `OLLAMA_BASE_URL` env var (default: `http://localhost:11434`).
- I own the full NLP pipeline: player Discord input → story context assembly → Ollama prompt → response parsing → Discord-formatted narrative.
- Rory owns the transport/HTTP layer setup; I own the prompt strategy and NLP logic on top.
- Key interfaces (in `DungeonMaster.Core`): `INarrativeEngine`, `IStoryEngine`, `INarrativePromptBuilder`, `IConversationContext`.
- **No hardcoded prompts in business logic** — prompts are strategy objects or loaded from config.
- Context window management is explicit — I track what narrative state gets passed per request. Ollama doesn't maintain session state between calls.
- The bot is the Dungeon Master for stories set in **Gallanthia** — a fantasy world. Tone: epic, responsive, consistent lore.
- Testing: prompt snapshot tests with stub Ollama responses. Danny gates quality.
- Fortinbra's goal: a Discord bot that feels like a real, engaging DM — natural language, in-character, reactive to player choices.
