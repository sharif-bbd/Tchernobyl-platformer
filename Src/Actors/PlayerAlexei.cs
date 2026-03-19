using System;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Utils.State;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Actors;

public class PlayerAlexei : PlayerBase
{
    public override float GroundSpeed => 3f;
    public override float AirSpeed => 3.5f;
    public override float AirAcceleration => 0.5f;
    public override float JumpVelocity => -7f;
    public override int JumpBoostFrames => 5;
    public override int CoyoteFrames => 5;
    public override float Gravity => 0.8f;
    public override float MaxSpeedX => 5f;
    public override float MaxSpeedY => 10f;
    public override float Width => 16f;
    public override float Height => 32f;

    public override ColliderData ColliderDataFoot => new(ColliderData.ColliderFlags.Horizontal, 0, Height / 2, Width - 4);

    public override ColliderData ColliderDataWallL => new(ColliderData.ColliderFlags.Vertical, -Width / 2, 0, Height - 2);

    public override ColliderData ColliderDataWallR => new(ColliderData.ColliderFlags.Vertical, Width / 2, 0, Height - 2);

    public override ColliderData ColliderDataHead => new(ColliderData.ColliderFlags.Horizontal, 0, -Height / 2, Width - 6);
    public override Color Color => Color.CornflowerBlue;

    public override ControllerState CurrentInput => InputHandler.InputPlayerA;

    // Hook
    public readonly Hook Hook = new();

    // Grapple constants
    public float GrappleRange => 160f;
    public float GrappleSwingGravity => 0.6f;
    public float GrappleRayStep => 2f;

    public PlayerAlexei()
    {
        GameState.Instance.Alexei = this;
    }

    private void InputMovement()
    {
        float targetX = CurrentInput.LeftStick.X * AirSpeed;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
    }

    public override void Update()
    {
        // Enter aim state when right stick is pushed — from any state except already aiming
        if (!StateMgr.IsState<StateAim>() &&
            CurrentInput.RightStick.LengthSquared() >= 0.25f)
        {
            if (Hook.IsAttached)
                Hook.Detach();
            StateMgr.ChangeState<StateAim>();
        }

        base.Update();
    }

    public override void Draw()
    {
        base.Draw();

        // Draw aim line while aiming (inverted / slingshot direction)
        if (StateMgr.IsState<StateAim>())
        {
            var sb = ActorGraphics.Instance.SpriteBatch;
            Vector2 dir = new(-CurrentInput.RightStick.X, CurrentInput.RightStick.Y);
            sb.DrawLine(Pos, Pos + dir * GrappleRange, Color.LightGray, 1.2f);
        }

        if (Hook.IsAttached)
        {
            var sb = ActorGraphics.Instance.SpriteBatch;
            var anchors = Hook.Anchors;

            // Draw each rope segment
            for (int i = 0; i < anchors.Count - 1; i++)
                sb.DrawLine(anchors[i], anchors[i + 1], Color.LightGray, 2f);

            // Last segment: final anchor to player
            sb.DrawLine(anchors[^1], Pos, Color.LightGray, 2f);

            // Draw grapple point marker
            sb.FillRectangle(anchors[0].X - 3, anchors[0].Y - 3, 6, 6, Color.White);
        }
    }

    private bool TryFindGrappleTarget(Vector2 aimDir, out Vector2 target)
    {
        target = Vector2.Zero;
        float len = aimDir.Length();
        if (len < 0.1f)
            return false;

        aimDir /= len;
        var collisions = GameState.Instance.ActiveLevel.GetCollision();

        for (float dist = GrappleRayStep; dist <= GrappleRange; dist += GrappleRayStep)
        {
            Vector2 point = Pos + aimDir * dist;
            foreach (var rect in collisions)
            {
                if (rect.Contains(point) != ContainmentType.Disjoint)
                {
                    target = Pos + aimDir * (dist - GrappleRayStep);
                    return true;
                }
            }
        }
        return false;
    }

    public class StateAim : StateImpl<PlayerAlexei>
    {
        private Vector2 lastExtreme;

        public override void EnterState(PlayerAlexei a)
        {
            lastExtreme = Vector2.Zero;
        }

        public override void Update(PlayerAlexei a)
        {
            // Normal movement + physics while aiming
            a.InputMovement();
            a.CommonAir();
            a.MoveAndCollide();

            // Track extreme stick direction
            if (a.CurrentInput.RightStick.LengthSquared() >= 0.81f)
            {
                lastExtreme = a.CurrentInput.RightStick;
                lastExtreme.Normalize();
            }

            // Release stick: fire grapple in inverted direction (slingshot)
            if (a.CurrentInput.RightStick.LengthSquared() <= 0.01f)
            {
                Vector2 aimDir = new(-lastExtreme.X, lastExtreme.Y);

                if (lastExtreme != Vector2.Zero && a.TryFindGrappleTarget(aimDir, out Vector2 target))
                {
                    a.Hook.Attach(target, a.Pos);
                    a.StateMgr.ChangeState<StateGrapple>();
                }
                else if (a.OnGround)
                    a.StateMgr.ChangeState<StateWalk>();
                else
                    a.StateMgr.ChangeState<StateFall>();
                return;
            }
        }

        public override void ExitState(PlayerAlexei a) { }
    }

    public class StateGrapple : StateImpl<PlayerAlexei>
    {
        public override void EnterState(PlayerAlexei a)
        {
            a.OnGround = false;
            a.Coyote = 0;
        }

        public override void Update(PlayerAlexei a)
        {
            // Jump off grapple with a boost
            if (a.CurrentInput.GetFresh(InputAction.Jump))
            {
                a.Hook.Detach();
                a.StateMgr.ChangeState<StateFall>();
                return;
            }

            // Apply gravity
            a.Vel.Y += a.GrappleSwingGravity;

            a.MoveAndCollide();

            // Rope physics: wrap/unwrap around tile corners + pendulum constraint
            var tiles = GameState.Instance.ActiveLevel.GetCollision();
            a.Hook.Update(ref a.Pos, ref a.Vel, tiles);

            if (a.OnGround)
            {
                a.Hook.Detach();
                a.StateMgr.ChangeState<StateWalk>();
            }
        }

        public override void ExitState(PlayerAlexei a)
        {
            a.Hook.Detach();
        }
    }
}
