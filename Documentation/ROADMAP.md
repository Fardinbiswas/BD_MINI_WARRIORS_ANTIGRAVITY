# Sequential Build Roadmap

The coding agent must work through these phases in order. It may continue automatically after each phase if the environment supports it, but it must save a checkpoint, run validation and update the progress report before starting the next phase. Do not stop after only creating a beautiful main menu.

| Phase | Deliverable | Exit condition |
|---|---|---|
| 0. Inspect & Bootstrap | Verify editor, install compatible packages, establish URP 2D project, folders, Git and build target | Unity opens cleanly; Android build profile configured |
| 1. Vertical Slice Foundation | Boot/MainMenu/Gameplay scenes, landscape camera, input, player movement, jump, jetpack | One playable character moves reliably on Android |
| 2. Combat | Aim, fire, projectiles, reload, ammo, health, damage, death/respawn, pickups | Player can complete a full combat loop |
| 3. Weapons & Feel | Six weapon types, recoil, grenades, animation/VFX/SFX hooks | Weapons behave distinctly and are balanced enough for playtesting |
| 4. First Map | Dhaka blockout then polished modular layers, collision and landmarks | Complete match can be played on Dhaka without stuck points |
| 5. Offline Fight Mode | AI perception/state machine, patrol, attack, cover, difficulty, waves and result screen | Fight Mode playable with Wi-Fi disabled |
| 6. Content Production | Remaining seven maps and eight remaining characters, rigs, previews and data | All eight maps and nine characters load from data definitions |
| 7. LAN Core | NGO + Unity Transport, host/join, direct LAN, manual IP, connection approval | Two real phones can play one authoritative match |
| 8. Six-player LAN | Six slots including host, discovery fallback, lobby, ready, sync, reconnect/exit handling | Six physical phones complete a match; capacity cannot exceed six humans |
| 9. UI & Localization | Menus, lobby, HUD, Bangla/English strings, Bengali font, voice and music | All screens work in both languages; bundled voice plays offline |
| 10. Progression & Save | Player profile, XP, coins, unlocks, achievements, versioned local save | Progress survives app restart and invalid save recovery is handled |
| 11. Polish & Optimization | Profiling, pooling, texture/audio import tuning, touch layout, device QA | Stable performance target and no blocker bugs on test devices |
| 12. Release Build | Signed/debug APK as requested, versioning, build report, backup | APK installs and launches on real Android devices |

Indicative project duration varies heavily with art production, AI tooling, physical-device access and debugging. Do not promise fixed calendar delivery.
