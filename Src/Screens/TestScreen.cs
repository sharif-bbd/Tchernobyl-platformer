using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;

namespace Gamelab.Screens;

class Character
{
    public RectangleF rect;
    public Vector2 vel;
    public bool onGround;
    public int jumpBoostFrames;
}

public class TestScreen(GamelabGame game) : GamelabGameScreen(game)
{
    private Texture2D pixel;
    private Character character;
    private List<RectangleF> platforms;

    public override void Initialize()
    {
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData([Color.White]);

        character = new Character
        {
            rect = new RectangleF(320, 180, 10, 20),
        };

        platforms = [
            new RectangleF(50, 300, 540, 10),
            new RectangleF(100, 250, 60, 10),
            new RectangleF(200, 200, 60, 10),
            new RectangleF(300, 150, 60, 10),
            new RectangleF(400, 100, 60, 10),
        ];

        base.Initialize();
    }

    protected override void Update(GameTime gameTime, KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)
    {
        if (keyboard.IsKeyDown(Keys.Escape))
        {
            Game.Exit();
        }

        if (!gamePads.ContainsKey(0))
        {
            Game.logger.Error("No controller 0");
            return;
        }

        GamePadState gamePadMain = gamePads[0];

        if (gamePadMain.Buttons.X == ButtonState.Pressed)
        {
            character.rect = new RectangleF(320, 180, 10, 20);
            character.vel = new Vector2();
        }

        Game.logger.Info($"gamepads = {gamePadMain.ThumbSticks.Left}");

        if (gameTime.IsRunningSlowly)
        {
            Game.logger.Error("running slow");
        }

        // because of the fixed 60Hz timestemp, we dont work with any deltaTime's here

        if (character.onGround) // character on ground
        {
            // jump
            if (gamePadMain.Buttons.A == ButtonState.Pressed)
            {
                character.vel.Y = -10;
                character.onGround = false;
                character.jumpBoostFrames = 8;
            }

            // instant acceleration on ground
            character.vel.X = gamePadMain.ThumbSticks.Left.X * 4;
        }
        else // character in air
        {
            // if player doesnt press jump, remove jump boost
            if (gamePadMain.Buttons.A != ButtonState.Pressed)
            {
                character.jumpBoostFrames = 0;
            }

            // handle Y velocity
            if (character.jumpBoostFrames > 0)
            {
                // apply jumpboost
                character.vel.Y = -10;
                character.jumpBoostFrames--;
            }
            else
            {
                // gravity
                if (character.vel.Y < 10)
                {
                    character.vel.Y += 1.2f;
                }
            }

            // handle X velocity
            float targetX = gamePadMain.ThumbSticks.Left.X * 5f; // max speed in air
            character.vel.X = MoveToward(character.vel.X, targetX, 0.5f);
        }

        // max speed clamp
        character.vel.X = Math.Clamp(character.vel.X, -5, 5);
        character.vel.Y = Math.Clamp(character.vel.Y, -10, 10);

        character.rect.X += character.vel.X;
        resolveCollisionX();

        character.rect.Y += character.vel.Y;
        resolveCollisionY();
    }

    private static float MoveToward(float current, float target, float step)
    {
        if (MathF.Abs(target - current) <= step)
            return target;
        return current + MathF.Sign(target - current) * step;
    }

    private void resolveCollisionX()
    {
        foreach (RectangleF rect in platforms)
        {
            if (character.rect.Intersects(rect))
            {
                if (character.vel.X > 0)
                {
                    character.rect.X = rect.Left - character.rect.Width;
                }
                else if (character.vel.X < 0)
                {
                    character.rect.X = rect.Right;
                }

                character.vel.X = 0;
            }
        }
    }

    private void resolveCollisionY()
    {
        character.onGround = false;
        RectangleF feetCheck = new(character.rect.X, character.rect.Y + 1, character.rect.Width, character.rect.Height);
        foreach (RectangleF rect in platforms)
        {
            if (character.rect.Intersects(rect))
            {
                if (character.vel.Y > 0)
                {
                    character.rect.Y = rect.Top - character.rect.Height;
                    character.onGround = true;
                }
                else if (character.vel.Y < 0)
                {
                    character.rect.Y = rect.Bottom;
                }

                character.vel.Y = 0;
            }
            else if (feetCheck.Intersects(rect))
            {
                character.onGround = true;
            }
        }
    }

    public override void Draw(GameTime gameTime)
    {
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix());

        foreach (Rectangle p in platforms)
        {
            spriteBatch.FillRectangle(p, Color.Blue);
        }

        if (character.onGround)
        {
            spriteBatch.DrawRectangle(character.rect, Color.Yellow);
        }
        else
        {
            spriteBatch.DrawRectangle(character.rect, Color.Red);
        }

        spriteBatch.End();

        base.Draw(gameTime);
    }
}
