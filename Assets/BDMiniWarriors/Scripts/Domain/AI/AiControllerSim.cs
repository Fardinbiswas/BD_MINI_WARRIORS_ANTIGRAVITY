using System;
using System.Collections.Generic;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;

namespace BDMiniWarriors.Domain.AI
{
    public sealed class AiBrainState
    {
        public int ActorId;
        public AiBehaviorState State = AiBehaviorState.Patrol;
        public float PatrolDir = 1f;
        public float StateTimer;
        public float ReactionTimer;
        public float DecisionCooldown;
        public float GrenadeCooldown = 4f;
        public uint NextSequence = 1;
        public int TargetActorId = -1;
    }

    /// <summary>
    /// Host/offline AI perception, navigation, cover/flank/boss FSM, and Fight Mode wave runner.
    /// Operates purely through CombatSimulation.SubmitValidatedInput — no internet or network required.
    /// </summary>
    public sealed class AiControllerSim
    {
        private readonly Dictionary<int, AiBrainState> _brains = new Dictionary<int, AiBrainState>();
        private readonly SeededRng _rng;
        public AiDifficulty Difficulty { get; private set; }

        public AiControllerSim(AiDifficulty difficulty, int seed)
        {
            Difficulty = difficulty;
            _rng = new SeededRng(seed);
        }

        public void RegisterBot(int actorId)
        {
            if (!_brains.ContainsKey(actorId))
            {
                _brains[actorId] = new AiBrainState
                {
                    ActorId = actorId,
                    State = AiBehaviorState.Patrol,
                    PatrolDir = _rng.Range(0f, 1f) > 0.5f ? 1f : -1f
                };
            }
        }

        public AiBrainState GetBrain(int actorId)
        {
            AiBrainState b;
            _brains.TryGetValue(actorId, out b);
            return b;
        }

        public void TickAll(CombatSimulation sim, float dt)
        {
            AiDifficultyProfile diff = AiCatalogData.GetDifficulty(Difficulty);

            for (int i = 0; i < sim.Actors.Count; i++)
            {
                CombatActorState bot = sim.Actors[i];
                if (!bot.IsBot || bot.IsDead) continue;

                AiBrainState brain;
                if (!_brains.TryGetValue(bot.ActorId, out brain))
                {
                    RegisterBot(bot.ActorId);
                    brain = _brains[bot.ActorId];
                }

                PlayerInputFrame input = DecideInput(sim, bot, brain, diff, dt);
                sim.SubmitValidatedInput(bot.ActorId, input);
            }
        }

        private PlayerInputFrame DecideInput(
            CombatSimulation sim,
            CombatActorState bot,
            AiBrainState brain,
            AiDifficultyProfile diff,
            float dt)
        {
            EnemyArchetypeSpec arch = AiCatalogData.GetArchetype(bot.Archetype);
            PlayerInputFrame input = new PlayerInputFrame();
            input.Sequence = brain.NextSequence++;

            brain.StateTimer += dt;
            if (brain.DecisionCooldown > 0f) brain.DecisionCooldown -= dt;
            if (brain.GrenadeCooldown > 0f) brain.GrenadeCooldown -= dt;

            CombatActorState target = FindBestTarget(sim, bot, arch.DetectionRange);
            Vec2 eye = new Vec2(bot.Motor.Position.X, bot.Motor.Position.Y + GameplayConstants.PlayerEyeHeight);

            if (target == null)
            {
                brain.State = AiBehaviorState.Patrol;
                brain.TargetActorId = -1;
                brain.ReactionTimer = diff.ReactionSeconds;

                if (bot.Motor.Position.X <= sim.Map.WorldBounds.Left + 3.0f) brain.PatrolDir = 1f;
                if (bot.Motor.Position.X >= sim.Map.WorldBounds.Right - 3.0f) brain.PatrolDir = -1f;
                if (brain.StateTimer > 3.2f)
                {
                    brain.StateTimer = 0f;
                    brain.PatrolDir = -brain.PatrolDir;
                }

                input.MoveX = brain.PatrolDir * 0.6f;
                input.AimDirection = new Vec2(brain.PatrolDir, 0f);
                return input;
            }

            brain.TargetActorId = target.ActorId;
            Vec2 targetCenter = new Vec2(target.Motor.Position.X, target.Motor.Position.Y + GameplayConstants.PlayerWeaponHeight);
            Vec2 delta = targetCenter - eye;
            float dist = delta.Magnitude;
            bool hasLos = sim.HasLineOfSight(eye, targetCenter);

            // FSM transition based on archetype, health, and line-of-sight.
            float hpFrac = bot.MaxHealth > 0 ? (float)bot.Health / bot.MaxHealth : 0f;
            if (hpFrac <= arch.RetreatHealthFraction && bot.Archetype != AiArchetype.Boss)
            {
                brain.State = AiBehaviorState.Retreat;
            }
            else if (bot.Archetype == AiArchetype.Boss && hasLos && brain.StateTimer > 4.0f)
            {
                brain.State = AiBehaviorState.BossBarrage;
                if (brain.StateTimer > 6.5f) brain.StateTimer = 0f;
            }
            else if (!hasLos)
            {
                brain.State = bot.Archetype == AiArchetype.CoverSeeking ? AiBehaviorState.SeekCover : AiBehaviorState.Approach;
            }
            else if (bot.Archetype == AiArchetype.Flanker && dist < arch.PreferredCombatRange + 4f)
            {
                brain.State = AiBehaviorState.Flank;
            }
            else if (dist > arch.PreferredCombatRange + 2.5f)
            {
                brain.State = AiBehaviorState.Approach;
            }
            else
            {
                brain.State = AiBehaviorState.Attack;
            }

            float dirSign = delta.X >= 0f ? 1f : -1f;

            // Movement & vertical platform/jetpack navigation.
            switch (brain.State)
            {
                case AiBehaviorState.Approach:
                    input.MoveX = dirSign * 0.9f;
                    break;
                case AiBehaviorState.Retreat:
                    input.MoveX = -dirSign * 0.95f;
                    if (bot.Motor.JetpackFuel > 0.6f && MathHelpers.Abs(delta.X) < 6f) input.JetpackHeld = true;
                    break;
                case AiBehaviorState.SeekCover:
                    input.MoveX = -dirSign * 0.45f;
                    break;
                case AiBehaviorState.Flank:
                    input.MoveX = dirSign * 0.85f;
                    if (bot.Motor.JetpackFuel > 0.7f && bot.Motor.Position.Y < target.Motor.Position.Y + 3.0f)
                    {
                        input.JetpackHeld = true;
                    }
                    break;
                case AiBehaviorState.BossBarrage:
                    input.MoveX = (float)Math.Sin(sim.ElapsedSeconds * 2.0f) * 0.75f;
                    break;
                case AiBehaviorState.Attack:
                    if (dist < arch.PreferredCombatRange * 0.55f) input.MoveX = -dirSign * 0.5f;
                    else input.MoveX = (float)Math.Sin(sim.ElapsedSeconds * 1.4f + bot.ActorId) * 0.35f;
                    break;
            }

            // Jump/jetpack if target is above or bot is near a hazard.
            if (target.Motor.Position.Y > bot.Motor.Position.Y + 1.8f && bot.Motor.IsGrounded)
            {
                input.JumpPressed = true;
                input.JumpHeld = true;
            }
            if (target.Motor.Position.Y > bot.Motor.Position.Y + 3.4f && bot.Motor.JetpackFuel > 0.4f)
            {
                input.JetpackHeld = true;
            }

            // Aim with difficulty-scaled angular inaccuracy.
            float baseAngle = (float)Math.Atan2(delta.Y, delta.X);
            float errRad = diff.AimErrorDegrees * (float)(Math.PI / 180.0);
            float aimAngle = baseAngle + _rng.Range(-errRad, errRad);
            input.AimDirection = new Vec2((float)Math.Cos(aimAngle), (float)Math.Sin(aimAngle));

            // Fire only after reaction delay and with LOS.
            if (hasLos)
            {
                if (brain.ReactionTimer > 0f)
                {
                    brain.ReactionTimer -= dt;
                }
                else
                {
                    float burstPhase = (sim.ElapsedSeconds * 1.7f + bot.ActorId * 0.37f) % 1.0f;
                    bool shouldBurst = brain.State == AiBehaviorState.BossBarrage || burstPhase <= diff.FireBurstDutyCycle;
                    input.FireHeld = shouldBurst;
                    input.FirePressed = shouldBurst;

                    if (arch.UsesGrenades && brain.GrenadeCooldown <= 0f && dist >= 4.5f && dist <= 13.5f && bot.Loadout.GrenadeCount > 0)
                    {
                        if (_rng.NextFloat01() < diff.GrenadeChance)
                        {
                            input.ThrowGrenadePressed = true;
                            brain.GrenadeCooldown = 6.5f;
                        }
                    }
                }
            }
            else
            {
                brain.ReactionTimer = diff.ReactionSeconds * 0.6f;
            }

            // Reload cleanly when magazine empties.
            if (bot.Loadout.ActiveSlot != null && bot.Loadout.ActiveSlot.AmmoInMag == 0)
            {
                input.ReloadPressed = true;
            }

            return input;
        }

        private CombatActorState FindBestTarget(CombatSimulation sim, CombatActorState bot, float range)
        {
            Vec2 eye = new Vec2(bot.Motor.Position.X, bot.Motor.Position.Y + GameplayConstants.PlayerEyeHeight);
            float rangeSq = range * range;
            CombatActorState best = null;
            float bestDistSq = float.MaxValue;

            for (int i = 0; i < sim.Actors.Count; i++)
            {
                CombatActorState candidate = sim.Actors[i];
                if (candidate.IsDead || candidate.ActorId == bot.ActorId) continue;
                if (!sim.CanDamage(bot.Team, candidate.Team)) continue;
                if (candidate.IsBot && sim.Config.Mode == GameMode.OfflineFight) continue;

                Vec2 cPos = new Vec2(candidate.Motor.Position.X, candidate.Motor.Position.Y + GameplayConstants.PlayerWeaponHeight);
                float dSq = Vec2.SqrDistance(eye, cPos);
                if (dSq <= rangeSq && dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    best = candidate;
                }
            }
            return best;
        }
    }

    /// <summary>Complete offline Fight Mode wave/round runner (zero network dependency).</summary>
    public sealed class OfflineFightMatchRunner
    {
        public CombatSimulation Simulation { get; private set; }
        public AiControllerSim Ai { get; private set; }
        public AiDifficulty Difficulty { get; private set; }
        public int CurrentWave { get; private set; }
        public int TotalWaves { get; private set; }
        public CombatActorState HumanPlayer { get; private set; }
        public bool IsVictory { get; private set; }

        private readonly CharacterId[] _botCharacters = new CharacterId[]
        {
            CharacterId.Nakib, CharacterId.Apurba, CharacterId.Riddhi, CharacterId.Afifa,
            CharacterId.Riya, CharacterId.Raka, CharacterId.Sharmila, CharacterId.Arisha
        };
        private readonly AiArchetype[] _waveOrder = new AiArchetype[]
        {
            AiArchetype.Patrol, AiArchetype.Aggressive, AiArchetype.CoverSeeking,
            AiArchetype.LongRange, AiArchetype.Flanker
        };

        public OfflineFightMatchRunner(
            MapId mapId,
            CharacterId playerCharacter,
            string playerName,
            AiDifficulty difficulty,
            int totalWaves,
            int durationSeconds,
            int seed)
        {
            Difficulty = difficulty;
            TotalWaves = MathHelpers.ClampInt(totalWaves, 1, 10);
            CurrentWave = 1;

            MatchConfig cfg = new MatchConfig
            {
                Mode = GameMode.OfflineFight,
                MapId = mapId,
                MatchDurationSeconds = durationSeconds,
                KillTarget = 0,
                FriendlyFire = false,
                AllowRespawn = true,
                RandomSeed = seed
            };

            Simulation = new CombatSimulation(cfg);
            Ai = new AiControllerSim(difficulty, seed + 17);

            HumanPlayer = Simulation.SpawnActor(0, playerName, playerCharacter, TeamId.Alpha, false, true, AiArchetype.Patrol, 0, true);
            SpawnWave(CurrentWave);
            Simulation.StartMatch();
        }

        private void SpawnWave(int waveNumber)
        {
            AiDifficultyProfile diff = AiCatalogData.GetDifficulty(Difficulty);
            int enemyCount = MathHelpers.ClampInt(1 + waveNumber, 2, 5);
            bool spawnBoss = waveNumber == TotalWaves;

            // Remove dead bots from previous wave by marking non-respawnable.
            for (int i = Simulation.Actors.Count - 1; i >= 0; i--)
            {
                if (Simulation.Actors[i].IsBot) Simulation.Actors.RemoveAt(i);
            }

            for (int e = 0; e < enemyCount; e++)
            {
                AiArchetype arch = (spawnBoss && e == 0) ? AiArchetype.Boss : _waveOrder[(waveNumber + e) % _waveOrder.Length];
                EnemyArchetypeSpec aSpec = AiCatalogData.GetArchetype(arch);
                int hp = (int)(aSpec.BaseHealth * diff.HealthMultiplier);
                CharacterId cId = _botCharacters[(waveNumber * 2 + e) % _botCharacters.Length];

                CombatActorState bot = Simulation.SpawnActor(
                    0,
                    aSpec.DisplayNameEnglish + " #" + (e + 1),
                    cId,
                    TeamId.Bravo,
                    true,
                    false,
                    arch,
                    hp,
                    false
                );
                bot.Loadout.EquipOrRefillWeapon(aSpec.PreferredWeapon);
                Ai.RegisterBot(bot.ActorId);
            }
        }

        public void Step(float dt, PlayerInputFrame humanInput)
        {
            if (Simulation.State != MatchState.Active) return;

            Simulation.SubmitValidatedInput(HumanPlayer.ActorId, humanInput);
            Ai.TickAll(Simulation, dt);
            Simulation.Step(dt);

            if (Simulation.State != MatchState.Active) return;

            int aliveBots = 0;
            for (int i = 0; i < Simulation.Actors.Count; i++)
            {
                if (Simulation.Actors[i].IsBot && !Simulation.Actors[i].IsDead) aliveBots++;
            }

            if (aliveBots == 0)
            {
                if (CurrentWave < TotalWaves)
                {
                    CurrentWave++;
                    SpawnWave(CurrentWave);
                }
                else
                {
                    IsVictory = true;
                    Simulation.ForceEndMatch();
                }
            }
        }
    }
}
