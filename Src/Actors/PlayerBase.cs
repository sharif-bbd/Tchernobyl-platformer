using System;
using FontStashSharp;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Utils;
using Gamelab.Utils.State;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Actors;

public abstract class PlayerBase : ActorBase
{
    public readonly StateMgr<PlayerBase> StateMgr;

    public Collider Collider;
    public int JumpBoost;
    public abstract int JumpBoostFrames { get; }
    public int Coyote;
    public abstract int CoyoteFrames { get; }
    public abstract ControllerState CurrentInput { get; }

    // Status flags
    public bool OnGround;

    public abstract float GroundSpeed { get; }
    public abstract float AirSpeed { get; }
    public abstract float AirAcceleration { get; }
    public abstract float JumpVelocity { get; }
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

            string info = "";
            info += $"State  [{StateMgr.CurrentStateName}]\n";
            info += $"Pos    [{Pos.X:F1},{Pos.Y:F1}]\n";
            info += $"Vel    [{Vel.X:F1},{Vel.Y:F1}]\n";
            info += $"Jboost [{JumpBoost}]\n";
            info += $"Coyote [{Coyote}]\n";

            SpriteFontBase font = FontManager.Get(10);
            Vector2 textPos = new(Pos.X + Width / 2 + 4, Pos.Y - Height / 2);
            ActorGraphics.Instance.SpriteBatch.DrawString(font, info, textPos, Color.White);
        }
    }

    protected void ResolveX()
    {
        Collider.WallLCollisionInfo = default;
        Collider.WallRCollisionInfo = default;

        foreach (RectangleF tile in GameState.Instance.Level.GetCollision())
        {
            var wallL = Collider.WallSensorL;
            if (tile.Intersects(wallL))
            {
                float shift = tile.Right - wallL.Right;
                if (!Collider.WallLCollisionInfo.WasCollided || shift > Collider.WallLCollisionInfo.ResolveShift)
                {
                    Collider.WallLCollisionInfo.ResolveShift = shift;
                    Collider.WallLCollisionInfo.WasCollided = true;
                }
            }

            var wallR = Collider.WallSensorR;
            if (tile.Intersects(wallR))
            {
                float shift = tile.Left - wallR.Left;
                if (!Collider.WallRCollisionInfo.WasCollided || shift < Collider.WallRCollisionInfo.ResolveShift)
                {
                    Collider.WallRCollisionInfo.ResolveShift = shift;
                    Collider.WallRCollisionInfo.WasCollided = true;
                }
            }
        }

        if (Collider.WallLCollisionInfo.WasCollided && Collider.WallRCollisionInfo.WasCollided)
        {
            // Crushed horizontally — don't resolve, something is wrong
            return;
        }

        if (Collider.WallLCollisionInfo.WasCollided)
        {
            Pos.X += Collider.WallLCollisionInfo.ResolveShift;
            Vel.X = 0f;
            BaseVel.X = 0f;
        }
        if (Collider.WallRCollisionInfo.WasCollided)
        {
            Pos.X += Collider.WallRCollisionInfo.ResolveShift;
            Vel.X = 0f;
            BaseVel.X = 0f;
        }
    }

    protected void ResolveY()
    {
        Collider.FootCollisionInfo = default;
        Collider.HeadCollisionInfo = default;

        foreach (RectangleF tile in GameState.Instance.Level.GetCollision())
        {
            var head = Collider.HeadSensor;
            if (tile.Intersects(head))
            {
                float shift = tile.Bottom - head.Bottom;
                if (!Collider.HeadCollisionInfo.WasCollided || shift > Collider.HeadCollisionInfo.ResolveShift)
                {
                    Collider.HeadCollisionInfo.ResolveShift = shift;
                    Collider.HeadCollisionInfo.WasCollided = true;
                }
            }

            var foot = Collider.FootSensor;
            if (tile.Intersects(foot))
            {
                float shift = tile.Top - foot.Top;
                if (!Collider.FootCollisionInfo.WasCollided || shift < Collider.FootCollisionInfo.ResolveShift)
                {
                    Collider.FootCollisionInfo.ResolveShift = shift;
                    Collider.FootCollisionInfo.WasCollided = true;
                }
            }
        }

        if (Collider.HeadCollisionInfo.WasCollided && Collider.FootCollisionInfo.WasCollided)
        {
            // Crushed vertically — don't resolve, something is wrong
            return;
        }

        if (Collider.HeadCollisionInfo.WasCollided)
        {
            Pos.Y += Collider.HeadCollisionInfo.ResolveShift;
            Vel.Y = 0f;
            BaseVel.Y = 0f;
        }
        if (Collider.FootCollisionInfo.WasCollided)
        {
            Pos.Y += Collider.FootCollisionInfo.ResolveShift;
            Vel.Y = 0f;
            BaseVel.Y = 0f;
            BaseVel.X = 0f;
            OnGround = true;
        }
    }

    protected void CommonAir()
    {
        Vel.Y += Gravity;
    }

    private void InputMovementLR()
    {
        float targetX = CurrentInput.LeftStick.X * AirSpeed;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
    }

    private void InputMovementLRGround()
    {
        float targetX = CurrentInput.LeftStick.X * GroundSpeed;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
        Vel.X = System.Math.Clamp(Vel.X, -MaxSpeedX, MaxSpeedX);
    }

    protected void MoveAndCollide()
    {
        OnGround = false;

        // Move X, resolve X
        float totalVelX = Vel.X + BaseVel.X;
        Pos.X += totalVelX;
        ResolveX();

        // Move Y, resolve Y
        float totalVelY = System.Math.Clamp(Vel.Y + BaseVel.Y, -MaxSpeedY, MaxSpeedY);
        Pos.Y += totalVelY;
        ResolveY();
    }

    public class StateIdle : StateImpl<PlayerBase>
    {
        public override void EnterState(PlayerBase p) { }
        public override void Update(PlayerBase p)
        {
            p.CommonAir();
            p.MoveAndCollide();

            if (!p.OnGround)
            {
                p.StateMgr.ChangeState<StateFall>();
            }
            else if (p.CurrentInput.GetInt(InputAction.Jump) is > 0 and <= 3)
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
            p.Coyote = 0;
            p.Vel.Y = p.JumpVelocity;
            p.JumpBoost = p.JumpBoostFrames;
        }
        public override void Update(PlayerBase p)
        {
            if (!p.CurrentInput.GetBool(InputAction.Jump))
            {
                p.JumpBoost = 0;
            }
            if (p.JumpBoost > 0)
            {
                p.Vel.Y = p.JumpVelocity;
                p.JumpBoost--;
            }

            p.InputMovementLR();
            p.CommonAir();
            p.MoveAndCollide();

            if (p.OnGround)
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
            p.Coyote = p.CoyoteFrames;
        }
        public override void Update(PlayerBase p)
        {
            if (p.Coyote > 0)
            {
                if (p.CurrentInput.GetFresh(InputAction.Jump))
                {
                    p.StateMgr.ChangeState<StateJump>();
                    return;
                }
                p.Coyote--;
            }

            p.InputMovementLR();
            p.CommonAir();
            p.MoveAndCollide();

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
            p.InputMovementLRGround();
            p.CommonAir();
            p.MoveAndCollide();

            if (!p.OnGround)
            {
                p.StateMgr.ChangeState<StateFall>();
            }
            else if (p.CurrentInput.GetInt(InputAction.Jump) is > 0 and <= 3)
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
