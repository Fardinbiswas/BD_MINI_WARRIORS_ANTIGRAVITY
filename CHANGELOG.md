# Changelog

## 0.1.0 — Phase 0–10 Code & Prototype Assets Checkpoint (2026-12-26)
- Verified workspace toolchain (Git, .NET Framework `csc.exe`, Node.js, Android SDK `platform-tools`/`build-tools`; documented Unity 6.7 LTS missing blocker).
- Added assembly definitions (`BDMiniWarriors.Core`, `Domain`, `Runtime`, `Multiplayer`, `Editor`, `Tests.EditMode`).
- Implemented transport-agnostic C# domain layers:
  - Exact 9 playable characters (`Fardin`, `Nakib`, `Apurba`, `Riddhi`, `Afifa`, `Riya`, `Raka`, `Sharmila`, `Arisha`) with distinct silhouettes, palettes, balanced stats, and 15 animation state definitions.
  - Exact 8 unique Bangladesh maps (`Dhaka`, `Faridpur`, `Rajbari`, `Rangamati`, `Gazipur`, `Chittagong`, `Rangpur`, `Noakhali`) with unique layouts, landmarks, hazards, interactables, spawns, pickups, and reachability validator (`MapReachabilityValidator`). Raised Dhaka alley headroom (`dhk_roof_w_low` / `dhk_roof_e_low`).
  - All 6 weapon categories (`Pistol`, `AssaultRifle`, `Shotgun`, `SniperRifle`, `MachineGun`, `Grenade`) with spread, recoil, auto/manual reload, magazine/reserve, upgrades.
  - `CharacterMotorSim` (coyote time, jump buffer, jetpack thrust/drain/regen, moving platforms, conveyors, jump pads, wind zones).
  - `CombatSimulation` with object pools, solid-wall occlusion, explosive drums, destructible cover, hazards, pickups, respawn invulnerability, double-kill window, TDM friendly-fire rules, accuracy, and host input validation (NaN/out-of-order rejection).
  - `AiControllerSim` (6 archetypes including Boss, 4 difficulties) and `OfflineFightMatchRunner`.
  - `LanLobbyState` enforcing hard cap of **6 human players total including host**, rejecting 7th join (`RoomFull`), duplicate joins, protocol/build mismatches, timeouts, and honest host-exit room closure; separate optional AI fill bots.
  - `LanProtocol` (compact 14-byte input-intent codec, UDP discovery beacon codec, room-code generator, manual IP:port parser).
  - `LocalizationCatalog` (100+ Bangla & English keys including all required Bangla voice phrases), `VoiceLineCatalog`, `AudioSettingsState`.
  - `ProgressionService` and `AtomicJsonSaveStore` (atomic `.tmp` write, `.bak` backup, corruption recovery).
- Implemented Unity runtime layer (`GameBootstrap`, `AudioService`, `SaveService`, `LocalizationService`, `OfflineSession`, `InputProvider` with touch joysticks + keyboard/mouse fallback, `ProceduralArtFactory`, `CharacterVisualRig`, `WorldRenderer`, `GameplaySceneController`, `UiBuilderUtility`, and `MainMenu`/`CharacterSelect`/`LanLobby`/`Results`/`Boot` controllers).
- Implemented NGO + UTP LAN adapter (`LanNetworkBridge.cs`, `LanDiscoveryService.cs`) guarded by `versionDefines` so project compiles cleanly before packages resolve.
- Implemented `ProjectBootstrapper.cs` Editor tool to resolve compatible Unity 6.7 LTS packages, generate all 7 scenes, ScriptableObjects, layers, Android landscape settings (`com.bdmini.warriors`), and debug/release APK build reports with SHA-256 checksums.
- Generated 43 original modular prototype assets under `Assets/BDMiniWarriors/Resources/` (9 portraits, 6 weapons, 8 map skylines, 9 SFX WAVs, 1 music loop WAV, 10 offline English voice WAVs) and documented provenance & Bangla recording script.
- Added NUnit EditMode tests and standalone C# test runner; verified **12/12 PASSED** with 0 compiler warnings/errors.
- No Unity scenes or APK were fabricated (Unity 6.7 LTS Editor not installed on this PC).

## Workspace pack 1.0
- Created BD MINI WARRIORS Unity/Antigravity scaffold.
- Added visual reference boards.
- Added one-paste master prompt and project-level agent instructions.
- Added architecture, LAN, asset, map, roadmap and QA documentation.
- Added C# starter enums, rules and ScriptableObject data definitions.
- No gameplay or APK has been built yet.
