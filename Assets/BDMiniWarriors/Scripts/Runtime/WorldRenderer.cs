using System.Collections.Generic;
using UnityEngine;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Maps;

namespace BDMiniWarriors.Runtime
{
    /// <summary>
    /// Builds modular visual geometry for the active MapSpec (distinct sky/parallax, platforms,
    /// landmarks, hazards, interactables, pickups), renders pooled projectiles/grenades/explosions,
    /// and drives smooth bounded landscape camera follow.
    /// </summary>
    public sealed class WorldRenderer : MonoBehaviour
    {
        private MapSpec _map;
        private Transform _worldRoot;
        private Transform _skyTransform;
        private readonly Dictionary<int, Transform> _movingPlatformTransforms = new Dictionary<int, Transform>();
        private readonly Dictionary<int, GameObject> _destructibleObjects = new Dictionary<int, GameObject>();
        private readonly List<GameObject> _pickupObjects = new List<GameObject>();
        private readonly List<SpriteRenderer> _projectilePoolRenderers = new List<SpriteRenderer>();
        private readonly List<SpriteRenderer> _grenadePoolRenderers = new List<SpriteRenderer>();
        private readonly List<ExplosionFx> _explosions = new List<ExplosionFx>();

        private Camera _cam;
        private float _screenShake;

        private sealed class ExplosionFx
        {
            public GameObject Go;
            public SpriteRenderer Sr;
            public float Timer;
            public float Duration;
            public float MaxScale;
        }

        public void BuildWorld(MapSpec map, Camera targetCamera)
        {
            _map = map;
            _cam = targetCamera;

            if (_worldRoot != null) Destroy(_worldRoot.gameObject);
            _movingPlatformTransforms.Clear();
            _destructibleObjects.Clear();
            _pickupObjects.Clear();
            _projectilePoolRenderers.Clear();
            _grenadePoolRenderers.Clear();
            _explosions.Clear();

            _worldRoot = new GameObject("World_" + map.Id).transform;
            _worldRoot.SetParent(transform, false);

            BuildSkyAndParallax(map);
            BuildPlatforms(map);
            BuildLandmarks(map);
            BuildHazards(map);
            BuildInteractables(map);
            BuildPickupVisuals(map);
            BuildFxPools();
        }

        private void BuildSkyAndParallax(MapSpec map)
        {
            GameObject sky = new GameObject("SkyBackdrop");
            sky.transform.SetParent(_worldRoot, false);
            SpriteRenderer sr = sky.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralArtFactory.GetMapSkySprite(map);
            sr.sortingOrder = -50;
            sky.transform.position = new Vector3(map.WorldBounds.CenterX, map.WorldBounds.CenterY + 1.0f, 10f);
            float scaleX = (map.WorldBounds.Width + 14f) / 32f;
            float scaleY = (map.WorldBounds.Height + 10f) / 16f;
            float uniform = Mathf.Max(scaleX, scaleY);
            sky.transform.localScale = new Vector3(uniform, uniform, 1f);
            _skyTransform = sky.transform;
        }

        private void BuildPlatforms(MapSpec map)
        {
            if (map.Platforms == null) return;
            for (int i = 0; i < map.Platforms.Length; i++)
            {
                MapPlatform p = map.Platforms[i];
                GameObject go = new GameObject("Plat_" + p.Id);
                go.transform.SetParent(_worldRoot, false);
                go.transform.position = new Vector3(p.Bounds.CenterX, p.Bounds.CenterY, 0f);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralArtFactory.GetSurfaceTileSprite(p.SurfaceTag);
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(p.Bounds.Width, p.Bounds.Height);
                sr.sortingOrder = p.Kind == PlatformKind.Solid ? 0 : -1;
                if (p.Kind == PlatformKind.OneWay)
                {
                    sr.color = new Color(0.92f, 0.96f, 1f, 0.94f);
                }

                // Thin top rim highlight for crisp platform readability on phones.
                GameObject rim = new GameObject("Rim");
                rim.transform.SetParent(go.transform, false);
                rim.transform.localPosition = new Vector3(0f, p.Bounds.Height * 0.5f - 0.05f, 0f);
                rim.transform.localScale = new Vector3(p.Bounds.Width, 0.09f, 1f);
                SpriteRenderer rimSr = rim.AddComponent<SpriteRenderer>();
                rimSr.sprite = ProceduralArtFactory.GetSolidSprite("rim_" + p.Kind,
                    p.Kind == PlatformKind.Solid ? new Color(0.96f, 0.85f, 0.55f, 0.72f) : new Color(0.55f, 0.90f, 1f, 0.80f));
                rimSr.sortingOrder = 1;
            }
        }

        private void BuildLandmarks(MapSpec map)
        {
            if (map.Landmarks == null) return;
            Color tint = ProceduralArtFactory.ParseHex(map.Atmosphere.AmbientTintHex, Color.white);
            Color baseSil = Color.Lerp(new Color(0.18f, 0.22f, 0.30f, 0.65f), tint, 0.22f);

            for (int i = 0; i < map.Landmarks.Length; i++)
            {
                MapLandmark lm = map.Landmarks[i];
                GameObject go = new GameObject("Landmark_" + lm.Id);
                go.transform.SetParent(_worldRoot, false);
                go.transform.position = new Vector3(lm.Position.X, lm.Position.Y + lm.Size.Y * 0.5f, 1f);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralArtFactory.GetSolidSprite("lm_" + lm.PropKey, baseSil);
                go.transform.localScale = new Vector3(lm.Size.X, lm.Size.Y, 1f);
                sr.sortingOrder = -12;

                // Small stylized Bangladesh-themed landmark label badge on top in world space.
                GameObject roof = new GameObject("Cap");
                roof.transform.SetParent(go.transform, false);
                roof.transform.localPosition = new Vector3(0f, 0.5f, 0f);
                roof.transform.localScale = new Vector3(1.06f, 0.12f, 1f);
                SpriteRenderer capSr = roof.AddComponent<SpriteRenderer>();
                capSr.sprite = ProceduralArtFactory.GetSolidSprite("lm_cap", new Color(0.92f, 0.55f, 0.22f, 0.65f));
                capSr.sortingOrder = -11;
            }
        }

        private void BuildHazards(MapSpec map)
        {
            if (map.Hazards == null) return;
            for (int i = 0; i < map.Hazards.Length; i++)
            {
                MapHazard hz = map.Hazards[i];
                GameObject go = new GameObject("Hazard_" + hz.Id);
                go.transform.SetParent(_worldRoot, false);
                go.transform.position = new Vector3(hz.Bounds.CenterX, hz.Bounds.CenterY, 0f);
                go.transform.localScale = new Vector3(hz.Bounds.Width, hz.Bounds.Height, 1f);

                Color c = new Color(0.08f, 0.52f, 0.72f, 0.78f);
                if (hz.HazardType == "Electrified") c = new Color(1f, 0.85f, 0.15f, 0.75f);
                else if (hz.HazardType == "Steam") c = new Color(0.85f, 0.90f, 0.95f, 0.65f);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralArtFactory.GetSolidSprite("hz_" + hz.HazardType, c);
                sr.sortingOrder = 2;
            }
        }

        private void BuildInteractables(MapSpec map)
        {
            if (map.Interactables == null) return;
            for (int i = 0; i < map.Interactables.Length; i++)
            {
                MapInteractable it = map.Interactables[i];
                GameObject go = new GameObject("Interact_" + it.Id);
                go.transform.SetParent(_worldRoot, false);
                go.transform.position = new Vector3(it.Bounds.CenterX, it.Bounds.CenterY, 0f);
                go.transform.localScale = new Vector3(it.Bounds.Width, it.Bounds.Height, 1f);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                switch (it.Kind)
                {
                    case InteractableKind.ExplosiveDrum:
                        sr.sprite = ProceduralArtFactory.GetSolidSprite("it_drum", new Color(0.85f, 0.16f, 0.16f));
                        sr.sortingOrder = 3;
                        _destructibleObjects[i] = go;
                        break;
                    case InteractableKind.DestructibleCover:
                        sr.sprite = ProceduralArtFactory.GetSolidSprite("it_crate", new Color(0.62f, 0.42f, 0.22f));
                        sr.sortingOrder = 3;
                        _destructibleObjects[i] = go;
                        break;
                    case InteractableKind.MovingPlatform:
                        sr.sprite = ProceduralArtFactory.GetSurfaceTileSprite("Steel");
                        sr.color = new Color(0.95f, 0.80f, 0.35f);
                        sr.sortingOrder = 1;
                        _movingPlatformTransforms[i] = go.transform;
                        break;
                    case InteractableKind.JumpPad:
                        sr.sprite = ProceduralArtFactory.GetSolidSprite("it_jump", new Color(0.18f, 0.90f, 0.56f));
                        sr.sortingOrder = 3;
                        break;
                    case InteractableKind.ConveyorBelt:
                        sr.sprite = ProceduralArtFactory.GetSolidSprite("it_conv", new Color(0.24f, 0.28f, 0.34f));
                        sr.sortingOrder = 2;
                        break;
                    case InteractableKind.WindGustZone:
                        sr.sprite = ProceduralArtFactory.GetSolidSprite("it_wind", new Color(0.75f, 0.95f, 1f, 0.22f));
                        sr.sortingOrder = -2;
                        break;
                    default:
                        sr.sprite = ProceduralArtFactory.GetSolidSprite("it_vent", new Color(0.90f, 0.90f, 0.94f, 0.55f));
                        sr.sortingOrder = 2;
                        break;
                }
            }
        }

        private void BuildPickupVisuals(MapSpec map)
        {
            if (map.PickupPoints == null) return;
            for (int i = 0; i < map.PickupPoints.Length; i++)
            {
                MapPickupPoint pk = map.PickupPoints[i];
                GameObject go = new GameObject("Pickup_" + pk.Id);
                go.transform.SetParent(_worldRoot, false);
                go.transform.position = new Vector3(pk.Position.X, pk.Position.Y, 0f);
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sortingOrder = 6;

                switch (pk.Kind)
                {
                    case PickupKind.HealthPack:
                        sr.sprite = ProceduralArtFactory.GetCircleSprite("pk_hp", new Color(0.18f, 0.85f, 0.42f), Color.white, 32);
                        go.transform.localScale = new Vector3(0.68f, 0.68f, 1f);
                        break;
                    case PickupKind.AmmoCrate:
                        sr.sprite = ProceduralArtFactory.GetSolidSprite("pk_ammo", new Color(0.96f, 0.72f, 0.16f));
                        go.transform.localScale = new Vector3(0.65f, 0.52f, 1f);
                        break;
                    case PickupKind.JetpackCell:
                        sr.sprite = ProceduralArtFactory.GetCircleSprite("pk_jet", new Color(0.22f, 0.78f, 1f), Color.white, 32);
                        go.transform.localScale = new Vector3(0.62f, 0.62f, 1f);
                        break;
                    case PickupKind.WeaponDrop:
                        sr.sprite = ProceduralArtFactory.GetWeaponSprite(pk.WeaponId);
                        go.transform.localScale = new Vector3(0.95f, 0.95f, 1f);
                        break;
                }
                _pickupObjects.Add(go);
            }
        }

        private void BuildFxPools()
        {
            Sprite bulletSprite = ProceduralArtFactory.GetSolidSprite("proj_bullet", new Color(1f, 0.92f, 0.35f));
            for (int i = 0; i < GameplayConstants.MaxProjectilesPooled; i++)
            {
                GameObject go = new GameObject("Bullet_" + i);
                go.transform.SetParent(_worldRoot, false);
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = bulletSprite;
                sr.sortingOrder = 20;
                go.SetActive(false);
                _projectilePoolRenderers.Add(sr);
            }

            Sprite grenSprite = ProceduralArtFactory.GetWeaponSprite(WeaponId.Grenade);
            for (int i = 0; i < GameplayConstants.MaxGrenadesPooled; i++)
            {
                GameObject go = new GameObject("Grenade_" + i);
                go.transform.SetParent(_worldRoot, false);
                go.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = grenSprite;
                sr.sortingOrder = 21;
                go.SetActive(false);
                _grenadePoolRenderers.Add(sr);
            }

            Sprite expSprite = ProceduralArtFactory.GetCircleSprite("fx_exp", new Color(1f, 0.52f, 0.12f, 0.88f), new Color(1f, 0.92f, 0.35f, 0.9f), 64);
            for (int i = 0; i < 8; i++)
            {
                GameObject go = new GameObject("Explosion_" + i);
                go.transform.SetParent(_worldRoot, false);
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = expSprite;
                sr.sortingOrder = 24;
                go.SetActive(false);
                _explosions.Add(new ExplosionFx { Go = go, Sr = sr, Timer = 0f, Duration = 0.42f, MaxScale = 4f });
            }
        }

        public void TriggerExplosion(Vec2 pos, float radius)
        {
            _screenShake = Mathf.Max(_screenShake, 0.35f);
            for (int i = 0; i < _explosions.Count; i++)
            {
                ExplosionFx fx = _explosions[i];
                if (fx.Go.activeSelf) continue;
                fx.Go.transform.position = new Vector3(pos.X, pos.Y, 0f);
                fx.Timer = 0f;
                fx.Duration = 0.40f;
                fx.MaxScale = Mathf.Max(2.5f, radius * 2.0f);
                fx.Go.transform.localScale = Vector3.one * 0.4f;
                fx.Sr.color = new Color(1f, 0.58f, 0.14f, 0.92f);
                fx.Go.SetActive(true);
                return;
            }
        }

        public void SyncWorld(CombatSimulation sim, Vector2 cameraFocus, float dt)
        {
            if (_map == null || sim == null) return;

            // Update moving platforms.
            foreach (KeyValuePair<int, Transform> kv in _movingPlatformTransforms)
            {
                MapInteractable spec = _map.Interactables[kv.Key];
                RectF r = BDMiniWarriors.Domain.Characters.CharacterMotorSim.EvaluateMovingPlatformBounds(spec, sim.ElapsedSeconds);
                kv.Value.position = new Vector3(r.CenterX, r.CenterY, 0f);
            }

            // Update destructibles & drums.
            for (int i = 0; i < sim.Interactables.Count; i++)
            {
                GameObject go;
                if (_destructibleObjects.TryGetValue(i, out go) && go != null)
                {
                    go.SetActive(!sim.Interactables[i].IsDestroyed);
                }
            }

            // Bob pickups gently.
            float bob = Mathf.Sin(sim.ElapsedSeconds * 3.5f) * 0.14f;
            for (int i = 0; i < sim.Pickups.Count && i < _pickupObjects.Count; i++)
            {
                PickupRuntimeState pk = sim.Pickups[i];
                GameObject go = _pickupObjects[i];
                go.SetActive(pk.IsAvailable);
                if (pk.IsAvailable)
                {
                    go.transform.position = new Vector3(pk.Position.X, pk.Position.Y + bob, 0f);
                }
            }

            // Sync pooled projectiles.
            for (int i = 0; i < _projectilePoolRenderers.Count && i < sim.Projectiles.Capacity; i++)
            {
                ProjectileState p = sim.Projectiles.GetAt(i);
                SpriteRenderer sr = _projectilePoolRenderers[i];
                sr.gameObject.SetActive(p.IsActive);
                if (p.IsActive)
                {
                    sr.transform.position = new Vector3(p.Position.X, p.Position.Y, 0f);
                    float ang = Mathf.Atan2(p.Velocity.Y, p.Velocity.X) * Mathf.Rad2Deg;
                    sr.transform.rotation = Quaternion.Euler(0f, 0f, ang);
                    float len = p.Kind == ProjectileKind.HighVelocityRound ? 0.65f : 0.34f;
                    sr.transform.localScale = new Vector3(len, 0.10f, 1f);
                }
            }

            // Sync pooled grenades.
            for (int i = 0; i < _grenadePoolRenderers.Count && i < sim.Grenades.Capacity; i++)
            {
                GrenadeState g = sim.Grenades.GetAt(i);
                SpriteRenderer sr = _grenadePoolRenderers[i];
                sr.gameObject.SetActive(g.IsActive);
                if (g.IsActive)
                {
                    sr.transform.position = new Vector3(g.Position.X, g.Position.Y, 0f);
                    sr.transform.Rotate(0f, 0f, 360f * dt);
                }
            }

            // Advance explosion animations.
            for (int i = 0; i < _explosions.Count; i++)
            {
                ExplosionFx fx = _explosions[i];
                if (!fx.Go.activeSelf) continue;
                fx.Timer += dt;
                float t = Mathf.Clamp01(fx.Timer / fx.Duration);
                float sc = Mathf.Lerp(0.5f, fx.MaxScale, t);
                fx.Go.transform.localScale = new Vector3(sc, sc, 1f);
                fx.Sr.color = new Color(1f, Mathf.Lerp(0.75f, 0.2f, t), 0.12f, 1f - t);
                if (t >= 1f) fx.Go.SetActive(false);
            }

            // Camera follow clamped to map bounds + parallax sky drift.
            if (_cam != null)
            {
                float halfH = _cam.orthographicSize;
                float halfW = halfH * _cam.aspect;
                float targetX = Mathf.Clamp(cameraFocus.x, _map.WorldBounds.Left + halfW, Mathf.Max(_map.WorldBounds.Left + halfW, _map.WorldBounds.Right - halfW));
                float targetY = Mathf.Clamp(cameraFocus.y + 1.4f, _map.WorldBounds.Bottom + halfH, Mathf.Max(_map.WorldBounds.Bottom + halfH, _map.WorldBounds.Top - halfH));

                Vector3 cur = _cam.transform.position;
                Vector3 next = Vector3.Lerp(cur, new Vector3(targetX, targetY, -10f), Mathf.Clamp01(dt * 8f));
                if (_screenShake > 0f)
                {
                    _screenShake = Mathf.Max(0f, _screenShake - dt * 1.8f);
                    next.x += Random.Range(-_screenShake, _screenShake);
                    next.y += Random.Range(-_screenShake, _screenShake);
                }
                _cam.transform.position = next;

                if (_skyTransform != null)
                {
                    float px = (next.x - _map.WorldBounds.CenterX) * 0.45f;
                    float py = (next.y - _map.WorldBounds.CenterY) * 0.25f;
                    _skyTransform.position = new Vector3(_map.WorldBounds.CenterX + px, _map.WorldBounds.CenterY + 1.0f + py, 10f);
                }
            }
        }
    }
}
