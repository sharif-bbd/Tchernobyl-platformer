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

    public readonly Hook Hook = new();
    public float GrappleSwingGravity => 0.6f;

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
        if (!StateMgr.IsState<StateAim>() &&
            CurrentInput.RightStick.LengthSquared() >= 0.25f)
        {
            if (Hook.Attached)
                Hook.Ungrapple();
            StateMgr.ChangeState<StateAim>();
        }

        base.Update();
    }

    public override void Draw()
    {
        base.Draw();
        Hook.Draw();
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
            a.InputMovement();
            a.CommonAir();
            a.MoveAndCollide();

            if (a.CurrentInput.RightStick.LengthSquared() >= 0.81f)
            {
                lastExtreme = a.CurrentInput.RightStick;
                lastExtreme.Normalize();
            }

            if (a.CurrentInput.RightStick.LengthSquared() <= 0.01f)
            {
                Vector2 aimDir = new(-lastExtreme.X, lastExtreme.Y);

                if (lastExtreme != Vector2.Zero)
                {
                    a.Hook.Grapple(aimDir);
                    if (a.Hook.Attached)
                    {
                        a.StateMgr.ChangeState<StateGrapple>();
                        return;
                    }
                }

                if (a.OnGround)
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
            if (a.CurrentInput.GetFresh(InputAction.Jump))
            {
                a.Hook.Ungrapple();
                a.StateMgr.ChangeState<StateFall>();
                return;
            }

            a.Vel.Y += a.GrappleSwingGravity;
            a.MoveAndCollide();
            a.Hook.Update();

            if (a.OnGround)
            {
                a.Hook.Ungrapple();
                a.StateMgr.ChangeState<StateWalk>();
            }
        }

        public override void ExitState(PlayerAlexei a)
        {
            a.Hook.Ungrapple();
        }
    }
}
