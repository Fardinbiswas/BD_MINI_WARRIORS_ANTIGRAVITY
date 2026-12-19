# AGENTS.md — BD MINI WARRIORS

Read this file before editing the project.

1. Game name must always be **BD MINI WARRIORS** (subtitle: BATTLE OF BANGLADESH). Do not rename it to BD WARRIORS, BANGLA RUN, or any other name.
2. Target Unity 6.7 LTS using the newest installed compatible patch. Verify the actual Editor version; never invent package versions or downgrade blindly.
3. Target platform Android, landscape orientation, C#, Unity 2D URP, premium stylized 2D art.
4. Required modes: Offline Fight Mode versus AI and Local Hotspot/Wi-Fi LAN multiplayer. No online matchmaking is required in this scope.
5. LAN match capacity is **6 human players total including the host**. This must be enforced in code, UI, lobby, network spawn validation, and tests.
6. Use a host-authoritative model with Netcode for GameObjects + Unity Transport, direct LAN transport, LAN discovery plus room-code/manual-IP fallback. No cloud Relay dependency for local LAN.
7. Host simulates authoritative match state and AI. Clients send validated input; do not let clients authoritatively decide damage, kills, score, or match result.
8. Support exactly these nine playable characters: Fardin, Nakib, Apurba, Riddhi, Afifa, Riya, Raka, Sharmila, Arisha.
9. Support these eight maps: Dhaka, Faridpur, Rajbari, Rangamati, Gazipur, Chittagong, Rangpur, Noakhali. Each requires a unique layout, landmark, environment palette, platform geometry, hazards/interactive prop and tactical routes.
10. All gameplay-critical functions must work offline. Bangla voice playback must use bundled audio; do not require internet TTS.
11. Use original assets and code. Take only broad genre inspiration from classic side-scrolling shooters. Never copy Mini Militia branding, artwork, maps, sound, exact UI or source code.
12. The reference PNG files are visual direction only. They are NOT sprites, production tilemaps, animation frames, or collision data. Create/import modular game-ready assets and preserve visual consistency.
13. Do not impose an arbitrary APK/project MB cap. Do not remove required art/audio/features solely to hit a size target. Still optimize runtime memory, frame time, loading, texture compression and audio formats.
14. Do not use paid assets, paid APIs or required subscription services. Prefer Unity built-in/free packages and original/appropriately licensed assets. Check license before importing any third-party content.
15. Build and validate after every meaningful phase. Fix compiler errors before moving on. No fake buttons, mock multiplayer, screenshot-only gameplay or success claims without tests.
16. Maintain `Documentation/Progress/PROGRESS.md`, `CHANGELOG.md`, and a Git commit/checkpoint after each completed milestone.
17. Do not overwrite or delete existing user data or assets without a backup. Keep changes scoped and explain risky migrations.
18. If Unity Editor cannot create scenes/prefabs in the current environment, generate valid Unity assets/scripts and state exactly what manual Editor operation is still required. Do not fabricate a successful APK build.
