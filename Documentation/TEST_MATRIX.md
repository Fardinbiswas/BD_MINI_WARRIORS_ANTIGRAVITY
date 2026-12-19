# QA / Release Test Matrix

## Build and startup
- Unity project opens with no compilation errors.
- Android Build Support installed and active.
- APK installs on at least one physical device and launches in landscape.
- App pause/resume and Android back behaviour are safe.

## Gameplay
- Movement, jump, fall, jetpack fuel and collision behave consistently.
- Aiming and firing work in both directions and on different aspect ratios.
- All six weapon types reload, consume ammo and deal the intended damage.
- Health, death, respawn, score and match timer remain consistent.
- Pickups cannot spawn inside inaccessible geometry.

## AI
- AI detects players only within intended range/line of sight.
- AI navigates platforms without getting permanently stuck.
- Difficulty levels change reaction/accuracy/behaviour predictably.
- AI can be killed, respawned if enabled and counted correctly.

## Maps and characters
- All eight maps load and have distinct layouts.
- Every spawn point is safe and reachable.
- Every character has all required animation states and a valid prefab.
- No missing sprites, fonts, audio or ScriptableObject references.

## LAN
- 2, 4 and 6 human players tested on physical devices.
- Six includes host; seventh join is rejected gracefully.
- Hotspot and ordinary Wi-Fi LAN both tested.
- Discovery and manual IP fallback tested.
- Host authority validated for damage, ammo, kills and scoring.
- Player disconnect, host shutdown, timeout and app background/resume handled.
- No reliance on internet or Unity Relay for local LAN.

## Language and audio
- Every string has Bangla and English text.
- Bengali font renders conjuncts/diacritics correctly.
- Bangla voice, English voice, music and SFX volume controls work.
- Voice playback works in airplane mode.

## Save and performance
- Save/load and backup recovery tested.
- No data loss on app restart or update.
- Profile frame time, memory and scene loading on low/mid/high tier devices.
- Test long sessions for memory growth and pooled object leaks.
- Verify APK size and free storage before installation, without imposing an arbitrary project cap.
