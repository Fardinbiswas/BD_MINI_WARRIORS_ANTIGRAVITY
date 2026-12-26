using System;
using System.Collections.Generic;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Weapons;

namespace BDMiniWarriors.Domain.Combat
{
    public interface IPoolable
    {
        bool IsActive { get; set; }
        void ResetForPool();
    }

    /// <summary>Zero-allocation generic object pool for projectiles, grenades, particles, and VFX events.</summary>
    public sealed class ObjectPool<T> where T : class, IPoolable, new()
    {
        private readonly T[] _items;
        public int Capacity { get { return _items.Length; } }

        public ObjectPool(int capacity)
        {
            _items = new T[capacity > 0 ? capacity : 16];
            for (int i = 0; i < _items.Length; i++)
            {
                _items[i] = new T();
                _items[i].IsActive = false;
            }
        }

        public T Acquire()
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (!_items[i].IsActive)
                {
                    _items[i].ResetForPool();
                    _items[i].IsActive = true;
                    return _items[i];
                }
            }
            return null;
        }

        public void Release(T item)
        {
            if (item == null) return;
            item.IsActive = false;
            item.ResetForPool();
        }

        public void ClearAll()
        {
            for (int i = 0; i < _items.Length; i++)
            {
                _items[i].IsActive = false;
                _items[i].ResetForPool();
            }
        }

        public T GetAt(int index)
        {
            return _items[index];
        }

        public int CountActive()
        {
            int count = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i].IsActive) count++;
            }
            return count;
        }
    }

    public sealed class CombatActorState
    {
        public int ActorId;
        public ulong ClientId;          // 0 for offline/bots
        public string DisplayName;
        public bool IsBot;
        public bool IsHost;
        public AiArchetype Archetype;
        public TeamId Team;
        public CharacterId CharacterId;
        public CharacterSpec Spec;
        public MotorState Motor = new MotorState();
        public WeaponLoadoutState Loadout = new WeaponLoadoutState();

        public int Health;
        public int MaxHealth;
        public bool IsDead;
        public float RespawnTimer;
        public float InvulnerableTimer;
        public float HurtTimer;
        public float ShootAnimTimer;
        public uint LastProcessedInputSeq;
        public float HazardTickTimer;

        // Match stats
        public int Kills;
        public int Deaths;
        public int Score;
        public int DamageDealt;
        public int ShotsFired;
        public int ShotsHit;
        public int MultiKillCount;
        public float LastKillTime = -100f;
        public bool CanRespawn = true;

        public float ComputeAccuracyPercent()
        {
            if (ShotsFired <= 0) return 0f;
            float pct = (ShotsHit * 100f) / ShotsFired;
            return MathHelpers.Clamp(pct, 0f, 100f);
        }
    }

    public sealed class ProjectileState : IPoolable
    {
        public bool IsActive { get; set; }
        public int Id;
        public int OwnerActorId;
        public TeamId OwnerTeam;
        public WeaponId WeaponId;
        public ProjectileKind Kind;
        public Vec2 Position;
        public Vec2 Velocity;
        public int Damage;
        public float DistanceTraveled;
        public float MaxRange;

        public void ResetForPool()
        {
            Id = 0;
            OwnerActorId = -1;
            OwnerTeam = TeamId.None;
            WeaponId = WeaponId.Pistol;
            Kind = ProjectileKind.StandardBullet;
            Position = Vec2.Zero;
            Velocity = Vec2.Zero;
            Damage = 0;
            DistanceTraveled = 0f;
            MaxRange = 0f;
        }
    }

    public sealed class GrenadeState : IPoolable
    {
        public bool IsActive { get; set; }
        public int Id;
        public int OwnerActorId;
        public TeamId OwnerTeam;
        public Vec2 Position;
        public Vec2 Velocity;
        public float FuseRemaining;
        public float BlastRadius;
        public int BlastDamage;
        public bool WarningIssued;

        public void ResetForPool()
        {
            Id = 0;
            OwnerActorId = -1;
            OwnerTeam = TeamId.None;
            Position = Vec2.Zero;
            Velocity = Vec2.Zero;
            FuseRemaining = 0f;
            BlastRadius = 0f;
            BlastDamage = 0;
            WarningIssued = false;
        }
    }

    public sealed class PickupRuntimeState
    {
        public string Id;
        public Vec2 Position;
        public PickupKind Kind;
        public WeaponId WeaponId;
        public float RespawnSeconds;
        public bool IsAvailable;
        public float RespawnTimer;
    }

    public sealed class InteractableRuntimeState
    {
        public int Index;
        public int RemainingHealth;
        public bool IsDestroyed;
    }

    public struct MatchCombatEvent
    {
        public enum EventKind
        {
            WeaponFired,
            ReloadStarted,
            OutOfAmmo,
            ProjectileHitActor,
            ProjectileHitWall,
            GrenadeThrown,
            GrenadeWarning,
            Explosion,
            ActorHurt,
            ActorKilled,
            ActorRespawned,
            PickupCollected,
            DoubleKill,
            MatchStarted,
            MatchEnded
        }

        public EventKind Kind;
        public int SourceActorId;
        public int TargetActorId;
        public WeaponId WeaponId;
        public Vec2 Position;
        public int Value;
        public VoiceLineId SuggestedVoiceLine;
    }

    public sealed class PlayerMatchResultEntry
    {
        public int ActorId;
        public string DisplayName;
        public bool IsBot;
        public CharacterId CharacterId;
        public TeamId Team;
        public int Kills;
        public int Deaths;
        public int Score;
        public float AccuracyPercent;
        public int XpEarned;
        public int CoinsEarned;
    }

    public sealed class MatchResultSummary
    {
        public GameMode Mode;
        public MapId MapId;
        public float DurationSeconds;
        public TeamId WinningTeam;
        public int WinningActorId;
        public List<PlayerMatchResultEntry> Standings = new List<PlayerMatchResultEntry>();
    }
}
