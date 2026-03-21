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

    private uint TimeSinceAim = 100;
    private Vector2 AimDir;

    public PlayerAlexei()
    {
        GameState.Instance.Alexei = this;
    }

    public override void Update()
    {
        /*if (CurrentInput.RightStick.Length() >= 0.85f && )
        {
            TimeSinceAim = 0;
            AimDir = new(-CurrentInput.RightStick.X, CurrentInput.RightStick.Y);
        }
        else
        {
            TimeSinceAim++;
        }*/

        if (CurrentInput.RightStick.Length() >= 0.85f && CurrentInput.GetFresh(InputAction.Grapple))
        {
            Hook.Grapple(new Vector2(CurrentInput.RightStick.X, -CurrentInput.RightStick.Y));
            TimeSinceAim = 100;
        }


        if (Hook.Attached && CurrentInput.GetFresh(InputAction.Jump))
        {
            Hook.Ungrapple();
        }

        base.Update();

        if (Hook.Attached)
        {
            Hook.Update();
        }
    }

    public override void Draw()
    {
        if (CurrentInput.RightStick.Length() >= 0.75f)
        {
            var hit = Hook.HitScan(new Vector2(CurrentInput.RightStick.X, -CurrentInput.RightStick.Y));
            var sb = ActorGraphics.Instance.SpriteBatch;
            sb.DrawLine(Pos, hit.pos, Color.Gray, 2f);

            if (hit.hit)
            {
                sb.FillRectangle(hit.pos.X - 3, hit.pos.Y - 3, 6, 6, Color.Gray);
            }
        }

        base.Draw();
        Hook.Draw();
    }

    public override void Update_StateWalk()
    {
        if (!Hook.Attached) { base.Update_StateWalk(); return; }
        CommonAir();
        MoveAndCollide();
        if (!OnGround)
            StateMgr.ChangeState(StateFall);
        else if (CurrentInput.GetInt(InputAction.Jump) is > 0 and <= 3)
            StateMgr.ChangeState(StateJump);
    }

    public override void Update_StateFall()
    {
        if (!Hook.Attached) { base.Update_StateFall(); return; }
        if (Coyote > 0)
        {
            if (CurrentInput.GetFresh(InputAction.Jump))
            {
                StateMgr.ChangeState(StateJump);
                return;
            }
            Coyote--;
        }
        CommonAir();
        MoveAndCollide();
        if (OnGround)
            StateMgr.ChangeState(StateWalk);
    }

    public override void Update_StateJump()
    {
        if (!Hook.Attached) { base.Update_StateJump(); return; }
        if (!CurrentInput.GetBool(InputAction.Jump))
            JumpBoost = 0;
        if (JumpBoost > 0)
        {
            Vel.Y = JumpVelocity;
            JumpBoost--;
        }
        CommonAir();
        MoveAndCollide();
        if (OnGround)
            StateMgr.ChangeState(StateWalk);
    }
}
