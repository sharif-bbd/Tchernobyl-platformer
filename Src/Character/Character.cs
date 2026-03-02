using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using Gamelab.Level;

namespace Gamelab.Character;

public abstract class Character
{
    public RectangleF Rect;
    public Vector2 Vel;
    public bool OnGround;
    public int JumpBoostFramesLeft;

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
    public abstract Color GroundColor { get; }
    public abstract Color AirColor { get; }

    public void Update(Vector2 moveInput, bool jumpPressed, Level.Level level)
    {
        if (OnGround)
        {
            if (jumpPressed)
            {
                Vel.Y = JumpVelocity;
                OnGround = false;
                JumpBoostFramesLeft = JumpBoostFrames;
            }

            Vel.X = moveInput.X * GroundSpeed;
        }
        else
        {
            if (!jumpPressed)
            {
                JumpBoostFramesLeft = 0;
            }

            if (JumpBoostFramesLeft > 0)
            {
                Vel.Y = JumpVelocity;
                JumpBoostFramesLeft--;
            }
            else
            {
                if (Vel.Y < MaxSpeedY)
                {
                    Vel.Y += Gravity;
                }
            }

            float targetX = moveInput.X * AirSpeed;
            Vel.X = MoveToward(Vel.X, targetX, AirAcceleration);
        }

        Vel.X = Math.Clamp(Vel.X, -MaxSpeedX, MaxSpeedX);
        Vel.Y = Math.Clamp(Vel.Y, -MaxSpeedY, MaxSpeedY);

        Rect.X += Vel.X;
        ResolveCollisionX(level);

        Rect.Y += Vel.Y;
        ResolveCollisionY(level);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Color color = OnGround ? GroundColor : AirColor;
        spriteBatch.DrawRectangle(Rect, color);
    }

    public void ResetTo(Vector2 position)
    {
        Rect = new RectangleF(position.X, position.Y, Width, Height);
        Vel = Vector2.Zero;
        OnGround = false;
        JumpBoostFramesLeft = 0;
    }

    private void ResolveCollisionX(Level.Level level)
    {
        foreach (RectangleF platform in level.Platforms)
        {
            if (Rect.Intersects(platform))
            {
                if (Vel.X > 0)
                {
                    Rect.X = platform.Left - Rect.Width;
                }
                else if (Vel.X < 0)
                {
                    Rect.X = platform.Right;
                }

                Vel.X = 0;
            }
        }
    }

    private void ResolveCollisionY(Level.Level level)
    {
        OnGround = false;
        RectangleF feetCheck = new(Rect.X, Rect.Y + 1, Rect.Width, Rect.Height);
        foreach (RectangleF platform in level.Platforms)
        {
            if (Rect.Intersects(platform))
            {
                if (Vel.Y > 0)
                {
                    Rect.Y = platform.Top - Rect.Height;
                    OnGround = true;
                }
                else if (Vel.Y < 0)
                {
                    Rect.Y = platform.Bottom;
                }

                Vel.Y = 0;
            }
            else if (feetCheck.Intersects(platform))
            {
                OnGround = true;
            }
        }
    }

    private static float MoveToward(float current, float target, float step)
    {
        if (MathF.Abs(target - current) <= step)
            return target;
        return current + MathF.Sign(target - current) * step;
    }
}
