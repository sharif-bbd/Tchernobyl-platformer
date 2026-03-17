using System;
using FontStashSharp;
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
    public int CoyoteFrames;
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

    // Players
    public static PlayerAlexei alexei;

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
        ActorGraphics.Instance.SpriteBatch.FillRectangle(Pos.X - Width / 2, Pos.Y - Height / 2, Width, Height, Color);

        if (Program.IsDebugMode)
        {
            Collider.DebugRender();
            SpriteFontBase debugFont = GamelabGame.Instance.SpaceMonoRegular.GetFont(20);
            ActorGraphics.Instance.SpriteBatch.DrawString(debugFont,
                StateMgr.CurrentStateName,
                new Vector2(Pos.X, Pos.Y - Height),
                Color.White
            );
        }
    }

    protected void HandleCollision()
    {
        OnGround = false;

        if (Collider.IsHeadCollision())
        {
            Pos.Y += Collider.HeadCollisionInfo.ResolveShift;
            Vel.Y = 0f;
            BaseVel.Y = 0f;
        }
        else if (Collider.IsFootCollision())
        {
            Pos.Y += Collider.FootCollisionInfo.ResolveShift;
            Vel.Y = 0f;

            //Set to ground velocity - which is at the moment always 0
            BaseVel.Y = 0f;
            BaseVel.X = 0f;
            OnGround = true;
        }

        if (Collider.IsWallCollisionL())
        {
            Pos.X += Collider.WallLCollisionInfo.ResolveShift;
            Vel.X = 0f;
            BaseVel.X = 0f;
        }

        if (Collider.IsWallCollisionR())
        {
            Pos.X += Collider.WallRCollisionInfo.ResolveShift;
            Vel.X = 0f;
            BaseVel.X = 0f;
        }
    }

    private void CommonAir()
    {
        Vel.Y += Gravity;
    }

    private void InputMovementLR()
    {
        float targetX = CurrentInput.LeftStick.X * AirSpeed;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
    }

    private void UpdatePos()
    {
        Vector2 TotalVel = Vel + BaseVel;
        TotalVel.X = Math.Clamp(TotalVel.X, -MaxSpeedX, MaxSpeedX);
        TotalVel.Y = Math.Clamp(TotalVel.Y, -MaxSpeedY, MaxSpeedY);

        Pos.X += TotalVel.X;
        Pos.Y += TotalVel.Y;
    }

    public class StateIdle : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p) { }
        public override void Update(PlayerBase p)
        {
            p.CommonAir();
            p.UpdatePos();
            p.HandleCollision();

            if (!p.OnGround)
            {
                p.StateMgr.ChangeState<StateFall>();
            }
            else if (p.CurrentInput.GetUint(InputAction.Jump) is > 0 and <= 3)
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
            p.CoyoteFrames = 0;
            p.Vel.Y = p.JumpVelocity;
            p.JumpBoostFramesLeft = p.JumpBoostFrames;
        }
        public override void Update(PlayerBase p)
        {
            if (!p.CurrentInput.GetBool(InputAction.Jump))
            {
                p.JumpBoostFramesLeft = 0;
            }
            if (p.JumpBoostFramesLeft > 0)
            {
                p.Vel.Y = p.JumpVelocity;
                p.JumpBoostFramesLeft--;
            }

            p.InputMovementLR();
            p.CommonAir();
            p.UpdatePos();
            p.HandleCollision();

            if (p.Collider.FootCollisionInfo.WasCollided)
            {
                p.StateMgr.ChangeState<StateWalk>();
            }
        }
        public override void ExitState(PlayerBase p) { }
    }

    public class StateFall : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p)
        {
            p.CoyoteFrames = 5;
        }
        public override void Update(PlayerBase p)
        {

            if (p.CoyoteFrames > 0)
            {
                if (p.CurrentInput.GetFresh(InputAction.Jump))
                {
                    p.StateMgr.ChangeState<StateJump>();
                }
                p.CoyoteFrames--;
            }

            p.InputMovementLR();
            p.CommonAir();
            p.UpdatePos();
            p.HandleCollision();

            if (p.OnGround)
            {
                p.StateMgr.ChangeState<StateWalk>();
            }
        }
        public override void ExitState(PlayerBase p) { }
    }

    public class StateWalk : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p) { }
        public override void Update(PlayerBase p)
        {
            p.InputMovementLR();
            p.CommonAir();
            p.UpdatePos();
            p.HandleCollision();

            if (!p.OnGround)
            {
                p.StateMgr.ChangeState<StateFall>();
            }
            else if (p.CurrentInput.GetUint(InputAction.Jump) is > 0 and <= 3)
            {
                p.StateMgr.ChangeState<StateJump>();
            }
        }
        public override void ExitState(PlayerBase p) { }
    }

    public void ResetTo(Vector2 position)
    {
        Pos = position;
        Vel = Vector2.Zero;
        BaseVel = Vector2.Zero;
        StateMgr.ChangeState<StateIdle>();
    }
}
