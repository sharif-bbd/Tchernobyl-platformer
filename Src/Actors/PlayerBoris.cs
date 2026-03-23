using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Utils.State;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using static Gamelab.Core.CollisionSensor;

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
    public float ShovelRange => 20;
    public float ShovelRangeSq => ShovelRange * ShovelRange;
    public float HopVelocity => 100;

    public override CollisionData DefaultCollision => new(
        new(ColliderFlags.Horizontal, DefaultCollisionTypes, 0, Height / 2, Width - 4),
        new(ColliderFlags.Vertical, DefaultCollisionTypes, -Width / 2, 0, Height - 2),
        new(ColliderFlags.Vertical, DefaultCollisionTypes, Width / 2, 0, Height - 2),
        new(ColliderFlags.Horizontal, DefaultCollisionTypes, 0, -Height / 2, Width - 6)
    );

    public CollisionSensor ShovelHopSensor => new(
        ColliderFlags.Horizontal,
        [Level.CollisionType.Solid],
        0, Height / 2 + 12,
        5
    );

    public CollisionSensor ClimbSensorL => new(
        ColliderFlags.Vertical, [Level.CollisionType.Solid],
        -Width / 2, 0, 4
    );

    public CollisionSensor ClimbSensorR => new(
        ColliderFlags.Vertical, [Level.CollisionType.Solid],
        Width / 2, 0, 4
    );

    public override Color Color => Color.OrangeRed;

    public override ControllerState CurrentInput => InputHandler.InputPlayerB;

    public PlayerBoris()
    {
        GameState.Instance.Boris = this;
    }

    public void InputMovementLRGroundShovel()
    {
        float targetX = CurrentInput.LeftStick.X * GroundSpeed * 0.5f;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
        Vel.X = System.Math.Clamp(Vel.X, -MaxSpeedX, MaxSpeedX);
    }

    public override void Draw()
    {
        base.Draw();

        if (StateMgr.IsState(StateShovel))
        {
            var sb = ActorGraphics.Instance.SpriteBatch;
            Vector2 Dir = CurrentInput.RightStick;
            Dir.Y *= -1;
            sb.DrawLine(Pos, Pos + Dir * ShovelRange, Color.LightGray, 1.2f);
        }
        if (StateMgr.IsState(StateClimb))
        {

            var sb = ActorGraphics.Instance.SpriteBatch;
            sb.DrawLine(Pos, Pos + new Vector2(_climbWallSide*ShovelRange, 0), Color.LightGray, 2f);
        }
        if (StateMgr.IsState(StateShovelHop) || StateMgr.IsState(StateShovelHopJump))
        {
            var sb = ActorGraphics.Instance.SpriteBatch;
            sb.DrawLine(Pos, Pos + new Vector2(0, ShovelHopSensor.OffsetY), Color.LightGray, 2f);
        }

        if (GameState.Instance.DebugOptions.ActorCollisionDraw && (StateMgr.IsState(StateShovelHop) || StateMgr.IsState(StateShovelHopJump)))
        {
            BoundingBox2D? collTile = Collider.SensorCheck(ShovelHopSensor, Level.CollisionType.Solid);
            LineSegment2D line = ShovelHopSensor.GetLine(Pos);
            ActorGraphics.Instance.SpriteBatch.DrawLine(line.Start, line.End, collTile != null ? Color.Magenta : Color.Green);
        }
    }

    private void ShovelHopCheck()
    {
        if (CurrentInput.LeftStick.Y > 0.5)
        {
            StateMgr.ChangeState(StateShovelHop);
        }
    }

    protected override void ResolveY()
    {
        base.ResolveY();

        if (StateMgr.IsState(StateShovelHop) || StateMgr.IsState(StateShovelHopJump))
        {
            BoundingBox2D? collTile = Collider.SensorCheck(ShovelHopSensor, Level.CollisionType.Solid);
            if (collTile != null)
            {
                Pos.Y = collTile.Value.Min.Y - ShovelHopSensor.OffsetY;
                OnGround = true;
            }
        }
    }

    // Existing state overrides

    public override void Update_StateIdle()
    {
        base.Update_StateIdle();
        ShovelHopCheck();
    }

    public override void Update_StateWalk()
    {
        base.Update_StateWalk();
        if (CurrentInput.RightStick.LengthSquared() >= 0.25 && CurrentInput.RightStick.Y < 0)
        {
            StateMgr.ChangeState(StateShovel);
        }
        ShovelHopCheck();
    }

    private void ClimbCheck()
    {
        if(!CurrentInput.GetBool(InputAction.Stick)) return;

        bool wallL = Collider.SensorCheck(ClimbSensorL, Level.CollisionType.Solid) != null;
        bool wallR = Collider.SensorCheck(ClimbSensorR, Level.CollisionType.Solid) != null;

        if (wallL || wallR)
        {
            StateMgr.ChangeState(StateClimb);
        }
        
    }

    public override void Update_StateJump()
    {
        base.Update_StateJump();
        ClimbCheck();
        ShovelHopCheck();
    }

    public override void Update_StateFall()
    {
        base.Update_StateFall();
        ClimbCheck();
    }

    // New states

    public static readonly State<PlayerBoris> StateClimb = new();
    public static readonly State<PlayerBoris> StateShovel = new();
    public static readonly State<PlayerBoris> StateShovelHop = new();
    public static readonly State<PlayerBoris> StateShovelHopJump = new();


    public virtual void Enter_StateClimb() 
    { 
        Vel = Vector2.Zero;
        BaseVel = Vector2.Zero;
        OnGround = false;


        _climbWallSide = Collider.SensorCheck(ClimbSensorL, Level.CollisionType.Solid) != null ? -1 : 1;

    }


    public virtual void Update_StateClimb()
    {
        Vel = Vector2.Zero;
        BaseVel = Vector2.Zero;

        if (CurrentInput.GetInt(InputAction.Jump) is > 0 and <= 3)
        {
            Vel.X = _climbWallSide * -3f;
            StateMgr.ChangeState(StateJump);
            return;
        }

        if(!CurrentInput.GetBool(InputAction.Stick))
        {
            StateMgr.ChangeState(StateFall);
            return;    
        }


        bool stillOnWall = (_climbWallSide == -1 && Collider.SensorCheck(ClimbSensorL, Level.CollisionType.Solid) != null)
                            || (_climbWallSide == 1 && Collider.SensorCheck(ClimbSensorR, Level.CollisionType.Solid) != null);

        if(!stillOnWall)
        {
            StateMgr.ChangeState(StateFall);    
        }
    }

    public virtual void Exit_StateClimb() { }

    private Vector2 lastExtreme;
    private int _climbWallSide;
    public void Enter_StateShovel()
    {
        lastExtreme = Vector2.Zero;
    }

    public void Update_StateShovel()
    {
        InputMovementLRGroundShovel();
        CommonAir();
        MoveAndCollide();

        var a = GameState.Instance.Alexei;
        if (CurrentInput.RightStick.LengthSquared() >= 0.9)
        {
            lastExtreme = CurrentInput.RightStick;
            lastExtreme.Normalize();
        }

        // TODO: If this is only with regards to the shovel throw all good if this is for the hop we should change.
        if (CurrentInput.RightStick.Y > 0.1)
        {
            StateMgr.ChangeState(StateWalk);
        }

        if (CurrentInput.RightStick.LengthSquared() <= 0.01)
        {
            if ((Pos - a.Pos).LengthSquared() <= ShovelRangeSq)
            {
                Vector2 aimDir = lastExtreme;
                aimDir.X *= -1;
                if (a.StateMgr.IsState(StateFall) || a.StateMgr.IsState(StateJump))
                {
                    a.BaseVel += aimDir * ShovelVelAir;
                }
                else if (a.StateMgr.IsState(StateIdle) || a.StateMgr.IsState(StateWalk))
                {
                    a.BaseVel += aimDir * ShovelVel;
                }
            }
            StateMgr.ChangeState(StateWalk);
        }
    }

    public void Exit_StateShovel() { }



    public virtual void Enter_StateShovelHopJump()
    {
        OnGround = false;
        Coyote = 0;
        Vel.Y = JumpVelocity;
        JumpBoost = JumpBoostFrames / 20;
    }
    public virtual void Update_StateShovelHopJump()
    {
        if (!CurrentInput.GetBool(InputAction.Jump))
        {
            JumpBoost = 0;
        }
        if (JumpBoost > 0)
        {
            Vel.Y = JumpVelocity;
            JumpBoost--;
        }

        InputMovementLR();
        CommonAir();
        MoveAndCollide();

        if (OnGround)
        {
            StateMgr.ChangeState(StateShovelHop);
        }
    }
    public virtual void Exit_StateShovelHopJump() { }

    public virtual void Enter_StateShovelHop() { }

    public virtual void Update_StateShovelHop()
    {
        CommonAir();
        MoveAndCollide();

        if (OnGround)
        {
            Vel.X = 0;
            Vel.Y = 0;
        }
        if (CurrentInput.GetInt(InputAction.Jump) is > 0 and <= 3)
        {
            StateMgr.ChangeState(StateShovelHopJump);
        }
        else if (CurrentInput.LeftStick.Y < 0.1)
        {
            SetCollisionData(DefaultCollision);
            StateMgr.ChangeState(StateWalk);
        }
    }

    public virtual void Exit_StateShovelHop() { }
}
