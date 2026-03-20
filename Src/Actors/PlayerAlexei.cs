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
        if (!StateMgr.IsState(StateAim) &&
            CurrentInput.RightStick.LengthSquared() >= 0.25f)
        {
            if (Hook.Attached)
                Hook.Ungrapple();
            StateMgr.ChangeState(StateAim);
        }

        base.Update();
    }

    public override void Draw()
    {
        base.Draw();
        Hook.Draw();
    }

    public static readonly State<PlayerAlexei> StateAim = new("Aim");
    public static readonly State<PlayerAlexei> StateGrapple = new("Grapple");

    private Vector2 lastExtreme;

    public void EnterState_Aim()
    {
        lastExtreme = Vector2.Zero;
    }

    public void Update_Aim()
    {
        InputMovement();
        CommonAir();
        MoveAndCollide();

        if (CurrentInput.RightStick.LengthSquared() >= 0.81f)
        {
            lastExtreme = CurrentInput.RightStick;
            lastExtreme.Normalize();
        }

        if (CurrentInput.RightStick.LengthSquared() <= 0.01f)
        {
            Vector2 aimDir = new(-lastExtreme.X, lastExtreme.Y);

            if (lastExtreme != Vector2.Zero)
            {
                Hook.Grapple(aimDir);
                if (Hook.Attached)
                {
                    StateMgr.ChangeState(StateGrapple);
                    return;
                }
            }

            if (OnGround)
                StateMgr.ChangeState(StateWalk);
            else
                StateMgr.ChangeState(StateFall);
            return;
        }
    }

    public void ExitState_Aim() { }

    public void EnterState_Grapple()
    {
        OnGround = false;
        Coyote = 0;
    }

    public void Update_Grapple()
    {
        if (CurrentInput.GetFresh(InputAction.Jump))
        {
            Hook.Ungrapple();
            StateMgr.ChangeState(StateFall);
            return;
        }

        Vel.Y += GrappleSwingGravity;
        MoveAndCollide();
        Hook.Update();

        if (OnGround)
        {
            Hook.Ungrapple();
            StateMgr.ChangeState(StateWalk);
        }
    }

    public void ExitState_Grapple()
    {
        Hook.Ungrapple();
    }
}
