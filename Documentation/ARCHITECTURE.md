# Technical Architecture — BD MINI WARRIORS

## Platform baseline
- Unity 6.7 LTS (use the newest installed compatible patch; verify through Unity Hub).
- Android, landscape, C#, Unity 2D Universal Render Pipeline (URP 2D).
- Primary gameplay is a 2D side-scrolling arena shooter with original art and level design.

## Runtime layers
1. **Bootstrap / Application** — startup, service composition, scene flow, app pause/resume.
2. **Presentation** — menus, HUD, character selection, lobby, map selection, accessibility and localization.
3. **Gameplay domain** — character stats, movement, weapons, projectiles, damage, health, pickups, match rules and scoring. Keep domain rules independent from transport APIs.
4. **World** — tilemaps, platforms, hazards, interactive props, parallax layers, camera and spawn points.
5. **AI** — finite-state or behaviour-tree agents: patrol, detect, approach, seek cover, attack, retreat, flank and boss patterns.
6. **Session abstraction** — `OfflineSession` and `LanSession` implement the same session-facing gameplay contracts.
7. **Networking** — Netcode for GameObjects (NGO) with Unity Transport. Host-authoritative simulation for LAN.
8. **Persistence** — versioned local JSON save, safe write/backup, settings and progression.
9. **Audio/localization** — bundled Bangla/English clips, music, SFX, subtitles and mixer groups.

## Suggested code boundaries
- `Core`: bootstrap, scene flow, game rules, service interfaces.
- `Characters`: character definitions, controller, movement state, animation bridge.
- `Combat`: hit resolution, health, damage, pickups and match scoring.
- `Weapons`: weapon definitions, firing, reload, ammo, projectiles and grenade logic.
- `AI`: perception, navigation/platform decisions, combat state machine, difficulty tuning.
- `Maps`: map definitions, map loading, spawn points and map-specific interactables.
- `Multiplayer`: lobby, discovery, transport setup, network player, replicated state, host validation.
- `UI`: menus, HUD, lobby and responsive layout.
- `Audio`: audio service, voice banks, mixer and ambience.
- `SaveSystem`: schema version, local profile, settings and progression.
- `Localization`: stable string keys and Bangla/English tables.

## Design principles
- Data-driven content through ScriptableObjects.
- Composition over giant manager classes.
- Keep gameplay domain code transport-agnostic; add a network authority adapter.
- No single scene should own all systems. Use a small persistent bootstrap and explicit gameplay scene lifecycle.
- Use object pooling for bullets, shells, hit effects, particles and frequently spawned AI.
- Avoid per-frame allocations and expensive LINQ in hot gameplay/network loops.
- Use sprite atlases, consistent Pixels Per Unit, sorting layers and explicit collision layers.
- Use async scene loading only where it improves loading experience; do not over-engineer Addressables prematurely.

## Scene plan
- `Boot`: bootstrap, settings, local save and service composition.
- `MainMenu`: mode selection, profile panel and settings entry.
- `CharacterSelect`: all nine playable characters.
- `LanLobby`: host/join, room details, six slots, ready states and map/mode selection.
- `Gameplay`: loaded map + match systems.
- `Results`: match summary, rewards and rematch.
Create scenes in Unity Editor; do not hand-write invalid empty scene files.

## Unity package approach
Install compatible stable versions through Package Manager for the actual installed Editor:
- Universal Render Pipeline (2D Renderer)
- Input System
- 2D Animation (if skeletal rigging is used)
- 2D Tilemap Editor / relevant 2D tools
- Netcode for GameObjects
- Unity Transport
- Test Framework and Multiplayer Play Mode / Multiplayer Tools for development where compatible
Do not blindly pin outdated versions. Record resolved versions in `Packages/manifest.json` and `packages-lock.json` after Unity resolves them.

## Initial target configuration
- Android package ID: `com.bdmini.warriors`
- Display name: `BD MINI WARRIORS`
- Landscape left/right
- Target 60 FPS on supported devices, with a configurable 30 FPS fallback
- Minimum six-player LAN human capacity including host
- No arbitrary APK MB cap
