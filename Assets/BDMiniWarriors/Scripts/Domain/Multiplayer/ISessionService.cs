using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;

namespace BDMiniWarriors.Domain.Multiplayer
{
    /// <summary>Transport-agnostic session contract implemented by OfflineSession and LanSession.</summary>
    public interface ISessionService
    {
        GameMode Mode { get; }
        MatchState State { get; }
        CombatSimulation Simulation { get; }
        int LocalActorId { get; }
        bool IsHostAuthority { get; }

        void SubmitLocalInput(PlayerInputFrame frame);
        void Tick(float dt);
        void RequestPause(bool paused);
        void LeaveSession();
        MatchResultSummary GetResults();
    }
}
