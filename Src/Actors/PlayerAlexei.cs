using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Utils.State;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using static Gamelab.Core.CollisionSensor;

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

    public override CollisionData DefaultCollision => new(
        new(ColliderFlags.Horizontal, DefaultCollisionTypes, 0, Height / 2, Width - 4),
        new(ColliderFlags.Vertical, DefaultCollisionTypes, -Width / 2, 0, Height - 2),
        new(ColliderFlags.Vertical, DefaultCollisionTypes, Width / 2, 0, Height - 2),
        new(ColliderFlags.Horizontal, DefaultCollisionTypes, 0, -Height / 2, Width - 6)
    );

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
        if (CurrentInput.RightStick.Length() >= 0.75f)
        {
            var hit = Hook.HitScan(new Vector2(-CurrentInput.RightStick.X, CurrentInput.RightStick.Y));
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

    public static readonly State<PlayerAlexei> StateAim = new();
    public static readonly State<PlayerAlexei> StateGrapple = new();

    private Vector2 lastExtreme;

    public void Enter_StateAim()
    {
        lastExtreme = Vector2.Zero;
    }

    public void Update_StateAim()
    {
        InputMovement();
        CommonAir();
        MoveAndCollide();

        if (CurrentInput.RightStick.LengthSquared() >= 0.75f)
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

    public void Exit_StateAim() { }

    public void Enter_StateGrapple()
    {
        OnGround = false;
        Coyote = 0;
    }

    public void Update_StateGrapple()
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

    public void Exit_StateGrapple()
    {
        Hook.Ungrapple();
    }
}
