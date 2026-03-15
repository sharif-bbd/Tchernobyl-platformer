using System;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Utils.State;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Actors;

public abstract class PlayerBase : ActorBase
{
    public readonly StateMgr<PlayerBase> StateMgr;

    public Collider Collider;
    public int JumpBoostFramesLeft;
    public abstract ControllerState CurrentInput { get; }

    // Status flags
    public bool OnGround;

    public abstract float GroundSpeed { get; }
    public abstract float AirSpeed { get; }
    public abstract float AirAcceleration { get; }
    public abstract float JumpVelocity { get; }
    public abstract int JumpBoostFrames { get; }
    public abstract float Gravity { get; }
    public abstract float MaxSpeedX { get; }
    public abstract float MaxSpeedY { get; }
    public abstract float Width { get; }
    public abstract float Height { get; }
    public abstract ColliderData ColliderDataFoot { get; }
    public abstract ColliderData ColliderDataWallL { get; }
    public abstract ColliderData ColliderDataWallR { get; }
    public abstract ColliderData ColliderDataHead { get; }
    public abstract Color Color { get; }

    public PlayerBase()
    {
        StateMgr = new(this);
        StateMgr.ChangeState<StateIdle>();
        Collider = new(
            this,
            ColliderDataFoot,
            ColliderDataWallL,
            ColliderDataWallR,
            ColliderDataHead
        );
    }

    public override void Update()
    {
        base.Update();
        StateMgr.Update();
    }

    public override void Draw()
    {
        base.Draw();
        ActorGraphics.Instance.SpriteBatch.FillRectangle(Pos.X, Pos.Y, Width, Height, Color);

        if (OnGround)
        {
            ActorGraphics.Instance.SpriteBatch.DrawLine(
                Pos.X - Width / 2, Pos.Y + Height / 2,
                Pos.X - Width / 2, Pos.Y + Height / 2,
                Color.Lime
            );
        }

        if (Program.IsDebugMode)
        {
            Collider.DebugRender();
        }
    }

    private void CommonAir()
    {
        if (Vel.Y < MaxSpeedY)
        {
            Vel.Y += Gravity;
        }

        if (Collider.IsGroundCollision())
        {
            Pos.Y = Collider.FloorCollisionY - Height;
            Vel.Y = 0f;
            StateMgr.ChangeState<StateWalk>();
        }

        if (Collider.IsHeadCollision())
        {
            Pos.Y = Collider.HeadCollisionY;
            Vel.Y = 0f;
        }

        if (Collider.IsWallCollisionL())
        {
            Pos.X = Collider.WallLCollisionX;
            Vel.X = 0f;
        }

        if (Collider.IsWallCollisionR())
        {
            Pos.X = Collider.WallRCollisionX - Width;
            Vel.X = 0f;
        }
    }

    private void InputMovementLR()
    {
        float targetX = CurrentInput.LeftStick.X * AirSpeed;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
    }

    private void UpdatePos()
    {
        Vel.X = Math.Clamp(Vel.X, -MaxSpeedX, MaxSpeedX);
        Vel.Y = Math.Clamp(Vel.Y, -MaxSpeedY, MaxSpeedY);

        Pos.X += Vel.X;
        Pos.Y += Vel.Y;
    }

    public class StateIdle : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p)
        {
            p.OnGround = true;
        }
        public override void Update(PlayerBase p)
        {
            if (!p.Collider.IsGroundCollision())
            {
                p.StateMgr.ChangeState<StateFall>();
            }
            else if (p.CurrentInput.Actions[InputAction.Jump])
            {
                p.StateMgr.ChangeState<StateJump>();
            }
            else if (p.CurrentInput.LeftStick.X != 0f)
            {
                p.StateMgr.ChangeState<StateWalk>();
            }
        }
        public override void ExitState(PlayerBase p) { }
    }

    public class StateJump : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p)
        {
            p.OnGround = false;
            p.Vel.Y = p.JumpVelocity;
            p.JumpBoostFramesLeft = p.JumpBoostFrames;
        }
        public override void Update(PlayerBase p)
        {
            if (!p.CurrentInput.Actions[InputAction.Jump])
            {
                p.JumpBoostFramesLeft = 0;
            }
            if (p.JumpBoostFramesLeft > 0)
            {
                p.Vel.Y = p.JumpVelocity;
                p.JumpBoostFramesLeft--;
            }

            p.InputMovementLR();
            p.UpdatePos();
            p.CommonAir();
        }
        public override void ExitState(PlayerBase p) { }
    }

    public class StateFall : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p)
        {
            p.OnGround = false;
        }
        public override void Update(PlayerBase p)
        {
            p.InputMovementLR();
            p.UpdatePos();
            p.CommonAir();
        }
        public override void ExitState(PlayerBase p) { }
    }

    public class StateWalk : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p)
        {
            p.OnGround = true;
        }
        public override void Update(PlayerBase p)
        {
            if (p.OnGround && p.CurrentInput.Actions[InputAction.Jump])
            {
                p.StateMgr.ChangeState<StateJump>();
            }

            if (Math.Abs(p.Vel.X) < 0.1f)
            {
                p.StateMgr.ChangeState<StateIdle>();
            }

            if (!p.Collider.IsGroundCollision())
            {
                p.StateMgr.ChangeState<StateFall>();
            }

            p.InputMovementLR();
            p.UpdatePos();

            if (p.Collider.IsWallCollisionL())
            {
                p.Pos.X = p.Collider.WallLCollisionX;
                p.Vel.X = 0f;
                p.StateMgr.ChangeState<StateIdle>();
            }
            else if (p.Collider.IsWallCollisionR())
            {
                p.Pos.X = p.Collider.WallRCollisionX - p.Width;
                p.Vel.X = 0f;
                p.StateMgr.ChangeState<StateIdle>();
            }

        }
        public override void ExitState(PlayerBase p) { }
    }

    public void ResetTo(Vector2 position)
    {
        Pos = position;
        Vel = Vector2.Zero;
        StateMgr.ChangeState<StateIdle>();
    }
}
