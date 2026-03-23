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

    // Returns a normalized direction vector for aiming the grappling hook
    private Vector2? HookDir()
    {
        Vector2 dir;
        if (GameState.Instance.IsSlowdownGrappleMode)
        {
            dir = new(CurrentInput.LeftStick.X, -CurrentInput.LeftStick.Y);
        }
        else
        {
            dir = new(-CurrentInput.RightStick.X, CurrentInput.RightStick.Y);
        }
        if (dir.Length() < 0.5f) return null;
        dir.Normalize();
        return dir;
    }

    public readonly Hook Hook = new();
    public float GrappleSwingGravity => 0.6f;
    public int GrappleJumpBoostFrames => 2;

    public PlayerAlexei()
    {
        GameState.Instance.Alexei = this;
    }

    public override void Update()
    {
        bool changeToAim;
        if (GameState.Instance.IsSlowdownGrappleMode)
        {
            changeToAim = CurrentInput.GetFresh(InputAction.Trigger);
        }
        else
        {
            changeToAim = !StateMgr.IsState(StateAim) && CurrentInput.RightStick.LengthSquared() >= 0.25f;
        }
        if (changeToAim)
        {
            StateMgr.ChangeState(StateAim);
        }

        base.Update();
    }

    public override void Draw()
    {
        base.Draw();
        Hook.Draw();
        if (StateMgr.IsState(StateAim))
        {
            Vector2? aimDir = HookDir();
            if (aimDir != null)
            {
                var hit = Hook.HitScan(aimDir.Value);
                ActorGraphics.Instance.SpriteBatch.DrawLine(Pos, hit.pos, Color.Gray, 2f);
                if (hit.hit)
                {
                    ActorGraphics.Instance.SpriteBatch.FillRectangle(hit.pos.X - 3, hit.pos.Y - 3, 6, 6, Color.Gray);
                }
            }
        }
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
        if (GameState.Instance.IsSlowdownGrappleMode)
        {
            SpeedSlowdown = Utils.Math.Chase(SpeedSlowdown, SpeedSlowdownAim, SpeedSlowdownChange);
        }
        CommonAir();
        MoveAndCollide();

        if (GameState.Instance.IsSlowdownGrappleMode)
        {
            if (!CurrentInput.GetBool(InputAction.Trigger))
            {
                Vector2? hookDir = HookDir();
                if (hookDir != null)
                {
                    Hook.Grapple(hookDir.Value);
                    StateMgr.ChangeState(StateGrapple);
                }
                else
                {
                    StateMgr.ChangeState(OnGround ? StateFall : StateWalk);
                }
            }
        }
        else
        {
            if (CurrentInput.RightStick.LengthSquared() >= 0.75f)
            {
                lastExtreme = HookDir().Value;
            }

            if (CurrentInput.RightStick.LengthSquared() <= 0.01f)
            {
                if (lastExtreme != Vector2.Zero)
                {
                    Hook.Grapple(lastExtreme);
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
    }

    public void Exit_StateAim()
    {
        SpeedSlowdown = 1f;
    }

    public void Enter_StateGrapple()
    {
        OnGround = false;
        Coyote = 0;
    }

    public void Update_StateGrapple()
    {
        // Physics first — so Vel and collision info are current
        Vel.Y += GrappleSwingGravity;
        MoveAndCollide();
        Hook.Update();

        if (OnGround)
        {
            Hook.Ungrapple();
            StateMgr.ChangeState(StateWalk);
            return;
        }

        // Grapple jump: requires momentum + not against a wall
        if (CurrentInput.GetFresh(InputAction.Jump))
        {
            bool hasWall = Collider.WallLCollisionInfo.WasCollided
                        || Collider.WallRCollisionInfo.WasCollided;
            bool hasMomentum = Vel.LengthSquared() > 0.01f;

            if (hasMomentum && !hasWall)
            {
                // Dampen horizontal velocity with joystick:
                // If stick opposes Vel.X, reduce Vel.X toward zero but never reverse
                float stickX = CurrentInput.LeftStick.X;
                if (stickX != 0f && System.Math.Sign(stickX) != System.Math.Sign(Vel.X))
                {
                    float dampen = System.Math.Abs(stickX);
                    Vel.X *= (1f - dampen);
                }

                Hook.Ungrapple();
                Vel.Y = JumpVelocity;
                JumpBoost = GrappleJumpBoostFrames;
                StateMgr.ChangeState(StateJump);
                return;
            }

            // Conditions not met — dismount (fall) instead
            Hook.Ungrapple();
            StateMgr.ChangeState(StateFall);
        }
    }

    public void Exit_StateGrapple()
    {
        Hook.Ungrapple();
    }
}
