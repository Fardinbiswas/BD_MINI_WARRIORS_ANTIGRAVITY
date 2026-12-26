using System;
using System.Collections.Generic;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Maps;
using BDMiniWarriors.Domain.Weapons;

namespace BDMiniWarriors.Domain.Combat
{
    public sealed class MatchConfig
    {
        public GameMode Mode = GameMode.OfflineFight;
        public MapId MapId = MapId.Dhaka;
        public int MatchDurationSeconds = GameplayConstants.DefaultMatchDurationSec;
        public int KillTarget = GameplayConstants.DefaultKillTarget;
        public bool FriendlyFire = false;
        public bool AllowRespawn = true;
        public int RandomSeed = 20261219;
    }

    /// <summary>
    /// Host-authoritative, transport-agnostic fixed-timestep combat and match simulation.
    /// Clients send only PlayerInputFrame intent; never damage, kills, ammo, score, or results.
    /// </summary>
    public sealed class CombatSimulation
    {
        public MatchConfig Config { get; private set; }
        public MapSpec Map { get; private set; }
        public MatchState State { get; private set; }
        public float ElapsedSeconds { get; private set; }
        public float RemainingSeconds { get; private set; }
        public int AlphaTeamScore { get; private set; }
        public int BravoTeamScore { get; private set; }

        public readonly List<CombatActorState> Actors = new List<CombatActorState>();
        public readonly ObjectPool<ProjectileState> Projectiles = new ObjectPool<ProjectileState>(GameplayConstants.MaxProjectilesPooled);
        public readonly ObjectPool<GrenadeState> Grenades = new ObjectPool<GrenadeState>(GameplayConstants.MaxGrenadesPooled);
        public readonly List<PickupRuntimeState> Pickups = new List<PickupRuntimeState>();
        public readonly List<InteractableRuntimeState> Interactables = new List<InteractableRuntimeState>();
        public readonly List<MatchCombatEvent> FrameEvents = new List<MatchCombatEvent>(64);

        private readonly Dictionary<int, PlayerInputFrame> _pendingInputs = new Dictionary<int, PlayerInputFrame>();
        private readonly SeededRng _rng;
        private int _nextActorId = 1;
        private int _nextProjectileId = 1;
        private int _nextGrenadeId = 1;

        public CombatSimulation(MatchConfig config)
        {
            Config = config ?? new MatchConfig();
            Map = MapCatalogData.GetById(Config.MapId);
            _rng = new SeededRng(Config.RandomSeed);
            State = MatchState.Lobby;
            RemainingSeconds = Config.MatchDurationSeconds;

            BuildRuntimePickupsAndInteractables();
        }

        private void BuildRuntimePickupsAndInteractables()
        {
            Pickups.Clear();
            if (Map.PickupPoints != null)
            {
                for (int i = 0; i < Map.PickupPoints.Length; i++)
                {
                    MapPickupPoint pk = Map.PickupPoints[i];
                    Pickups.Add(new PickupRuntimeState
                    {
                        Id = pk.Id,
                        Position = pk.Position,
                        Kind = pk.Kind,
                        WeaponId = pk.WeaponId,
                        RespawnSeconds = pk.RespawnSeconds > 0f ? pk.RespawnSeconds : GameplayConstants.DefaultPickupRespawnSec,
                        IsAvailable = true,
                        RespawnTimer = 0f
                    });
                }
            }

            Interactables.Clear();
            if (Map.Interactables != null)
            {
                for (int i = 0; i < Map.Interactables.Length; i++)
                {
                    Interactables.Add(new InteractableRuntimeState
                    {
                        Index = i,
                        RemainingHealth = Map.Interactables[i].Health > 0 ? Map.Interactables[i].Health : 100,
                        IsDestroyed = false
                    });
                }
            }
        }

        public CombatActorState SpawnActor(
            ulong clientId,
            string displayName,
            CharacterId characterId,
            TeamId team,
            bool isBot,
            bool isHost,
            AiArchetype archetype,
            int maxHealthOverride,
            bool canRespawn)
        {
            // Enforce strict six-human cap including host on LAN modes.
            if (!isBot && Config.Mode != GameMode.OfflineFight)
            {
                int currentHumans = CountHumanActors();
                if (currentHumans >= GameRules.MaxLanHumanPlayers)
                {
                    return null;
                }
            }

            CharacterSpec spec = CharacterRosterData.GetById(characterId);
            Vec2 spawnPos = PickSafeSpawnPosition(team, isBot);

            CombatActorState actor = new CombatActorState();
            actor.ActorId = _nextActorId++;
            actor.ClientId = clientId;
            actor.DisplayName = string.IsNullOrEmpty(displayName) ? spec.DisplayNameEnglish : displayName;
            actor.IsBot = isBot;
            actor.IsHost = isHost;
            actor.Archetype = archetype;
            actor.Team = team;
            actor.CharacterId = characterId;
            actor.Spec = spec;
            actor.MaxHealth = maxHealthOverride > 0 ? maxHealthOverride : spec.MaxHealth;
            actor.Health = actor.MaxHealth;
            actor.CanRespawn = canRespawn;
            actor.InvulnerableTimer = GameplayConstants.RespawnInvulnerabilitySec;

            CharacterMotorSim.Reset(actor.Motor, spawnPos, spec.JetpackFuelSeconds);
            actor.Loadout.Initialize(spec.StarterWeapon, WeaponId.Pistol);

            Actors.Add(actor);
            return actor;
        }

        public int CountHumanActors()
        {
            int count = 0;
            for (int i = 0; i < Actors.Count; i++)
            {
                if (!Actors[i].IsBot) count++;
            }
            return count;
        }

        public CombatActorState GetActorById(int actorId)
        {
            for (int i = 0; i < Actors.Count; i++)
            {
                if (Actors[i].ActorId == actorId) return Actors[i];
            }
            return null;
        }

        public void StartMatch()
        {
            State = MatchState.Active;
            ElapsedSeconds = 0f;
            RemainingSeconds = Config.MatchDurationSeconds;
            AlphaTeamScore = 0;
            BravoTeamScore = 0;
            EmitEvent(MatchCombatEvent.EventKind.MatchStarted, -1, -1, WeaponId.Pistol, Vec2.Zero, 0, VoiceLineId.MatchStart);
        }

        public void SetPaused(bool paused)
        {
            if (State == MatchState.Active && paused) State = MatchState.Paused;
            else if (State == MatchState.Paused && !paused) State = MatchState.Active;
        }

        /// <summary>
        /// Validates and queues an input frame from a local player, AI controller, or remote LAN client.
        /// Strictly rejects malformed, non-finite, or out-of-order sequences.
        /// </summary>
        public bool SubmitValidatedInput(int actorId, PlayerInputFrame input)
        {
            CombatActorState actor = GetActorById(actorId);
            if (actor == null) return false;
            if (!MathHelpers.IsFinite(input.MoveX) || !input.AimDirection.IsFinite) return false;
            if (input.Sequence != 0 && input.Sequence <= actor.LastProcessedInputSeq) return false;

            input.MoveX = MathHelpers.Clamp(input.MoveX, -1f, 1f);
            if (input.AimDirection.SqrMagnitude > 0.0001f)
            {
                input.AimDirection = input.AimDirection.Normalized;
            }
            else
            {
                input.AimDirection = new Vec2(actor.Motor.Facing, 0f);
            }

            if (input.Sequence != 0) actor.LastProcessedInputSeq = input.Sequence;
            _pendingInputs[actorId] = input;
            return true;
        }

        public void Step(float dt)
        {
            FrameEvents.Clear();
            if (State != MatchState.Active) return;

            ElapsedSeconds += dt;
            if (Config.MatchDurationSeconds > 0)
            {
                RemainingSeconds = MathHelpers.Max(0f, Config.MatchDurationSeconds - ElapsedSeconds);
                if (RemainingSeconds <= 0f)
                {
                    EndMatch();
                    return;
                }
            }

            UpdatePickups(dt);
            UpdateActors(dt);
            UpdateProjectiles(dt);
            UpdateGrenades(dt);
            CheckWinCondition();
        }

        private void UpdatePickups(float dt)
        {
            for (int i = 0; i < Pickups.Count; i++)
            {
                PickupRuntimeState pk = Pickups[i];
                if (!pk.IsAvailable)
                {
                    pk.RespawnTimer -= dt;
                    if (pk.RespawnTimer <= 0f)
                    {
                        pk.IsAvailable = true;
                        pk.RespawnTimer = 0f;
                    }
                }
            }
        }

        private void UpdateActors(float dt)
        {
            for (int i = 0; i < Actors.Count; i++)
            {
                CombatActorState a = Actors[i];
                if (a.InvulnerableTimer > 0f) a.InvulnerableTimer = MathHelpers.Max(0f, a.InvulnerableTimer - dt);
                if (a.HurtTimer > 0f) a.HurtTimer = MathHelpers.Max(0f, a.HurtTimer - dt);
                if (a.ShootAnimTimer > 0f) a.ShootAnimTimer = MathHelpers.Max(0f, a.ShootAnimTimer - dt);

                if (a.IsDead)
                {
                    if (a.CanRespawn)
                    {
                        a.RespawnTimer -= dt;
                        if (a.RespawnTimer <= 0f)
                        {
                            RespawnActor(a);
                        }
                    }
                    continue;
                }

                PlayerInputFrame input;
                if (!_pendingInputs.TryGetValue(a.ActorId, out input))
                {
                    input = new PlayerInputFrame();
                }

                a.Loadout.Tick(dt);

                if (input.RequestedWeaponSlot >= 0)
                {
                    a.Loadout.TrySwitchTo(input.RequestedWeaponSlot);
                }
                else if (input.WeaponSwitchDelta != 0)
                {
                    a.Loadout.CycleWeapon(input.WeaponSwitchDelta);
                }

                if (input.ReloadPressed)
                {
                    if (a.Loadout.TryStartReload())
                    {
                        EmitEvent(MatchCombatEvent.EventKind.ReloadStarted, a.ActorId, -1, a.Loadout.ActiveSlot.Id, a.Motor.Position, 0, VoiceLineId.OutOfAmmo);
                    }
                }

                bool firedThisTick = false;
                WeaponSlotState activeSlot = a.Loadout.ActiveSlot;
                if (activeSlot != null)
                {
                    WeaponSpec activeSpec = WeaponCatalogData.GetById(activeSlot.Id);
                    bool wantsFire = activeSpec.IsAutomatic ? input.FireHeld : (input.FirePressed || input.FireHeld);
                    if (wantsFire)
                    {
                        WeaponSpec firedSpec;
                        bool justHitEmpty;
                        if (a.Loadout.TryConsumeShot(out firedSpec, out justHitEmpty))
                        {
                            FireWeaponProjectiles(a, firedSpec, activeSlot.UpgradeTier, input.AimDirection);
                            firedThisTick = true;
                            a.ShootAnimTimer = 0.14f;
                        }
                        if (justHitEmpty)
                        {
                            EmitEvent(MatchCombatEvent.EventKind.OutOfAmmo, a.ActorId, -1, activeSlot.Id, a.Motor.Position, 0, VoiceLineId.OutOfAmmo);
                        }
                    }
                }

                if (input.ThrowGrenadePressed)
                {
                    WeaponSpec grenSpec;
                    if (a.Loadout.TryConsumeGrenade(out grenSpec))
                    {
                        ThrowGrenade(a, grenSpec, input.AimDirection);
                    }
                }

                CharacterMotorSim.Step(
                    a.Motor,
                    a.Spec,
                    input,
                    Map,
                    dt,
                    ElapsedSeconds,
                    firedThisTick || a.ShootAnimTimer > 0f,
                    a.Loadout.IsReloading,
                    a.HurtTimer > 0f,
                    a.IsDead,
                    State == MatchState.Ended
                );

                // Clear one-shot edge buttons after processing this tick.
                input.JumpPressed = false;
                input.FirePressed = false;
                input.ReloadPressed = false;
                input.ThrowGrenadePressed = false;
                input.WeaponSwitchDelta = 0;
                input.RequestedWeaponSlot = -1;
                _pendingInputs[a.ActorId] = input;

                CheckHazards(a, dt);
                CheckPickupCollection(a);
            }
        }

        private void FireWeaponProjectiles(CombatActorState shooter, WeaponSpec spec, int upgradeTier, Vec2 rawAimDir)
        {
            Vec2 dir = rawAimDir.SqrMagnitude > 0.0001f ? rawAimDir.Normalized : new Vec2(shooter.Motor.Facing, 0f);
            Vec2 muzzle = new Vec2(
                shooter.Motor.Position.X + dir.X * 0.52f,
                shooter.Motor.Position.Y + GameplayConstants.PlayerWeaponHeight + dir.Y * 0.25f
            );

            int damage = WeaponCatalogData.ComputeEffectiveDamage(spec, upgradeTier);
            float baseAngle = (float)Math.Atan2(dir.Y, dir.X);
            float totalSpreadRad = (spec.SpreadDegrees + shooter.Loadout.RecoilDegrees * 0.4f) * (float)(Math.PI / 180.0);

            for (int p = 0; p < spec.PelletsPerShot; p++)
            {
                ProjectileState proj = Projectiles.Acquire();
                if (proj == null) break;

                float jitter = totalSpreadRad > 0f ? _rng.Range(-totalSpreadRad * 0.5f, totalSpreadRad * 0.5f) : 0f;
                float angle = baseAngle + jitter;
                Vec2 pDir = new Vec2((float)Math.Cos(angle), (float)Math.Sin(angle));

                proj.Id = _nextProjectileId++;
                proj.OwnerActorId = shooter.ActorId;
                proj.OwnerTeam = shooter.Team;
                proj.WeaponId = spec.Id;
                proj.Kind = spec.ProjectileKind;
                proj.Position = muzzle;
                proj.Velocity = pDir * spec.ProjectileSpeed;
                proj.Damage = damage;
                proj.DistanceTraveled = 0f;
                proj.MaxRange = spec.MaxRangeMeters;
            }

            shooter.ShotsFired++;
            EmitEvent(MatchCombatEvent.EventKind.WeaponFired, shooter.ActorId, -1, spec.Id, muzzle, damage, VoiceLineId.EnemyAhead);
        }

        private void ThrowGrenade(CombatActorState thrower, WeaponSpec spec, Vec2 rawAimDir)
        {
            GrenadeState g = Grenades.Acquire();
            if (g == null) return;

            Vec2 dir = rawAimDir.SqrMagnitude > 0.0001f ? rawAimDir.Normalized : new Vec2(thrower.Motor.Facing, 0.35f).Normalized;
            Vec2 start = new Vec2(thrower.Motor.Position.X + dir.X * 0.45f, thrower.Motor.Position.Y + GameplayConstants.PlayerEyeHeight);

            g.Id = _nextGrenadeId++;
            g.OwnerActorId = thrower.ActorId;
            g.OwnerTeam = thrower.Team;
            g.Position = start;
            g.Velocity = new Vec2(dir.X * spec.ProjectileSpeed, dir.Y * spec.ProjectileSpeed + 4.5f);
            g.FuseRemaining = spec.FuseSeconds;
            g.BlastRadius = spec.BlastRadius;
            g.BlastDamage = spec.DamagePerProjectile;
            g.WarningIssued = false;

            EmitEvent(MatchCombatEvent.EventKind.GrenadeThrown, thrower.ActorId, -1, WeaponId.Grenade, start, 0, VoiceLineId.GrenadeWatchOut);
        }

        private void UpdateProjectiles(float dt)
        {
            for (int i = 0; i < Projectiles.Capacity; i++)
            {
                ProjectileState p = Projectiles.GetAt(i);
                if (!p.IsActive) continue;

                Vec2 prev = p.Position;
                Vec2 step = p.Velocity * dt;
                Vec2 next = prev + step;
                float stepLen = step.Magnitude;
                p.DistanceTraveled += stepLen;

                // World bounds or range expiry.
                if (p.DistanceTraveled >= p.MaxRange || !Map.WorldBounds.Contains(next))
                {
                    Projectiles.Release(p);
                    continue;
                }

                // Check solid platform occlusion.
                float wallHitT;
                if (CheckSolidSegmentHit(prev, next, out wallHitT))
                {
                    Vec2 hitPos = Vec2.Lerp(prev, next, wallHitT);
                    EmitEvent(MatchCombatEvent.EventKind.ProjectileHitWall, p.OwnerActorId, -1, p.WeaponId, hitPos, 0, VoiceLineId.EnemyAhead);
                    Projectiles.Release(p);
                    continue;
                }

                // Check destructible interactables & explosive drums.
                if (CheckInteractableProjectileHit(p, prev, next))
                {
                    Projectiles.Release(p);
                    continue;
                }

                // Check living actor hitboxes.
                bool hitActor = false;
                for (int a = 0; a < Actors.Count; a++)
                {
                    CombatActorState target = Actors[a];
                    if (target.IsDead || target.ActorId == p.OwnerActorId) continue;
                    if (!CanDamage(p.OwnerTeam, target.Team)) continue;

                    RectF box = CharacterMotorSim.GetActorBounds(target.Motor.Position);
                    float t;
                    if (box.IntersectsSegment(prev, next, out t))
                    {
                        Vec2 hitPos = Vec2.Lerp(prev, next, t);
                        CombatActorState attacker = GetActorById(p.OwnerActorId);
                        if (attacker != null) attacker.ShotsHit++;
                        ApplyDamage(target, p.OwnerActorId, p.WeaponId, p.Damage, hitPos);
                        EmitEvent(MatchCombatEvent.EventKind.ProjectileHitActor, p.OwnerActorId, target.ActorId, p.WeaponId, hitPos, p.Damage, VoiceLineId.EnemyAhead);
                        hitActor = true;
                        break;
                    }
                }

                if (hitActor)
                {
                    Projectiles.Release(p);
                }
                else
                {
                    p.Position = next;
                }
            }
        }

        private void UpdateGrenades(float dt)
        {
            for (int i = 0; i < Grenades.Capacity; i++)
            {
                GrenadeState g = Grenades.GetAt(i);
                if (!g.IsActive) continue;

                g.FuseRemaining -= dt;
                g.Velocity.Y += GameplayConstants.Gravity * 0.72f * dt;
                Vec2 next = g.Position + g.Velocity * dt;

                // Bounce off solid platforms and world floor/walls.
                bool bounced = false;
                if (Map.Platforms != null)
                {
                    for (int p = 0; p < Map.Platforms.Length; p++)
                    {
                        if (Map.Platforms[p].Kind != PlatformKind.Solid) continue;
                        RectF r = Map.Platforms[p].Bounds;
                        if (r.Contains(next))
                        {
                            if (g.Position.Y >= r.Top || g.Position.Y <= r.Bottom)
                            {
                                g.Velocity.Y = -g.Velocity.Y * 0.45f;
                                g.Velocity.X *= 0.72f;
                            }
                            else
                            {
                                g.Velocity.X = -g.Velocity.X * 0.55f;
                            }
                            bounced = true;
                            break;
                        }
                    }
                }

                if (!bounced)
                {
                    g.Position = next;
                }

                if (g.Position.X < Map.WorldBounds.Left) { g.Position.X = Map.WorldBounds.Left; g.Velocity.X = MathHelpers.Abs(g.Velocity.X) * 0.5f; }
                if (g.Position.X > Map.WorldBounds.Right) { g.Position.X = Map.WorldBounds.Right; g.Velocity.X = -MathHelpers.Abs(g.Velocity.X) * 0.5f; }
                if (g.Position.Y < Map.WorldBounds.Bottom) { g.Position.Y = Map.WorldBounds.Bottom; g.Velocity.Y = MathHelpers.Abs(g.Velocity.Y) * 0.4f; g.Velocity.X *= 0.7f; }

                // Emit grenade warning when fuse nears end near any actor.
                if (!g.WarningIssued && g.FuseRemaining < 1.25f)
                {
                    g.WarningIssued = true;
                    EmitEvent(MatchCombatEvent.EventKind.GrenadeWarning, g.OwnerActorId, -1, WeaponId.Grenade, g.Position, 0, VoiceLineId.GrenadeWatchOut);
                }

                if (g.FuseRemaining <= 0f)
                {
                    DetonateExplosion(g.Position, g.BlastRadius, g.BlastDamage, g.OwnerActorId, g.OwnerTeam, WeaponId.Grenade);
                    Grenades.Release(g);
                }
            }
        }

        private void DetonateExplosion(Vec2 center, float radius, int maxDamage, int ownerActorId, TeamId ownerTeam, WeaponId sourceWeapon)
        {
            EmitEvent(MatchCombatEvent.EventKind.Explosion, ownerActorId, -1, sourceWeapon, center, maxDamage, VoiceLineId.GrenadeWatchOut);

            for (int i = 0; i < Actors.Count; i++)
            {
                CombatActorState a = Actors[i];
                if (a.IsDead) continue;
                // Self-damage allowed on own grenade at 60% scale; teammates protected when FriendlyFire is off.
                bool isSelf = a.ActorId == ownerActorId;
                if (!isSelf && !CanDamage(ownerTeam, a.Team)) continue;

                Vec2 actorCenter = new Vec2(a.Motor.Position.X, a.Motor.Position.Y + GameplayConstants.PlayerHeight * 0.5f);
                float dist = Vec2.Distance(center, actorCenter);
                if (dist <= radius)
                {
                    float falloff = 1f - (dist / radius) * 0.65f;
                    int dmg = (int)(maxDamage * falloff * (isSelf ? 0.6f : 1f));
                    if (dmg > 0)
                    {
                        ApplyDamage(a, ownerActorId, sourceWeapon, dmg, actorCenter);
                    }
                }
            }
        }

        private bool CheckSolidSegmentHit(Vec2 p0, Vec2 p1, out float minT)
        {
            minT = 2f;
            bool hit = false;
            if (Map.Platforms != null)
            {
                for (int i = 0; i < Map.Platforms.Length; i++)
                {
                    if (Map.Platforms[i].Kind != PlatformKind.Solid) continue;
                    float t;
                    if (Map.Platforms[i].Bounds.IntersectsSegment(p0, p1, out t) && t < minT)
                    {
                        minT = t;
                        hit = true;
                    }
                }
            }
            return hit;
        }

        private bool CheckInteractableProjectileHit(ProjectileState proj, Vec2 p0, Vec2 p1)
        {
            if (Map.Interactables == null) return false;
            for (int i = 0; i < Map.Interactables.Length; i++)
            {
                InteractableRuntimeState rt = Interactables[i];
                if (rt.IsDestroyed) continue;
                MapInteractable spec = Map.Interactables[i];
                if (spec.Kind != InteractableKind.ExplosiveDrum && spec.Kind != InteractableKind.DestructibleCover) continue;

                float t;
                if (spec.Bounds.IntersectsSegment(p0, p1, out t))
                {
                    rt.RemainingHealth -= proj.Damage;
                    if (rt.RemainingHealth <= 0)
                    {
                        rt.IsDestroyed = true;
                        if (spec.Kind == InteractableKind.ExplosiveDrum)
                        {
                            Vec2 c = new Vec2(spec.Bounds.CenterX, spec.Bounds.CenterY);
                            DetonateExplosion(c, spec.BlastRadius, spec.BlastDamage, proj.OwnerActorId, TeamId.None, WeaponId.Grenade);
                        }
                    }
                    return true;
                }
            }
            return false;
        }

        private void CheckHazards(CombatActorState a, float dt)
        {
            if (Map.Hazards == null || a.IsDead) return;
            RectF box = CharacterMotorSim.GetActorBounds(a.Motor.Position);
            for (int i = 0; i < Map.Hazards.Length; i++)
            {
                MapHazard hz = Map.Hazards[i];
                if (!box.Overlaps(hz.Bounds)) continue;
                a.HazardTickTimer -= dt;
                if (a.HazardTickTimer <= 0f)
                {
                    a.HazardTickTimer = hz.TickIntervalSec > 0.1f ? hz.TickIntervalSec : 0.75f;
                    ApplyDamage(a, -1, WeaponId.Pistol, hz.DamagePerTick, a.Motor.Position);
                }
                return;
            }
            a.HazardTickTimer = 0f;
        }

        private void CheckPickupCollection(CombatActorState a)
        {
            Vec2 actorCenter = new Vec2(a.Motor.Position.X, a.Motor.Position.Y + GameplayConstants.PlayerHeight * 0.5f);
            float r2 = GameplayConstants.PickupCollectRadius * GameplayConstants.PickupCollectRadius;

            for (int i = 0; i < Pickups.Count; i++)
            {
                PickupRuntimeState pk = Pickups[i];
                if (!pk.IsAvailable) continue;
                if (Vec2.SqrDistance(actorCenter, pk.Position) > r2) continue;

                if (pk.Kind == PickupKind.HealthPack)
                {
                    if (a.Health >= a.MaxHealth) continue;
                    a.Health = MathHelpers.ClampInt(a.Health + 40, 0, a.MaxHealth);
                }
                else if (pk.Kind == PickupKind.AmmoCrate)
                {
                    a.Loadout.RefillAmmoCrate();
                }
                else if (pk.Kind == PickupKind.JetpackCell)
                {
                    a.Motor.JetpackFuel = a.Motor.JetpackMaxFuel;
                }
                else if (pk.Kind == PickupKind.WeaponDrop)
                {
                    a.Loadout.EquipOrRefillWeapon(pk.WeaponId);
                }

                pk.IsAvailable = false;
                pk.RespawnTimer = pk.RespawnSeconds;
                EmitEvent(MatchCombatEvent.EventKind.PickupCollected, a.ActorId, -1, pk.WeaponId, pk.Position, (int)pk.Kind, VoiceLineId.WellPlayed);
            }
        }

        public bool CanDamage(TeamId attackerTeam, TeamId targetTeam)
        {
            if (Config.Mode == GameMode.LanTeamDeathmatch)
            {
                if (attackerTeam != TeamId.None && attackerTeam == targetTeam && !Config.FriendlyFire)
                {
                    return false;
                }
            }
            return true;
        }

        private void ApplyDamage(CombatActorState victim, int attackerId, WeaponId weaponId, int amount, Vec2 hitPos)
        {
            if (victim.IsDead || victim.InvulnerableTimer > 0f || amount <= 0) return;

            victim.Health = MathHelpers.ClampInt(victim.Health - amount, 0, victim.MaxHealth);
            victim.HurtTimer = 0.16f;

            CombatActorState attacker = attackerId >= 0 ? GetActorById(attackerId) : null;
            if (attacker != null && attacker.ActorId != victim.ActorId)
            {
                attacker.DamageDealt += amount;
            }

            EmitEvent(MatchCombatEvent.EventKind.ActorHurt, attackerId, victim.ActorId, weaponId, hitPos, amount, VoiceLineId.EnemyBehind);

            if (victim.Health <= 0)
            {
                victim.IsDead = true;
                victim.Deaths++;
                victim.RespawnTimer = GameplayConstants.RespawnDelaySec;
                victim.Motor.CurrentAnimState = CharacterAnimState.Death;

                if (attacker != null && attacker.ActorId != victim.ActorId)
                {
                    attacker.Kills++;
                    attacker.Score += 100;
                    if (attacker.Team == TeamId.Alpha) AlphaTeamScore++;
                    else if (attacker.Team == TeamId.Bravo) BravoTeamScore++;

                    if (ElapsedSeconds - attacker.LastKillTime <= GameplayConstants.DoubleKillWindowSec)
                    {
                        attacker.MultiKillCount++;
                        EmitEvent(MatchCombatEvent.EventKind.DoubleKill, attacker.ActorId, victim.ActorId, weaponId, hitPos, attacker.MultiKillCount, VoiceLineId.DoubleKill);
                    }
                    else
                    {
                        attacker.MultiKillCount = 1;
                    }
                    attacker.LastKillTime = ElapsedSeconds;
                }

                EmitEvent(MatchCombatEvent.EventKind.ActorKilled, attackerId, victim.ActorId, weaponId, victim.Motor.Position, victim.Kills, VoiceLineId.WellPlayed);
            }
        }

        private void RespawnActor(CombatActorState actor)
        {
            Vec2 pos = PickSafeSpawnPosition(actor.Team, actor.IsBot);
            actor.IsDead = false;
            actor.Health = actor.MaxHealth;
            actor.InvulnerableTimer = GameplayConstants.RespawnInvulnerabilitySec;
            CharacterMotorSim.Reset(actor.Motor, pos, actor.Spec.JetpackFuelSeconds);
            actor.Loadout.Initialize(actor.Spec.StarterWeapon, WeaponId.Pistol);
            EmitEvent(MatchCombatEvent.EventKind.ActorRespawned, actor.ActorId, actor.ActorId, actor.Spec.StarterWeapon, pos, 0, VoiceLineId.StartAgain);
        }

        private Vec2 PickSafeSpawnPosition(TeamId team, bool isBot)
        {
            if (Map.SpawnPoints == null || Map.SpawnPoints.Length == 0)
            {
                return new Vec2(Map.WorldBounds.CenterX, Map.WorldBounds.Bottom + 2.0f);
            }

            Vec2 best = Map.SpawnPoints[0].Position;
            float bestScore = -1f;

            for (int i = 0; i < Map.SpawnPoints.Length; i++)
            {
                MapSpawnPoint sp = Map.SpawnPoints[i];
                float score = 10f;
                if (sp.IsEnemySpawn == isBot) score += 4f;
                if (team != TeamId.None && sp.PreferredTeam == team) score += 5f;

                float minEnemyDist = 999f;
                for (int a = 0; a < Actors.Count; a++)
                {
                    if (Actors[a].IsDead) continue;
                    float d = Vec2.Distance(sp.Position, Actors[a].Motor.Position);
                    if (d < minEnemyDist) minEnemyDist = d;
                }
                score += MathHelpers.Min(minEnemyDist, 15f) + _rng.Range(0f, 1.5f);

                if (score > bestScore)
                {
                    bestScore = score;
                    best = sp.Position;
                }
            }
            return best;
        }

        private void CheckWinCondition()
        {
            if (Config.KillTarget <= 0) return;

            if (Config.Mode == GameMode.LanTeamDeathmatch)
            {
                if (AlphaTeamScore >= Config.KillTarget || BravoTeamScore >= Config.KillTarget)
                {
                    EndMatch();
                }
            }
            else if (Config.Mode == GameMode.LanFreeForAll)
            {
                for (int i = 0; i < Actors.Count; i++)
                {
                    if (Actors[i].Kills >= Config.KillTarget)
                    {
                        EndMatch();
                        return;
                    }
                }
            }
        }

        public void ForceEndMatch()
        {
            if (State != MatchState.Ended) EndMatch();
        }

        private void EndMatch()
        {
            State = MatchState.Ended;
            EmitEvent(MatchCombatEvent.EventKind.MatchEnded, -1, -1, WeaponId.Pistol, Vec2.Zero, 0, VoiceLineId.WeWon);
        }

        public MatchResultSummary BuildResultSummary()
        {
            MatchResultSummary summary = new MatchResultSummary();
            summary.Mode = Config.Mode;
            summary.MapId = Config.MapId;
            summary.DurationSeconds = ElapsedSeconds;

            List<CombatActorState> sorted = new List<CombatActorState>(Actors);
            sorted.Sort(delegate(CombatActorState a, CombatActorState b)
            {
                int k = b.Kills.CompareTo(a.Kills);
                if (k != 0) return k;
                int s = b.Score.CompareTo(a.Score);
                if (s != 0) return s;
                return a.Deaths.CompareTo(b.Deaths);
            });

            if (Config.Mode == GameMode.LanTeamDeathmatch)
            {
                summary.WinningTeam = AlphaTeamScore >= BravoTeamScore ? TeamId.Alpha : TeamId.Bravo;
                summary.WinningActorId = sorted.Count > 0 ? sorted[0].ActorId : -1;
            }
            else
            {
                summary.WinningActorId = sorted.Count > 0 ? sorted[0].ActorId : -1;
                summary.WinningTeam = sorted.Count > 0 ? sorted[0].Team : TeamId.None;
            }

            for (int i = 0; i < sorted.Count; i++)
            {
                CombatActorState a = sorted[i];
                bool isWinner = (Config.Mode == GameMode.LanTeamDeathmatch)
                    ? a.Team == summary.WinningTeam
                    : a.ActorId == summary.WinningActorId;
                int xp = 40 + a.Kills * 25 + (isWinner ? 80 : 20);
                int coins = 25 + a.Kills * 15 + (isWinner ? 60 : 10);

                summary.Standings.Add(new PlayerMatchResultEntry
                {
                    ActorId = a.ActorId,
                    DisplayName = a.DisplayName,
                    IsBot = a.IsBot,
                    CharacterId = a.CharacterId,
                    Team = a.Team,
                    Kills = a.Kills,
                    Deaths = a.Deaths,
                    Score = a.Score,
                    AccuracyPercent = a.ComputeAccuracyPercent(),
                    XpEarned = a.IsBot ? 0 : xp,
                    CoinsEarned = a.IsBot ? 0 : coins
                });
            }

            return summary;
        }

        public bool HasLineOfSight(Vec2 from, Vec2 to)
        {
            float hitT;
            return !CheckSolidSegmentHit(from, to, out hitT);
        }

        private void EmitEvent(
            MatchCombatEvent.EventKind kind,
            int sourceId,
            int targetId,
            WeaponId weapon,
            Vec2 pos,
            int val,
            VoiceLineId voice)
        {
            if (FrameEvents.Count >= 64) return;
            FrameEvents.Add(new MatchCombatEvent
            {
                Kind = kind,
                SourceActorId = sourceId,
                TargetActorId = targetId,
                WeaponId = weapon,
                Position = pos,
                Value = val,
                SuggestedVoiceLine = voice
            });
        }
    }
}
