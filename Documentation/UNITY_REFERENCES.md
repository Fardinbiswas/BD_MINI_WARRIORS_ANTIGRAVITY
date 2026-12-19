# Official Unity references used for this workspace

Check the latest documentation again when the Unity Editor/package versions are installed, because package APIs and compatibility can change.

- Unity 6.7 LTS announcement: https://unity.com/blog/unity-6.7-lts-is-now-available
- Unity 6 release support and LTS information: https://unity.com/releases/unity-6/support
- Unity Editor archive (verify exact installed patch): https://unity.com/releases/editor/archive
- Netcode for GameObjects: https://docs.unity.com/en-us/multiplayer/netcode-for-gameobjects
- Unity Transport: https://docs.unity.com/en-us/multiplayer/networking/transport
- Unity multiplayer casual co-op/client-host guidance: https://docs.unity.com/en-us/multiplayer/game-types/co-op-games
- Unity NGO quickstart (NetworkManager, Unity Transport, NetworkObject): https://docs.unity.com/en-us/multiplayer/quickstarts/casual-co-op-quickstart
- Multiplayer testing tools / Multiplayer Play Mode: https://docs.unity.com/en-us/multiplayer/networking-utilities

Architecture note: Unity's multiplayer guidance identifies Netcode for GameObjects and Unity Transport as a suitable client-host starting point for small casual co-op sessions. BD MINI WARRIORS uses direct local LAN transport; cloud Relay and online services are not required for the selected offline + hotspot scope. Unity's current Multiplayer Play Mode documentation says it can simulate up to four players on one development device, so the six-human requirement must be verified on six physical Android devices.

As checked on **December 19, 2026**, Unity 6.7 LTS is the latest announced LTS stream, and the latest patch found in the official release notes is **6000.7.1f1**, released December 17, 2026: https://unity.com/releases/editor/whats-new/6000.7.1f1. Install Android Build Support with the Editor (SDK/NDK Tools and OpenJDK) through Unity Hub. Re-check Unity Hub before project creation because a newer patch can appear later.
