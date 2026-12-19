# Six-player Local Hotspot / LAN Multiplayer Specification

## Non-negotiable capacity
A single match supports up to **six human players total, including the host**. Enforce the cap at the lobby UI, connection approval, server-side spawn validation and automated tests. Do not count the host as an extra seventh player.

## Modes
- Offline Fight Mode: one local human versus AI; works with Wi-Fi and mobile data disabled.
- LAN Free For All: 2–6 human players.
- LAN Team Deathmatch: 2–6 human players, auto-balance teams and allow host override.
- Optional AI fill: host can enable AI opponents; clearly distinguish bots from humans and keep the six-human limit intact.

## Network topology
- Host-authoritative client-host topology.
- Netcode for GameObjects + Unity Transport, direct LAN transport; no Relay/cloud dependency for local play.
- Host runs authoritative match state, AI, damage, kill confirmation, respawn, scoring, pickups and match clock.
- Clients send input intent (movement, aim, fire request, jump/jetpack, grenade, weapon selection). The host validates state and sends authoritative snapshots/events.
- Never trust client-reported damage, kills, ammo, score or match results.

## Join flow
1. Player joins the same local Wi-Fi network or a phone hotspot that has been enabled in Android Settings.
2. Host taps `Create Room`; game starts LAN host on configurable UDP port (default 7777).
3. Offer automatic LAN discovery where Android network conditions allow it.
4. Always provide manual IP/port and short room-code fallback. Room code maps to the host's local endpoint; it is not an internet matchmaking code.
5. Connection approval checks protocol version, room state and remaining capacity.
6. Lobby shows six slots, player name, selected character, host marker, connection state and Ready status.
7. Host chooses map, mode, time/score limit and optional AI fill; Start remains disabled until minimum player count and ready rules are satisfied.
8. Host loads the selected scene and sends a synchronized match-start message after all clients are prepared.

## Android realities
- Do not claim the game can silently enable Android hotspot; the player may need to enable the hotspot from system settings.
- Android versions/OEMs may restrict discovery/broadcast/multicast. Test on physical devices, document required permissions, and use manual IP fallback.
- Handle network interface changes, host disconnect, client timeout, app background/resume and duplicate join attempts.
- Initial host-disconnect behaviour: close the room gracefully and return clients to the lobby/menu with a clear message. Host migration is a later optional feature, not a fake promise.

## Performance and traffic
- Use input/state snapshots at sensible rates; interpolate remote player visuals and avoid sending every transform every rendered frame.
- Separate reliable events (join, ready, weapon change, match result) from frequent movement state updates.
- Pool projectiles/VFX; authority determines collision/damage.
- Log connection state and network metrics in development builds without exposing sensitive device data.

## Testing
- Test 2, 4 and 6 physical Android phones across different manufacturers where possible.
- Test phone A hotspot + B–F join; also test normal Wi-Fi router LAN.
- Test wrong room code, full room, wrong protocol version, host leaving, client leaving, backgrounding, packet loss and latency.
- Unity Multiplayer Play Mode is useful for early multi-instance testing, but it currently simulates up to four players on one development device in the cited Unity documentation; validate the six-human target on physical devices.
