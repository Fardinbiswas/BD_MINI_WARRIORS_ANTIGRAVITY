using System;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Maps;

namespace BDMiniWarriors.Domain.Characters
{
    public struct PlayerInputFrame
    {
        public uint Sequence;
        public float MoveX;        // -1..1
        public bool JumpHeld;
        public bool JumpPressed;
        public bool JetpackHeld;
        public bool DropThrough;
        public Vec2 AimDirection;  // Normalized or zero
        public bool FireHeld;
        public bool FirePressed;
        public bool ReloadPressed;
        public bool ThrowGrenadePressed;
        public int WeaponSwitchDelta; // -1, 0, +1
        public int RequestedWeaponSlot; // -1 for no change
    }

    public sealed class MotorState
    {
        public Vec2 Position;      // Bottom-center (feet)
        public Vec2 Velocity;
        public int Facing = 1;     // +1 right, -1 left
        public bool IsGrounded;
        public bool WasGrounded;
        public bool IsJetpackActive;
        public bool WasJetpackActive;
        public float JetpackFuel;
        public float JetpackMaxFuel;
        public float JetpackRegenCooldown;
        public float CoyoteTimer;
        public float JumpBufferTimer;
        public float TurnTimer;
        public float LandTimer;
        public float JetpackOffTimer;
        public float DropThroughTimer;
        public CharacterAnimState CurrentAnimState = CharacterAnimState.Idle;
    }

    /// <summary>Deterministic 2D platformer + jetpack controller shared by offline and host-authoritative LAN.</summary>
    public static class CharacterMotorSim
    {
        public static void Reset(MotorState motor, Vec2 spawnFeetPos, float maxFuel)
        {
            motor.Position = spawnFeetPos;
            motor.Velocity = Vec2.Zero;
            motor.Facing = 1;
            motor.IsGrounded = false;
            motor.WasGrounded = false;
            motor.IsJetpackActive = false;
            motor.WasJetpackActive = false;
            motor.JetpackMaxFuel = maxFuel > 0.1f ? maxFuel : 3.0f;
            motor.JetpackFuel = motor.JetpackMaxFuel;
            motor.JetpackRegenCooldown = 0f;
            motor.CoyoteTimer = 0f;
            motor.JumpBufferTimer = 0f;
            motor.TurnTimer = 0f;
            motor.LandTimer = 0f;
            motor.JetpackOffTimer = 0f;
            motor.DropThroughTimer = 0f;
            motor.CurrentAnimState = CharacterAnimState.Respawn;
        }

        public static RectF GetActorBounds(Vec2 feetPos)
        {
            return new RectF(
                feetPos.X - GameplayConstants.PlayerHalfWidth,
                feetPos.Y,
                GameplayConstants.PlayerHalfWidth * 2f,
                GameplayConstants.PlayerHeight
            );
        }

        public static void Step(
            MotorState motor,
            CharacterSpec spec,
            PlayerInputFrame input,
            MapSpec map,
            float dt,
            float matchTime,
            bool isShooting,
            bool isReloading,
            bool isHurt,
            bool isDead,
            bool isVictory)
        {
            if (isDead)
            {
                motor.Velocity = Vec2.Zero;
                motor.IsJetpackActive = false;
                motor.CurrentAnimState = CharacterAnimState.Death;
                return;
            }

            if (isVictory)
            {
                motor.Velocity.X = 0f;
                motor.IsJetpackActive = false;
                motor.CurrentAnimState = CharacterAnimState.Victory;
                return;
            }

            float moveX = MathHelpers.Clamp(input.MoveX, -1f, 1f);
            if (!MathHelpers.IsFinite(moveX)) moveX = 0f;

            // Facing & turn detection (aim overrides facing when actively aiming away).
            int prevFacing = motor.Facing;
            if (input.AimDirection.IsFinite && MathHelpers.Abs(input.AimDirection.X) > 0.2f)
            {
                motor.Facing = input.AimDirection.X >= 0f ? 1 : -1;
            }
            else if (MathHelpers.Abs(moveX) > 0.1f)
            {
                motor.Facing = moveX >= 0f ? 1 : -1;
            }
            if (prevFacing != motor.Facing && motor.IsGrounded)
            {
                motor.TurnTimer = 0.12f;
            }

            if (motor.TurnTimer > 0f) motor.TurnTimer -= dt;
            if (motor.LandTimer > 0f) motor.LandTimer -= dt;
            if (motor.JetpackOffTimer > 0f) motor.JetpackOffTimer -= dt;
            if (motor.DropThroughTimer > 0f) motor.DropThroughTimer -= dt;
            if (input.DropThrough && motor.IsGrounded) motor.DropThroughTimer = 0.22f;

            // Horizontal acceleration.
            float targetVx = moveX * spec.MoveSpeed;
            float accel = motor.IsGrounded
                ? (MathHelpers.Abs(targetVx) > 0.05f ? GameplayConstants.GroundAccel : GameplayConstants.GroundDecel)
                : (MathHelpers.Abs(targetVx) > 0.05f ? GameplayConstants.AirAccel : GameplayConstants.AirDecel);
            motor.Velocity.X = MathHelpers.MoveTowards(motor.Velocity.X, targetVx, accel * dt);

            // External forces from active map interactables (conveyor belts, wind gusts, jump pads).
            ApplyInteractableForces(motor, map, dt);

            // Coyote time & jump buffer.
            motor.WasGrounded = motor.IsGrounded;
            if (motor.IsGrounded)
            {
                motor.CoyoteTimer = GameplayConstants.CoyoteTimeSeconds;
            }
            else if (motor.CoyoteTimer > 0f)
            {
                motor.CoyoteTimer -= dt;
            }

            if (input.JumpPressed)
            {
                motor.JumpBufferTimer = GameplayConstants.JumpBufferSeconds;
            }
            else if (motor.JumpBufferTimer > 0f)
            {
                motor.JumpBufferTimer -= dt;
            }

            if (motor.JumpBufferTimer > 0f && motor.CoyoteTimer > 0f)
            {
                motor.Velocity.Y = spec.JumpForce;
                motor.IsGrounded = false;
                motor.CoyoteTimer = 0f;
                motor.JumpBufferTimer = 0f;
            }

            // Jetpack lift, drain, and delayed regeneration.
            motor.WasJetpackActive = motor.IsJetpackActive;
            if (input.JetpackHeld && motor.JetpackFuel > 0.02f)
            {
                motor.IsJetpackActive = true;
                motor.Velocity.Y += GameplayConstants.JetpackThrustAccel * dt;
                if (motor.Velocity.Y > GameplayConstants.JetpackMaxUpSpeed)
                {
                    motor.Velocity.Y = GameplayConstants.JetpackMaxUpSpeed;
                }
                motor.JetpackFuel = MathHelpers.Max(0f, motor.JetpackFuel - dt);
                motor.JetpackRegenCooldown = GameplayConstants.JetpackRegenDelaySec;
                motor.IsGrounded = false;
            }
            else
            {
                motor.IsJetpackActive = false;
                if (motor.WasJetpackActive)
                {
                    motor.JetpackOffTimer = 0.14f;
                }
                if (motor.JetpackRegenCooldown > 0f)
                {
                    motor.JetpackRegenCooldown -= dt;
                }
                else
                {
                    float regenRate = motor.IsGrounded
                        ? GameplayConstants.JetpackFuelRegenPerSec * 1.4f
                        : GameplayConstants.JetpackFuelRegenPerSec * 0.55f;
                    motor.JetpackFuel = MathHelpers.Min(motor.JetpackMaxFuel, motor.JetpackFuel + regenRate * dt);
                }
            }

            // Gravity.
            if (!motor.IsJetpackActive)
            {
                motor.Velocity.Y += GameplayConstants.Gravity * dt;
                if (motor.Velocity.Y < GameplayConstants.MaxFallSpeed)
                {
                    motor.Velocity.Y = GameplayConstants.MaxFallSpeed;
                }
            }

            // Integrate & resolve collisions against platforms and moving platforms.
            float prevBottom = motor.Position.Y;
            motor.Position.X += motor.Velocity.X * dt;
            ResolveHorizontalCollisions(motor, map);

            motor.Position.Y += motor.Velocity.Y * dt;
            motor.IsGrounded = false;
            ResolveVerticalCollisions(motor, map, prevBottom, matchTime, dt);

            // Clamp inside world bounds.
            float minX = map.WorldBounds.Left + GameplayConstants.PlayerHalfWidth;
            float maxX = map.WorldBounds.Right - GameplayConstants.PlayerHalfWidth;
            if (motor.Position.X < minX) { motor.Position.X = minX; if (motor.Velocity.X < 0f) motor.Velocity.X = 0f; }
            if (motor.Position.X > maxX) { motor.Position.X = maxX; if (motor.Velocity.X > 0f) motor.Velocity.X = 0f; }

            float maxY = map.WorldBounds.Top - GameplayConstants.PlayerHeight;
            if (motor.Position.Y > maxY) { motor.Position.Y = maxY; if (motor.Velocity.Y > 0f) motor.Velocity.Y = 0f; }
            if (motor.Position.Y < map.WorldBounds.Bottom)
            {
                motor.Position.Y = map.WorldBounds.Bottom;
                motor.Velocity.Y = 0f;
                motor.IsGrounded = true;
            }

            if (motor.IsGrounded && !motor.WasGrounded)
            {
                motor.LandTimer = 0.14f;
            }

            motor.CurrentAnimState = ResolveAnimState(motor, input, isShooting, isReloading, isHurt);
        }

        public static RectF EvaluateMovingPlatformBounds(MapInteractable interactable, float matchTime)
        {
            if (interactable.CycleSeconds <= 0.05f) return interactable.Bounds;
            float phase = (float)Math.Sin((matchTime / interactable.CycleSeconds) * Math.PI * 2.0) * 0.5f + 0.5f;
            return new RectF(
                interactable.Bounds.X + interactable.TravelOffset.X * phase,
                interactable.Bounds.Y + interactable.TravelOffset.Y * phase,
                interactable.Bounds.Width,
                interactable.Bounds.Height
            );
        }

        private static void ApplyInteractableForces(MotorState motor, MapSpec map, float dt)
        {
            if (map.Interactables == null) return;
            RectF actorRect = GetActorBounds(motor.Position);

            for (int i = 0; i < map.Interactables.Length; i++)
            {
                MapInteractable it = map.Interactables[i];
                if (it.Kind == InteractableKind.JumpPad)
                {
                    if (actorRect.Overlaps(it.Bounds) && motor.Velocity.Y <= 2.5f)
                    {
                        motor.Velocity.X += it.ForceVector.X;
                        motor.Velocity.Y = MathHelpers.Max(motor.Velocity.Y, it.ForceVector.Y);
                        motor.IsGrounded = false;
                    }
                }
                else if (it.Kind == InteractableKind.ConveyorBelt && motor.IsGrounded)
                {
                    RectF feetCheck = new RectF(actorRect.X, actorRect.Y - 0.12f, actorRect.Width, 0.25f);
                    if (feetCheck.Overlaps(it.Bounds))
                    {
                        motor.Position.X += it.ForceVector.X * dt;
                    }
                }
                else if (it.Kind == InteractableKind.WindGustZone)
                {
                    if (actorRect.Overlaps(it.Bounds))
                    {
                        motor.Velocity.X += it.ForceVector.X * dt;
                        motor.Velocity.Y += it.ForceVector.Y * dt;
                    }
                }
            }
        }

        private static void ResolveHorizontalCollisions(MotorState motor, MapSpec map)
        {
            if (map.Platforms == null) return;
            RectF actor = GetActorBounds(motor.Position);
            for (int i = 0; i < map.Platforms.Length; i++)
            {
                MapPlatform p = map.Platforms[i];
                if (p.Kind != PlatformKind.Solid) continue;
                if (!actor.Overlaps(p.Bounds)) continue;
                // Ignore grazing floor/ceiling contacts.
                if (actor.Bottom >= p.Bounds.Top - 0.08f || actor.Top <= p.Bounds.Bottom + 0.08f) continue;

                if (motor.Velocity.X > 0f)
                {
                    motor.Position.X = p.Bounds.Left - GameplayConstants.PlayerHalfWidth - 0.001f;
                }
                else if (motor.Velocity.X < 0f)
                {
                    motor.Position.X = p.Bounds.Right + GameplayConstants.PlayerHalfWidth + 0.001f;
                }
                motor.Velocity.X = 0f;
                actor = GetActorBounds(motor.Position);
            }
        }

        private static void ResolveVerticalCollisions(MotorState motor, MapSpec map, float prevBottom, float matchTime, float dt)
        {
            RectF actor = GetActorBounds(motor.Position);

            if (map.Platforms != null)
            {
                for (int i = 0; i < map.Platforms.Length; i++)
                {
                    MapPlatform p = map.Platforms[i];
                    if (actor.Right <= p.Bounds.Left + 0.02f || actor.Left >= p.Bounds.Right - 0.02f) continue;

                    if (p.Kind == PlatformKind.OneWay)
                    {
                        if (motor.DropThroughTimer > 0f) continue;
                        if (motor.Velocity.Y <= 0f && prevBottom >= p.Bounds.Top - 0.14f && actor.Bottom <= p.Bounds.Top)
                        {
                            motor.Position.Y = p.Bounds.Top;
                            motor.Velocity.Y = 0f;
                            motor.IsGrounded = true;
                            actor = GetActorBounds(motor.Position);
                        }
                    }
                    else
                    {
                        if (!actor.Overlaps(p.Bounds)) continue;
                        if (motor.Velocity.Y <= 0f && prevBottom >= p.Bounds.Top - 0.25f)
                        {
                            motor.Position.Y = p.Bounds.Top;
                            motor.Velocity.Y = 0f;
                            motor.IsGrounded = true;
                        }
                        else if (motor.Velocity.Y > 0f)
                        {
                            motor.Position.Y = p.Bounds.Bottom - GameplayConstants.PlayerHeight - 0.001f;
                            motor.Velocity.Y = 0f;
                        }
                        actor = GetActorBounds(motor.Position);
                    }
                }
            }

            if (map.Interactables != null)
            {
                for (int i = 0; i < map.Interactables.Length; i++)
                {
                    MapInteractable it = map.Interactables[i];
                    if (it.Kind != InteractableKind.MovingPlatform && !(it.Kind == InteractableKind.DestructibleCover && it.Health > 0)) continue;

                    RectF rect = it.Kind == InteractableKind.MovingPlatform
                        ? EvaluateMovingPlatformBounds(it, matchTime)
                        : it.Bounds;

                    if (actor.Right <= rect.Left + 0.02f || actor.Left >= rect.Right - 0.02f) continue;
                    if (motor.DropThroughTimer > 0f && it.Kind == InteractableKind.MovingPlatform) continue;

                    if (motor.Velocity.Y <= 0f && prevBottom >= rect.Top - 0.35f && actor.Bottom <= rect.Top + 0.08f)
                    {
                        motor.Position.Y = rect.Top;
                        motor.Velocity.Y = 0f;
                        motor.IsGrounded = true;
                        if (it.Kind == InteractableKind.MovingPlatform && it.CycleSeconds > 0.05f)
                        {
                            float dPhase = (float)Math.Cos((matchTime / it.CycleSeconds) * Math.PI * 2.0) * (float)Math.PI / it.CycleSeconds;
                            motor.Position.X += it.TravelOffset.X * dPhase * dt;
                        }
                        actor = GetActorBounds(motor.Position);
                    }
                }
            }
        }

        private static CharacterAnimState ResolveAnimState(MotorState motor, PlayerInputFrame input, bool isShooting, bool isReloading, bool isHurt)
        {
            if (isHurt) return CharacterAnimState.Hurt;
            if (motor.IsJetpackActive) return CharacterAnimState.JetpackOn;
            if (motor.JetpackOffTimer > 0f && !motor.IsGrounded) return CharacterAnimState.JetpackOff;
            if (isShooting) return CharacterAnimState.Shoot;
            if (isReloading) return CharacterAnimState.Reload;
            if (!motor.IsGrounded)
            {
                return motor.Velocity.Y > 0.25f ? CharacterAnimState.Jump : CharacterAnimState.Fall;
            }
            if (motor.LandTimer > 0f) return CharacterAnimState.Land;
            if (motor.TurnTimer > 0f) return CharacterAnimState.Turn;
            if (MathHelpers.Abs(motor.Velocity.X) > 0.35f) return CharacterAnimState.Run;
            if (input.AimDirection.IsFinite && input.AimDirection.SqrMagnitude > 0.25f) return CharacterAnimState.Aim;
            return CharacterAnimState.Idle;
        }
    }
}
