using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Utils.State;
using Microsoft.Xna.Framework;

namespace Gamelab.Actors;

public class PlayerBoris : PlayerBase
{
    public override float GroundSpeed => 4f;
    public override float AirSpeed => 5f;
    public override float AirAcceleration => 0.5f;
    public override float JumpVelocity => -10f;
    public override int JumpBoostFrames => 8;
    public override int CoyoteFrames => 5;
    public override float Gravity => 1.2f;
    public override float MaxSpeedX => 5f;
    public override float MaxSpeedY => 10f;
    public override float Width => 25f;
    public override float Height => 40f;
    public float ShovelVel => 15;
    public float ShovelVelAir => 20;
    public float ShovelRangeSq => 20 * 20;

    public override ColliderData ColliderDataFoot => new(ColliderData.ColliderFlags.Horizontal, 0, Height / 2, Width - 4);

    public override ColliderData ColliderDataWallL => new(ColliderData.ColliderFlags.Vertical, -Width / 2, 0, Height - 2);

    public override ColliderData ColliderDataWallR => new(ColliderData.ColliderFlags.Vertical, Width / 2, 0, Height - 2);

    public override ColliderData ColliderDataHead => new(ColliderData.ColliderFlags.Horizontal, 0, -Height / 2, Width - 6);
    public override Color Color => Color.OrangeRed;

    public override ControllerState CurrentInput => InputHandler.InputPlayerB;

    public override void Update()
    {
        if (StateMgr.IsState<StateWalk>() && CurrentInput.RightStick.LengthSquared() >= 0.25 && CurrentInput.RightStick.Y < 0)
        {
            StateMgr.ChangeState<StateShovel>();
        }

        base.Update();

        Vector2 left = new Vector2(-1, 0);
        Vector2 right = new Vector2(1, 0);
        if (StateMgr.IsState<StateJump>() || StateMgr.IsState<StateFall>())
        {      
            if (base.Collider.IsWallCollisionL() && Vector2.Dot(CurrentInput.RightStick, left) >= 0.5)
            {
                StateMgr.ChangeState<StateClimb>();
            }
            if (base.Collider.IsWallCollisionR() && Vector2.Dot(CurrentInput.RightStick, right) >= 0.5)
            {
                StateMgr.ChangeState<StateClimb>();
            }
        }
    }

    public class StateClimb : StateImpl<PlayerBoris>
    {
        public override void EnterState(PlayerBoris b)
        {

        }

        public override void Update(PlayerBoris b)
        {
            if (b.CurrentInput.RightStick.LengthSquared() <= 0.01)
            {
                if (b.OnGround)
                {
                    b.StateMgr.ChangeState<StateWalk>();
                }
                else
                {
                    b.StateMgr.ChangeState<StateFall>();
                }
                return;
            }
        }

        public override void ExitState(PlayerBoris b)
        {

        }
    }

    public class StateShovel : StateImpl<PlayerBoris>
    {
        private Vector2 lastExtreme;
        public override void EnterState(PlayerBoris b)
        {
            lastExtreme = Vector2.Zero;
        }

        public override void Update(PlayerBoris b)
        {
            var a = PlayerBase.alexei;
            if (b.CurrentInput.RightStick.LengthSquared() >= 0.9)
            {
                lastExtreme = b.CurrentInput.RightStick;
                lastExtreme.Normalize();
            }

            if (b.CurrentInput.RightStick.Y > 0.1)
            {
                b.StateMgr.ChangeState<StateWalk>();
            }

            if (b.CurrentInput.RightStick.LengthSquared() <= 0.01)
            {
                if ((b.Pos - a.Pos).LengthSquared() <= b.ShovelRangeSq)
                { 
                    Vector2 aimDir = lastExtreme;
                    aimDir.X *= -1;
                    if (a.StateMgr.IsState<StateFall>() || a.StateMgr.IsState<StateJump>())
                    {
                        a.BaseVel += aimDir * b.ShovelVelAir;
                    }
                    else if (a.StateMgr.IsState<StateIdle>() || a.StateMgr.IsState<StateWalk>())
                    {
                        a.BaseVel += aimDir * b.ShovelVel;
                    }    
                }
                b.StateMgr.ChangeState<StateWalk>();
                return;
            }
        }

        public override void ExitState(PlayerBoris b) { }
    }

}
