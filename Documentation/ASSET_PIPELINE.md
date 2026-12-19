# Premium Stylized 2D Asset Pipeline

## Art direction
A cohesive, hand-crafted, premium 2D illustrated world with readable silhouettes, expressive character animation, layered parallax and region-specific architectural/environmental details. Avoid the generic “same AI background recoloured” look.

## Reference-image rule
Images in `Assets/BDMiniWarriors/Art/ReferenceOnly/` establish mood, composition, colour and UI hierarchy only. They are not game-ready sprites or level data. All production assets must be separate, importable files with correct pivots, transparency, scale and animation metadata.

## Character production
For each of nine characters (Fardin, Nakib, Apurba, Riddhi, Afifa, Riya, Raka, Sharmila, Arisha):
1. Create a distinct character brief and silhouette.
2. Create front/side/3-quarter design reference and controlled colour palette.
3. Produce separate transparent body-part artwork or sprite sheets at consistent scale.
4. Create rig/mesh and bone hierarchy if using 2D Animation; use frame animation for complex attacks when appropriate.
5. Implement Idle, Run, Jump, Fall, Aim, Shoot, Reload, Jetpack, Hurt, Death and Victory.
6. Validate weapon hand attachment, muzzle position, hitbox, shadow and sprite sorting.
7. Create portrait, selection card, prefab and ScriptableObject definition.

Character gameplay must remain balanced; cosmetic identity should not create pay-to-win attributes. Character statistics may differ modestly but should be normalized and tested.

## Map production
Eight distinct maps: Dhaka, Faridpur, Rajbari, Rangamati, Gazipur, Chittagong, Rangpur, Noakhali.

Create separate visual briefs and level blockouts. Each map must include:
- A unique palette and time/weather mood.
- At least three recognizable local landmarks/props.
- At least two tactical routes and multiple vertical platform levels.
- Playable floor/platform/wall geometry with colliders.
- At least one gameplay-relevant interactive environmental feature.
- Far background, midground, gameplay plane and optional foreground dressing.
- Spawn points, weapon pickup points, camera bounds and a minimap/preview.
- A map-specific ambience layer.

Examples (adapt creatively, do not stereotype):
- Dhaka: dense rooftops, water tanks, signboards, overhead cables, river/launch skyline.
- Faridpur: paddy edges, village courtyards, railway crossing and canal banks.
- Rajbari: Padma chars, ferry ghat, embankment, launch/ferry silhouettes.
- Rangamati: Kaptai Lake, layered green hills, wooden jetties and hillside paths.
- Gazipur: industrial sheds, warehouse yard, forest edge and service roads.
- Chittagong: cargo containers, port cranes, ship deck, coastal hills.
- Rangpur: open agricultural plots, rural bazaar, irrigation structures and tree lines.
- Noakhali: coastal embankment, canals, fishing boats and wind-shaped vegetation.

## Tilemap and technical import
- Establish one project-wide Pixels Per Unit and sprite import preset.
- Use tileable ground/platform sets; keep collision tiles separate from decorative art.
- Use CompositeCollider2D / TilemapCollider2D where appropriate and verify seams.
- Use SpriteAtlas for related art groups; preserve crisp edges and avoid texture bleeding.
- Use URP 2D lights sparingly and profile on target Android hardware.
- Use layered parallax backgrounds with camera-safe composition.

## UI asset pipeline
Build actual scalable UI components in Unity (Canvas/uGUI or UI Toolkit, selected deliberately), not screenshots. Include main menu, character select, map select, LAN lobby, settings, in-match HUD, pause, results and weapon/shop screens. All text must support Bangla glyphs with an embedded/licensed font that covers Bengali and Latin scripts.

## Audio pipeline
Use original or appropriately licensed short voice clips and sound effects. Bundle Bangla and English announcer/character lines for offline playback. Separate Music, SFX, Voice and Ambience mixer groups; expose user volume controls. Compress audio according to use (short SFX vs music/voice), test quality and memory.

## Naming convention
- `CHR_Fardin_Idle_...`
- `WPN_Pistol_...`
- `MAP_Dhaka_BG_Far_...`
- `MAP_Dhaka_Tile_Ground_...`
- `UI_Button_Primary_...`
- `SFX_Weapon_Pistol_Fire_...`
- `VO_BN_EnemyAhead_...`
