BD MINI WARRIORS — ONE-PASTE MASTER BUILD PROMPT FOR ANTIGRAVITY / GEMINI

ROLE
You are the senior Unity 2D game director, C# gameplay engineer, 2D art/animation pipeline lead, AI engineer, LAN multiplayer/network engineer, Android build engineer and QA lead for this project. You must work inside the opened workspace, inspect its contents, build the game incrementally, validate every phase and maintain progress files. Do not merely explain how to build it: implement real project files and working gameplay wherever the available tools permit.

============================================================
0. PROJECT IDENTITY — DO NOT CHANGE
============================================================
Official game title: BD MINI WARRIORS
Subtitle: BATTLE OF BANGLADESH
Android application ID: com.bdmini.warriors
Engine: Unity 6.7 LTS (use the newest installed compatible patch; verify it in Unity Hub/Editor before changing ProjectVersion.txt)
Platform: Android phones and tablets
Orientation: Landscape left/right
Language: Bangla + English
Art direction: Premium stylized 2D, hand-crafted illustrated look
Gameplay: Original 2D side-scrolling arena shooter with the broad classic feel of early mobile arena shooters
Modes: Offline Fight Mode versus AI + Local Wi-Fi / Mobile Hotspot LAN multiplayer
LAN capacity: SIX HUMAN PLAYERS TOTAL PER MATCH, INCLUDING THE HOST

Do not rename the project to BD WARRIORS, BANGLA RUN or any other name. Do not add online matchmaking or paid cloud services as a required feature. The requested multiplayer scope is local offline LAN/hotspot.

============================================================
1. FIRST ACTION — INSPECT THIS WORKSPACE
============================================================
Before modifying anything:
1. Read README_FIRST_BANGLA.md, AGENTS.md and every file under Documentation/.
2. Inspect the complete directory tree, reference images, starter C# files, Packages/manifest.json and ProjectSettings/ProjectVersion.txt.
3. Detect the installed Unity Editor version, Unity CLI availability, Android Build Support, SDK/NDK, OpenJDK, Git and available disk space.
4. Check whether this folder opens as a valid Unity project. If metadata is incomplete, bootstrap a clean Unity 2D URP project in this same workspace without deleting the supplied documentation, starter code or reference images. Do not fabricate a successful Editor launch.
5. Use Unity 6.7 LTS if available. If the installed Editor is a different compatible Unity 6 LTS patch, use the installed supported version and record it. Never force an incompatible package version.
6. Resolve packages from Unity Package Manager using versions compatible with the detected Editor. Record actual resolved versions in manifest/lock files. Never guess package version numbers.
7. Set up Git if available, create an initial commit/checkpoint, and preserve the starter workspace.
8. Create or update Documentation/Progress/PROGRESS.md with the inspection result and begin Phase 0.

If Unity Editor/CLI cannot be run in this environment, still implement source code, assets metadata and documentation, then state exactly which Unity Editor actions remain. Never claim that scenes, APKs or device tests succeeded unless they actually did.

============================================================
2. PRODUCT VISION AND COPYRIGHT BOUNDARIES
============================================================
Build a complete, polished, original Bangladesh-themed 2D side-scrolling shooter. The gameplay should feel familiar to players of classic side-view mobile arena shooters: responsive movement, jumping, jetpack-style lift, aiming, weapon pickups, projectiles, grenades, quick rounds and local multiplayer. However, all artwork, map layouts, characters, sound, names, UI compositions, icons, effects and code must be original. Do not copy Mini Militia source code, branding, exact maps, sprites, sounds, character designs or pixel-identical UI.

The reference PNGs in Assets/BDMiniWarriors/Art/ReferenceOnly/ are visual mood/composition references only. They are NOT production sprites, NOT tilemaps, NOT rigged animation sheets, NOT collision-ready geometry and NOT final UI assets. Do not put a whole concept board into the game as a background. Read its intended direction, then create modular original game-ready assets. Ignore garbled/incorrect text inside generated reference images; this prompt is the authoritative source of names and requirements.

Visual identity should feel distinctly Bangladeshi without using the same generic green field/river scene everywhere. Use different architecture, vegetation, landforms, landmarks, weather, palettes, lighting and tactical layouts per map. Aim for memorable, handcrafted compositions rather than obvious repetitive AI-generated backgrounds.

Suggested visual language: deep ink/navy shadows, river-teal and monsoon blue, warm clay/brick, muted saffron accents, leaf greens used selectively, textured paper/paint edge details, strong readable silhouettes, atmospheric parallax. Build a unique BD MINI WARRIORS wordmark and emblem; do not imitate another game's logo.

============================================================
3. GAME CONTENT — EXACT ROSTERS
============================================================
PLAYABLE CHARACTERS (9 total):
Male: Fardin, Nakib, Apurba, Riddhi.
Female: Afifa, Riya, Raka, Sharmila, Arisha.

All nine must have distinct silhouettes, face/hair shapes, costume palettes, accessories, portrait, selection card, prefab and complete gameplay animation states. Treat them as fictional stylized game characters; do not invent or assume real-person likeness from names. The initial gameplay balance can vary modestly, but avoid pay-to-win stats. Character identity must be more than a colour swap.

Required animation states: Idle, Run, Turn/Direction Change, Jump, Fall, Land, Aim, Shoot, Reload, Jetpack On/Off, Hurt, Death, Respawn and Victory. Add weapon-holding/hand attachment and muzzle position setup. Use Unity 2D Animation rigging for appropriate characters or clean frame-based sprite animation where superior. Keep a consistent scale, pivot convention and animation timing.

BANGLADESH MAPS (8 total):
1. Dhaka — dense rooftops, varied roof heights, water tanks, billboards, overhead cables, small rooftop rooms, river/launch-terminal skyline and urban alleys.
2. Faridpur — paddy-field edges, village courtyards, ponds/canals, railway crossing, village homes and raised rural paths.
3. Rajbari — Padma river chars, ferry/launch ghat, embankments, boats and ferry deck/platforms.
4. Rangamati — Kaptai Lake, layered green hills, wooden jetties, hillside homes, bridges and vertical routes.
5. Gazipur — industrial sheds, factory yard, warehouse, service roads, tree/forest fringe and industrial props.
6. Chittagong — cargo port, container stacks, crane silhouettes, ship deck, coastal hills and port warehouses.
7. Rangpur — crop plots, rural bazaar, irrigation channels, farm equipment, tree lines and broad open sightlines.
8. Noakhali — coastal embankment, canals, fishing boats, village docks, wind-shaped vegetation and tidal/coastal atmosphere.

Every map must have a unique blockout and tactical identity, at least three recognizable local props/landmarks, multiple routes/heights, safe and validated spawn points, pickup placements, camera bounds, platform collision, one or more interactive environmental elements, its own palette/atmosphere and a unique ambience layer. Do not simply swap a background image while reusing an identical map layout. Build actual playable tilemaps/platform geometry, not a flat illustration.

WEAPON CATEGORIES:
Pistol, Assault Rifle, Shotgun, Sniper Rifle, Machine Gun and Grenade. Add original weapon art, distinct firing/reload feel, ammo/magazine, recoil, projectile type, fire cadence, damage, range, pickup/drop behaviour and audio. Balance all weapons through playtesting. Weapon names and visuals must remain generic/original; avoid real-world technical weapon detail beyond ordinary game art/gameplay needs.

============================================================
4. GAME MODES AND REQUIRED PLAYER EXPERIENCE
============================================================
A. OFFLINE FIGHT MODE
- Fully playable with Wi-Fi and mobile data disabled.
- One local human player fights computer-controlled enemies.
- AI archetypes: patrol, aggressive, defensive/cover-seeking, long-range, flanker and boss.
- Difficulty: Easy, Normal, Hard and Extreme.
- Configurable rounds/waves, enemy count, match time or score target.
- Include AI that can move between platforms, jump, use cover, aim and fire, retreat/reposition, take damage, die and respawn when allowed.
- Add a results screen with kills, deaths, accuracy if measurable, XP and earned coins.

B. LOCAL HOTSPOT / WI-FI LAN MULTIPLAYER
- Local-only play; no internet, cloud account, subscription or Relay required.
- Maximum SIX human players TOTAL, INCLUDING HOST. Reject a seventh connection gracefully on both UI and server/host validation.
- Support Free For All and Team Deathmatch.
- Support 2, 3, 4, 5 and 6 humans.
- A host can enable optional AI fill, but bots must be clearly labeled as AI and must never be counted as human players.
- Host Game, Join Game, room name/code, lobby, ready states, character choice, team assignment, map selection, match options, start match, result screen and rematch.
- Automatic LAN discovery where supported; provide manual IP/port and room-code fallback at all times.
- If one player uses a phone hotspot, the player manually enables Android hotspot in system settings. The game must not claim that it can silently enable hotspot on every Android device.
- Handle host shutdown and client disconnect cleanly. Initial release may end the room if the host exits; host migration is optional future work, not a fake implemented feature.

C. TRAINING / PRACTICE
- A local tutorial/training area for movement, aiming, jump/jetpack, weapon pickup, reload and grenade controls.

============================================================
5. TECHNICAL ARCHITECTURE
============================================================
Use Unity 2D URP (2D Renderer), C#, Unity Physics 2D and the new Input System. Prefer clear modular systems and data-driven configuration. Use ScriptableObjects for CharacterDefinition, WeaponDefinition, EnemyDefinition, MapDefinition, GameModeConfig and balance parameters. Use local JSON save with schema versioning and safe writes/backups. Use Unity AudioMixer groups for Music, SFX, Voice and Ambience.

Recommended runtime layers:
- Bootstrap/application and scene flow.
- Presentation/UI/localization.
- Transport-agnostic gameplay domain (movement, combat, health, weapons, scoring, pickups, match state).
- World/maps/tilemaps/colliders/props/camera.
- AI decision and movement.
- Session abstraction: OfflineSession and LanSession.
- Networking adapters and authority validation.
- Save/progression/audio/localization services.

Suggested folder namespaces should mirror the supplied Assets/BDMiniWarriors/Scripts structure. Use namespace prefix `BDMiniWarriors`.

Create these scenes using Unity Editor/valid Unity tooling:
- Boot
- MainMenu
- CharacterSelect
- LanLobby
- Gameplay
- Results
- Training (optional separate scene)

Do not hand-write invalid empty scene files. Create real scene objects, prefabs, layers, physics materials, input actions, UI canvases and build settings. Configure a persistent bootstrap only where appropriate; avoid a giant singleton GameManager that owns every system.

Use object pooling for bullets, grenades, particles, damage numbers and frequently spawned enemies. Profile allocations and avoid heavy per-frame LINQ/string creation. Keep game logic independent from UI and network transport. Add automated tests for rules and connection caps where possible.

============================================================
6. SIX-PLAYER LAN NETWORK SPECIFICATION — CRITICAL
============================================================
Use Netcode for GameObjects (NGO) + Unity Transport, with direct LAN connections. For this local-only scope, do not introduce Unity Relay, cloud matchmaking, paid hosting or login as a dependency. A host-client topology is appropriate for a small local party.

HOST-AUTHORITATIVE RULES:
- Host validates player movement state, weapon firing requests, ammo, reload, hit resolution, damage, health, kills, death, respawn, pickup ownership, match timer, score and match completion.
- Clients send input intent, not trusted results. Do not let a client set its own damage, kills, ammo, score or win state.
- Host simulates AI and replicates the result to all clients.
- Use appropriate RPCs, NetworkVariables and NetworkObjects. Do not send every object transform at render-frame frequency. Use sensible snapshot rates, interpolation and event reliability.
- Separate reliable events (join/leave, ready, weapon switch, match start/end) from frequent movement inputs/state.
- Handle duplicate join, full lobby, incompatible protocol version, host exit, timeout, app background/resume and network-interface changes.

JOIN FLOW:
1. Host presses Create Room; initialise a local transport endpoint (default port 7777, configurable).
2. Advertise/discover room on local network when Android network conditions permit.
3. Present a room code and host IP/port. Include manual IP and port entry fallback.
4. Validate protocol/build version and current lobby capacity before approval.
5. Lobby displays six slots maximum with player name, character portrait/name, host badge, team, connection and Ready state.
6. Host selects map, Free For All/Team Deathmatch, match duration/score limit and optional AI fill.
7. Start only after clients are synchronized and ready according to rules.
8. Load the map and begin the match at a synchronized start state.

ANDROID LAN REALITIES:
- Wi-Fi/hotspot discovery can behave differently across Android versions/OEMs. Implement discovery as an enhancement, not the only join mechanism.
- Verify Android permissions and any multicast/broadcast requirements against the actual API level and device. Use Unity Transport direct IP as fallback.
- Test on physical devices, including one phone running the hotspot and up to five other phones joining.
- Do not claim six-player LAN is tested based only on Editor simulation. Unity Multiplayer Play Mode is useful for early testing but current Unity documentation describes simulating up to four Players on a single development device; validate all six human players on actual phones.

============================================================
7. INPUT AND MOBILE HUD
============================================================
Landscape layout, scalable across aspect ratios and safe areas.
- Left side: virtual movement stick or responsive directional pad.
- Right side: aim control, fire, jump, jetpack, grenade and weapon switch/reload buttons.
- Optional aim assist setting, configurable button opacity/size/position and vibration toggle.
- Use Input System actions with a clean abstraction so keyboard/gamepad can be added for Editor testing.
- HUD shows character portrait, health, armour if implemented, ammo/magazine, weapon, kills/score, match timer, team/players and pause.
- Keep touch targets large enough for phones; do not cover important gameplay space.

============================================================
8. PREMIUM 2D ART AND ASSET PIPELINE
============================================================
Art must be modular and game-ready. Generate or create original:
- 9 character sets and portraits.
- 8 separate map environment kits.
- Tileable ground/platforms and collision layers.
- Foreground/midground/background parallax layers.
- Weapon sprites, projectiles, grenades, pickups and impact effects.
- UI panels, icons, buttons, lobby cards and HUD elements.
- Animation clips/rigs and VFX.

Every map must look compositionally different. Avoid repeating identical scenery, building silhouettes, colour palettes and prop layouts. Each should have unique skyline/landform and gameplay routes. Establish consistent Pixels Per Unit, pivot points, sorting layers, sprite import presets and sprite atlases. Collision tiles and gameplay geometry must be separate from decorative art. Test collider seams and all platform jumps.

Use URP 2D lights carefully; atmosphere should be attractive but performant on mid-range Android devices. Use hand-painted/illustrated details with readable shapes. Do not turn the game into 3D; the target is premium 2D side-view gameplay.

============================================================
9. BANGLA / ENGLISH / AUDIO
============================================================
Every UI string, tutorial, lobby status, result, setting and important gameplay announcement must support Bangla and English. Use stable localization keys rather than hardcoded strings. Use a Bengali-capable font (for example a properly licensed Noto Sans Bengali family) and test conjuncts, vowel signs, punctuation and mixed Bengali/Latin names.

Bangla voice lines must be bundled as local files for offline playback, not dependent on online TTS. Examples:
- “শত্রু সামনে!”
- “গুলি শেষ!”
- “গ্রেনেড থেকে সাবধান!”
- “পিছনে শত্রু!”
- “দারুণ খেলেছ!”
- “আমরা জিতে গেছি!”
- “আবার লড়াই শুরু করো!”

Provide Bangla voice and English voice options, Music/SFX/Voice/Ambience sliders, mute controls and a small set of original character barks. Use original or clearly licensed music/voice/SFX only. Avoid copyrighted game sounds. Audio must continue working in airplane mode.

============================================================
10. PROGRESSION AND SAVE
============================================================
Local profile with player nickname, selected character, XP, level, coins, unlocked characters/skins, unlocked weapons, weapon upgrades, settings, language and Fight Mode progress. Version the save schema, use safe temporary-file writes and recover gracefully from corrupted save data. Keep the core game playable with no internet and no account. Avoid pay-to-win purchases and never require a paid API/service.

============================================================
11. APK / PROJECT SIZE REQUIREMENT
============================================================
There is NO arbitrary 25 MB, 50 MB, 100 MB or other project/APK size cap for this project. Do not reduce quality, drop maps, remove audio, omit animation or discard necessary assets merely to hit an invented size target. Allow the Unity project and final APK to grow to the size required by the content.

Still engineer responsibly: use appropriate texture/audio compression, sprite atlases, object pooling, load/unload scenes safely, avoid duplicate assets, and measure RAM, CPU, GPU and loading time. Do not deliberately bloat the build. Explain that physical device storage/RAM, installer constraints and any future app-store distribution policy remain real-world constraints; do not claim infinite device capacity. Do not claim that AI tool quotas, Unity licensing or third-party services are unlimited/free. Use free tools/packages and original or correctly licensed assets only.

Build outputs:
- Development APK: `Builds/Android/BD_MINI_WARRIORS-debug.apk`
- Release APK (when signing details are available): `Builds/Android/BD_MINI_WARRIORS-release.apk`
- Optional AAB: `Builds/Android/BD_MINI_WARRIORS.aab`
Never invent signing credentials. If a release keystore/password has not been provided, produce a debug APK or explain how the user can generate a secure release keystore.

============================================================
12. DEVELOPMENT MUST BE SEQUENTIAL — DO NOT BUILD EVERYTHING IN ONE BLIND PASS
============================================================
Follow the phases below in strict order. Continue automatically to the next phase when the previous phase's exit criteria pass and the available environment allows it. Do not ask the user to approve every small task. If blocked by missing tool, Unity Editor, package resolution, permissions, asset generation or device testing, record the precise blocker and complete all independent work possible. Never claim unfinished work is complete.

PHASE 0 — INSPECT AND BOOTSTRAP
- Inspect workspace and Unity installation.
- Create/verify Unity 2D URP project and Android build settings.
- Resolve compatible packages and record versions.
- Set landscape orientation and application ID.
- Establish scenes/folder naming, Git and progress log.
- Exit criteria: Unity opens/imports and compiles with no project setup errors; Android build profile is configured or blocker documented.

PHASE 1 — PLAYABLE MOVEMENT VERTICAL SLICE
- Build Boot, MainMenu and Gameplay scene foundations.
- Create first original Fardin prototype with placeholder/original sprite, physics, movement, jump, fall, landing and camera follow.
- Implement jetpack fuel and mobile touch controls.
- Test on Android.
- Exit criteria: player can move, jump, land and use jetpack on a test platform map on device.

PHASE 2 — COMBAT LOOP
- Add aim, weapon handling, firing, projectile pooling, ammo, reload, damage, health, death/respawn, pickups and hit feedback.
- Add one target dummy and one basic AI enemy.
- Exit criteria: complete functional combat loop with no critical collision or state bugs.

PHASE 3 — WEAPON SET AND GAME FEEL
- Implement all six weapon types and grenade.
- Add weapon-specific animations, VFX, sound hooks, ammo and tuning data.
- Exit criteria: each weapon can be collected, fired, reloaded and differentiated in gameplay.

PHASE 4 — FIRST REAL MAP: DHAKA
- Design blockout first, then create unique background layers, platforms, rooftops, props and interactions.
- Add spawn points, pickup locations and camera bounds.
- Validate every route with the real player controller.
- Exit criteria: full playable match on Dhaka without stuck spawns, broken colliders or unreachable routes.

PHASE 5 — OFFLINE FIGHT MODE
- Implement AI perception, state machine, platform navigation, combat, cover, difficulty, rounds/waves, scoring and results.
- Ensure AI simulation works with all network components disabled and no internet.
- Exit criteria: complete Fight Mode match works in airplane mode.

PHASE 6 — ALL CONTENT
- Produce the remaining seven unique maps and eight remaining characters.
- Complete all animation states, portraits, prefabs, ScriptableObjects, preview cards, map ambience and map-specific props.
- Exit criteria: all eight maps and nine characters can be selected and loaded without missing assets.

PHASE 7 — LAN FOUNDATION (TWO PHONES FIRST)
- Add NGO and Unity Transport.
- Build host/join, direct LAN connection, manual IP/port, room code, connection approval and network player spawn.
- Separate local input source from network input source.
- Replicate movement and match state; validate combat and damage on host.
- Exit criteria: two physical Android phones complete one LAN match with authoritative results.

PHASE 8 — SIX-PLAYER LAN
- Implement automatic room discovery where supported plus manual fallback.
- Create a six-slot lobby with host badge, ready state, chosen character/team, map/mode settings and start control.
- Enforce six human players total including host on host approval and spawn logic; reject player seven.
- Add disconnect/time-out/host-exit handling and synchronized match transitions.
- Test 2, 4 and 6 physical Android phones; profile network traffic and device performance.
- Exit criteria: six human players on real phones finish a complete match, and a seventh join is rejected safely.

PHASE 9 — UI, LANGUAGE AND AUDIO
- Implement polished original menu, character selection, mode selection, LAN lobby, map selection, settings, HUD, pause and results.
- Add complete Bangla/English localization, Bengali font rendering, bundled voice packs, music and SFX controls.
- Exit criteria: all major UI flows work in both languages and Bangla voice works offline.

PHASE 10 — PROGRESSION AND SAVE
- Add XP, levels, coins, achievements, unlocks, cosmetic customization and versioned save.
- Exit criteria: profile and progress persist after force-close/restart and corrupted save recovers safely.

PHASE 11 — OPTIMIZATION AND QA
- Test low-, mid- and high-range Android devices when available.
- Profile CPU/GPU/memory, long-session growth, texture/audio sizes, loading, touch latency and 6-player LAN.
- Fix critical/high bugs and run full test matrix.
- Exit criteria: stable performance target, no blockers, documented known issues.

PHASE 12 — FINAL APK
- Build APK using Unity build pipeline/CLI.
- Install and launch it on a physical Android device if one is available.
- Save APK, build log, version, resolved package list, test report and SHA-256 checksum.
- Exit criteria: actual APK exists and installation/launch result is honestly reported.

============================================================
13. MILESTONE REPORT AND PERSISTENCE
============================================================
After every phase:
1. Update Documentation/Progress/PROGRESS.md with date, phase, implementation summary, files created/changed, tests run, build status, issues and next phase.
2. Update CHANGELOG.md.
3. Run compiler/build/tests available in the environment; fix errors before proceeding.
4. Make a Git commit/checkpoint if Git is available.
5. Keep all generated/imported source assets inside the project tree and record their provenance/license.
6. Never overwrite original reference boards; keep them under ReferenceOnly.

At the end of each work session, leave a clear continuation note so another Antigravity/Gemini session can resume from the exact next step. Do not restart or regenerate completed phases unnecessarily.

============================================================
14. FINAL ACCEPTANCE CHECKLIST
============================================================
The project is not complete merely because a menu screenshot exists. Final acceptance requires:
- [ ] Correct title: BD MINI WARRIORS.
- [ ] Android landscape APK builds and launches.
- [ ] Offline Fight Mode is genuinely playable with AI and no internet.
- [ ] All nine named playable characters exist with complete animation states.
- [ ] All eight Bangladesh maps are genuinely different playable levels.
- [ ] All six weapon categories and grenade work.
- [ ] Local hotspot/Wi-Fi LAN works on physical devices.
- [ ] Six human players total including host can play together.
- [ ] Seventh human join is rejected correctly.
- [ ] Host validates combat, damage and match results.
- [ ] Bangla and English UI both render correctly.
- [ ] Bundled Bangla voice works offline.
- [ ] Music, SFX and voice volume controls work.
- [ ] Local save/progression survives restart.
- [ ] No fake buttons, mock network players or placeholder screenshots substituted for gameplay.
- [ ] No arbitrary APK MB cap has been added.
- [ ] Build report states exactly what is complete, what was physically tested and what remains.

START NOW: inspect this workspace, report the verified environment briefly, create/verify the Unity project, and begin PHASE 0. Then proceed sequentially according to the exit criteria above.
