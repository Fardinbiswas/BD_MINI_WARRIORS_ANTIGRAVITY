using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.AI;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Multiplayer;

namespace BDMiniWarriors.Runtime
{
    /// <summary>
    /// Completely offline Fight Mode / Training Arena session implementing ISessionService.
    /// Zero network, Relay, or internet dependency — plays cleanly in airplane mode.
    /// </summary>
    public sealed class OfflineSession : ISessionService
    {
        public GameMode Mode { get { return GameMode.OfflineFight; } }
        public MatchState State { get { return _sim.State; } }
        public CombatSimulation Simulation { get { return _sim; } }
        public int LocalActorId { get { return _localActor.ActorId; } }
        public bool IsHostAuthority { get { return true; } }

        public bool IsTrainingMode { get; private set; }
        public OfflineFightMatchRunner FightRunner { get; private set; }

        private readonly CombatSimulation _sim;
        private readonly CombatActorState _localActor;
        private PlayerInputFrame _queuedInput;
        private bool _hasQueuedInput;

        private OfflineSession(CombatSimulation sim, CombatActorState localActor, OfflineFightMatchRunner runner, bool training)
        {
            _sim = sim;
            _localActor = localActor;
            FightRunner = runner;
            IsTrainingMode = training;
        }

        public static OfflineSession CreateFightMode(
            MapId mapId,
            CharacterId characterId,
            string playerName,
            AiDifficulty difficulty,
            int waves,
            int durationSeconds)
        {
            OfflineFightMatchRunner runner = new OfflineFightMatchRunner(
                mapId,
                characterId,
                playerName,
                difficulty,
                waves,
                durationSeconds,
                System.Environment.TickCount
            );
            return new OfflineSession(runner.Simulation, runner.HumanPlayer, runner, false);
        }

        public static OfflineSession CreateTrainingArena(MapId mapId, CharacterId characterId, string playerName)
        {
            MatchConfig cfg = new MatchConfig
            {
                Mode = GameMode.OfflineFight,
                MapId = mapId,
                MatchDurationSeconds = 0, // Untimed practice
                KillTarget = 0,
                FriendlyFire = false,
                AllowRespawn = true,
                RandomSeed = 10101
            };
            CombatSimulation sim = new CombatSimulation(cfg);
            CombatActorState human = sim.SpawnActor(0, playerName, characterId, TeamId.Alpha, false, true, AiArchetype.Patrol, 0, true);
            // Spawn one passive target dummy and one patrol scout for practice.
            sim.SpawnActor(0, "Target Dummy", CharacterId.Riddhi, TeamId.Bravo, true, false, AiArchetype.Patrol, 120, true);
            sim.StartMatch();
            return new OfflineSession(sim, human, null, true);
        }

        public void SubmitLocalInput(PlayerInputFrame frame)
        {
            _queuedInput = frame;
            _hasQueuedInput = true;
        }

        public void Tick(float dt)
        {
            if (!_hasQueuedInput)
            {
                _queuedInput = new PlayerInputFrame();
            }

            if (FightRunner != null)
            {
                FightRunner.Step(dt, _queuedInput);
            }
            else
            {
                _sim.SubmitValidatedInput(_localActor.ActorId, _queuedInput);
                _sim.Step(dt);
            }

            _hasQueuedInput = false;
        }

        public void RequestPause(bool paused)
        {
            _sim.SetPaused(paused);
        }

        public void LeaveSession()
        {
            _sim.ForceEndMatch();
        }

        public MatchResultSummary GetResults()
        {
            return _sim.BuildResultSummary();
        }
    }
}
