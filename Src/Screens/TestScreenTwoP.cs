using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using Gamelab.Screens;

namespace Gamelab.Screens;

public class TestScreenTwoP(GamelabGame game) : GamelabGameScreen(game)
{
    private Texture2D pixel;
    private Character characterA;
    private Character characterB;
    private List<RectangleF> platforms;
    private List<(GamePadState, Character)> playerData;

    public override void Initialize()
    {
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData([Color.White]);

        
        characterA = new Character{rect = new RectangleF(320, 180, 10, 20)};
        characterB = new Character{rect = new RectangleF(320, 180, 10, 20)};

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

        for (int i = 0; i < 2; i++)
        {
            if (!gamePads.ContainsKey(i))
            {
                Game.logger.Error($"No controller {i}");
                return;
            }
        }

        GamePadState gamePadA = gamePads[0];
        GamePadState gamePadB = gamePads[1];
        playerData = [(gamePadA, characterA), (gamePadB, characterB)];
        
        foreach ((GamePadState gamePad, Character character) in playerData)
        {
            if (gamePad.Buttons.X == ButtonState.Pressed)
            {
                character.rect = new RectangleF(320, 180, 10, 20);
                character.vel = new Vector2();
            }

            // because of the fixed 60Hz timestemp, we dont work with any deltaTime's here
            if (character.onGround) // character on ground
            {
                // jump
                if (gamePad.Buttons.A == ButtonState.Pressed)
                {
                    character.vel.Y = -10;
                    character.onGround = false;
                    character.jumpBoostFrames = 8;
                }

                // instant acceleration on ground
                character.vel.X = gamePad.ThumbSticks.Left.X * 4;
            }
            else // character in air
            {
                // if player doesnt press jump, remove jump boost
                if (gamePad.Buttons.A != ButtonState.Pressed)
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
                float targetX = gamePad.ThumbSticks.Left.X * 5f; // max speed in air
                character.vel.X = MoveToward(character.vel.X, targetX, 0.5f);
            }

            // max speed clamp
            character.vel.X = Math.Clamp(character.vel.X, -5, 5);
            character.vel.Y = Math.Clamp(character.vel.Y, -10, 10);

            character.rect.X += character.vel.X;
            resolveCollisionX(character);

            character.rect.Y += character.vel.Y;
            resolveCollisionY(character);
        }


        if (gameTime.IsRunningSlowly) {
            Game.logger.Error("running slow");
        }
    }

    private static float MoveToward(float current, float target, float step)
    {
        if (MathF.Abs(target - current) <= step)
            return target;
        return current + MathF.Sign(target - current) * step;
    }

    private void resolveCollisionX(Character character)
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

    private void resolveCollisionY(Character character)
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

        if (characterA.onGround)
        {
            spriteBatch.DrawRectangle(characterA.rect, Color.Yellow);
        }
        else
        {
            spriteBatch.DrawRectangle(characterA.rect, Color.Red);
        }

        if (characterB.onGround)
        {
            spriteBatch.DrawRectangle(characterB.rect, Color.Green);
        }
        else
        {
            spriteBatch.DrawRectangle(characterB.rect, Color.Plum);
        }

        spriteBatch.End();

        base.Draw(gameTime);
    }
}
