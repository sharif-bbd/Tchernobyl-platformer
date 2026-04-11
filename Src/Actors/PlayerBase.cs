using System.IO;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.CharacterRenderer;
using Gamelab.Utils.State;
using Hexa.NET.ImGui;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace Gamelab.Actors;

public abstract class PlayerBase : LevelActor
{
    public readonly StateMgr<PlayerBase> StateMgr;

    public Collider Collider;
    public int JumpBoost;
    public abstract int JumpBoostFrames { get; }
    public int Coyote;
    public abstract int CoyoteFrames { get; }
    public abstract ControllerState CurrentInput { get; }

    protected float SpeedSlowdown = 1f;
    protected float SpeedSlowdownAim = 0.02f;
    protected float SpeedSlowdownChange = 0.1f;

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
    public abstract CollisionData DefaultCollision { get; }
    public abstract Color Color { get; }

    protected abstract string ModelPath { get; }

    //SFX
    public static SoundEffect SoundJump;
    public static SoundEffect SoundWalk;
    protected float WalkSoundCoolDownStart = 7; //~ Distance until next footstep sound is played
    protected float WalkSoundCoolDown = 0;

    public CharacterRenderer.CharacterRenderer Renderer { get; private set; }

    public PlayerBase()
    {
        StateMgr = new(this);
        StateMgr.ChangeState(StateIdle);
        Collider = new(this, DefaultCollision);
        Renderer = new CharacterRenderer.CharacterRenderer("Models/" + Path.GetFileNameWithoutExtension(ModelPath));
    }

    public static void LoadSounds(ContentManager content)
    {
        SoundWalk = content.Load<SoundEffect>("Sound/Footstep");
        SoundJump = content.Load<SoundEffect>("Sound/ShovelHit");
    }

    protected void SetCollisionData(CollisionData data)
    {
        Collider.Data = data;
    }

    public override void Update()
    {
        base.Update();
        StateMgr.Update();

        if (Collider.CheckAcid())
        {
            GameState.Instance.died = true;
        }

        if (Pos.X < GameState.Instance.LevelCam.GetLeftBorder())
        {
            Pos.X = GameState.Instance.LevelCam.GetLeftBorder();
            Vel.X = 0;
            BaseVel.X = 0;
        }
        else if (Pos.X > GameState.Instance.LevelCam.GetRightBorder())
        {
            Pos.X = GameState.Instance.LevelCam.GetRightBorder();
            Vel.X = 0;
            BaseVel.X = 0;
        }

        Renderer.Update(StateMgr.CurrentState, Vel);
    }

    public override void Draw()
    {
        base.Draw();

        int px = (int)float.Round(Pos.X - CharacterRenderer.CharacterRenderer.TextureSize / 2f);
        int py = (int)float.Round(Pos.Y - CharacterRenderer.CharacterRenderer.TextureSize / 2f);
        Rectangle target = new(px, py, CharacterRenderer.CharacterRenderer.TextureSize, CharacterRenderer.CharacterRenderer.TextureSize);
        //ActorGraphics.Instance.SpriteBatch.Draw(Renderer.Texture, target, Color.White);

        if (GameState.Instance.DebugOptions.ActorCollisionDraw)
        {
            Collider.DebugRender();
        }
    }

    public override void ImGuiDebug()
    {
        base.ImGuiDebug();
        ImGui.Text($"State: {StateMgr.CurrentState.Name}");
        ImGui.Text($"SpeedSlowdown: {SpeedSlowdown:F2}");
        ImGui.Text($"Jboost: {JumpBoost}");
        ImGui.Text($"Coyote: {Coyote}");
    }

    protected void ResolveX()
    {
        Collider.CollisionCheckX();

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

    protected virtual void ResolveY()
    {
        Collider.CollisionCheckY();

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
        Vel.Y += Gravity * SpeedSlowdown;
    }

    protected void InputMovementLR()
    {
        float targetX = CurrentInput.LeftStick.X * AirSpeed;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
    }

    protected void InputMovementLRGround()
    {
        float targetX = CurrentInput.LeftStick.X * GroundSpeed;
        Vel.X = Utils.Math.Chase(Vel.X, targetX, AirAcceleration);
        Vel.X = System.Math.Clamp(Vel.X, -MaxSpeedX, MaxSpeedX);

        WalkSoundCoolDown -= System.Math.Abs(Vel.X / MaxSpeedX);
    }

    protected void MoveAndCollide()
    {
        OnGround = false;

        // Move X, resolve X
        float totalVelX = Vel.X + BaseVel.X;
        Pos.X += totalVelX * SpeedSlowdown;
        ResolveX();

        // Move Y, resolve Y
        float totalVelY = System.Math.Clamp(Vel.Y + BaseVel.Y, -MaxSpeedY, MaxSpeedY);
        Pos.Y += totalVelY * SpeedSlowdown;
        ResolveY();
    }

    public static readonly State<PlayerBase> StateIdle = new();
    public static readonly State<PlayerBase> StateJump = new();
    public static readonly State<PlayerBase> StateWalk = new();
    public static readonly State<PlayerBase> StateFall = new();

    public virtual void Enter_StateIdle() { }

    public virtual void Update_StateIdle()
    {
        CommonAir();
        MoveAndCollide();

        if (!OnGround)
        {
            StateMgr.ChangeState(StateFall);
        }
        else if (CurrentInput.GetInt(InputAction.Jump) is > 0 and <= 3)
        {
            StateMgr.ChangeState(StateJump);
        }
        else //if (CurrentInput.LeftStick.X != 0f)
        {
            StateMgr.ChangeState(StateWalk);
        }
    }

    public virtual void Exit_StateIdle() { }

    public virtual void Enter_StateJump()
    {
        OnGround = false;
        Coyote = 0;
        Vel.Y = JumpVelocity;
        JumpBoost = JumpBoostFrames;
        SoundJump.Play();
    }
    public virtual void Update_StateJump()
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
            StateMgr.ChangeState(StateWalk);
        }
    }
    public virtual void Exit_StateJump() { }

    public virtual void Enter_StateFall() { }

    public virtual void Update_StateFall()
    {
        if (Coyote > 0)
        {
            if (CurrentInput.GetFresh(InputAction.Jump))
            {
                StateMgr.ChangeState(StateJump);
                return;
            }
            Coyote--;
        }

        InputMovementLR();
        CommonAir();
        MoveAndCollide();

        if (OnGround)
        {
            StateMgr.ChangeState(StateWalk);
        }
    }

    public virtual void Exit_StateFall() { }

    public virtual void Enter_StateWalk()
    {
        WalkSoundCoolDown = 0;
    }
    public virtual void Update_StateWalk()
    {
        InputMovementLRGround();
        CommonAir();
        MoveAndCollide();
        if (WalkSoundCoolDown < 0)
        {
            SoundWalk.Play(0.5f, 0.0f, 0.0f); //half volume
            WalkSoundCoolDown = WalkSoundCoolDownStart;
        }

        if (!OnGround)
        {
            Coyote = CoyoteFrames;
            StateMgr.ChangeState(StateFall);
        }
        else if (CurrentInput.GetInt(InputAction.Jump) is > 0 and <= 3)
        {
            StateMgr.ChangeState(StateJump);
        }
    }
    public virtual void Exit_StateWalk() { }

    public void ResetTo(Vector2 position)
    {
        Pos = position;
        Vel = Vector2.Zero;
        BaseVel = Vector2.Zero;
        StateMgr.ChangeState(StateIdle);
    }
}
