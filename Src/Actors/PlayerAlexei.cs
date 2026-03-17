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

    public override ControllerState CurrentInput => InputHandler.Instance.State.InputPlayerA;

    public PlayerAlexei() : base()
    {
        PlayerBase.alexei = this;
    }

    // Grapple state
    public Vector2 GrappleTarget;
    public bool GrappleAttached;

    public float GrappleRopeLength;

    // Grapple constants
    public float GrappleRange => 160f;
    public float GrappleSwingGravity => 0.6f;
    public float GrappleRayStep => 2f;

    public override void Update()
    {
        if (!StateMgr.IsState<StateGrapple>() && CurrentInput.GetFresh(InputAction.Trigger))
        {
            Vector2 aimDir = new(CurrentInput.LeftStick.X, -CurrentInput.LeftStick.Y);
            if (aimDir.LengthSquared() >= 0.01f)
            {
                if (TryFindGrappleTarget(aimDir, out Vector2 target))
                {
                    GrappleTarget = target;
                    GrappleRopeLength = Vector2.Distance(Pos, target);
                    GrappleAttached = true;
                    StateMgr.ChangeState<StateGrapple>();
                }
            }
        }

        base.Update();
    }

    public override void Draw()
    {
        base.Draw();

        if (GrappleAttached)
        {
            ActorGraphics.Instance.SpriteBatch.DrawLine(
                Pos, GrappleTarget, Color.LightGray, 2f);
            ActorGraphics.Instance.SpriteBatch.FillRectangle(
                GrappleTarget.X - 3, GrappleTarget.Y - 3, 6, 6, Color.White);
        }
    }

    private bool TryFindGrappleTarget(Vector2 aimDir, out Vector2 target)
    {
        target = Vector2.Zero;
        float len = aimDir.Length();
        if (len < 0.1f)
            return false;

        aimDir /= len;
        var collisions = GameState.Instance.Level.GetCollision();

        for (float dist = GrappleRayStep; dist <= GrappleRange; dist += GrappleRayStep)
        {
            Vector2 point = Pos + aimDir * dist;
            foreach (var rect in collisions)
            {
                if (rect.Contains(point))
                {
                    target = Pos + aimDir * (dist - GrappleRayStep);
                    return true;
                }
            }
        }
        return false;
    }

    public class StateGrapple : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p)
        {
            p.OnGround = false;
            p.CoyoteFrames = 0;
        }

        public override void Update(PlayerBase p)
        {
            var a = (PlayerAlexei)p;

            // Release grapple
            if (!a.CurrentInput.GetBool(InputAction.Trigger))
            {
                a.GrappleAttached = false;
                a.StateMgr.ChangeState<StateFall>();
                return;
            }

            // Apply gravity
            a.Vel.Y += a.GrappleSwingGravity;

            // Update position
            a.Pos += a.Vel;

            // Enforce rope constraint
            Vector2 ropeVec = a.Pos - a.GrappleTarget;
            float dist = ropeVec.Length();

            if (dist > a.GrappleRopeLength && dist > 0f)
            {
                // Snap back to rope length
                Vector2 ropeDir = ropeVec / dist;
                a.Pos = a.GrappleTarget + ropeDir * a.GrappleRopeLength;

                // Remove radial velocity, keep tangential
                float radialSpeed = Vector2.Dot(a.Vel, ropeDir);
                if (radialSpeed > 0f)
                    a.Vel -= ropeDir * radialSpeed;
            }

            a.HandleCollision();

            if (a.OnGround)
            {
                a.GrappleAttached = false;
                a.StateMgr.ChangeState<StateWalk>();
            }
        }

        public override void ExitState(PlayerBase p)
        {
            var a = (PlayerAlexei)p;
            a.GrappleAttached = false;
        }
    }
}
