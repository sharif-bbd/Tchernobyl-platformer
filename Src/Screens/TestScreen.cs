using System;
using System.Collections.Generic;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Gamelab.Character;
using Gamelab.Utils.Input;

namespace Gamelab.Screens;

public class TestScreen(GamelabGame game) : GamelabGameScreen(game)
{
    private Level.Level level;
    private Alexei alexei;
    private Boris boris;
    private IControlState controlA;
    private IControlState controlB;
    private Texture2D testTexture, castleTexture;
    private float testTime;

    public override void Initialize()
    {
        level = new Level.Level([
            new(50, 300, 540, 10),
            new(100, 250, 60, 10),
            new(200, 200, 60, 10),
            new(300, 150, 60, 10),
            new(400, 100, 60, 10),
        ]);

        alexei = new Alexei();
        alexei.ResetTo(new Vector2(320, 180));
        boris = new Boris();
        boris.ResetTo(new Vector2(320, 180));

        testTexture = Game.Content.Load<Texture2D>("Textures/test");
        castleTexture = Game.Content.Load<Texture2D>("Textures/castle");

        controlA = ControlStateFactory.Create(Game, PlayerIndex.One);
        controlB = ControlStateFactory.Create(Game, PlayerIndex.Two);

        base.Initialize();
    }

    protected override void Update(GameTime gameTime, KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)
    {
        if (keyboard.IsKeyDown(Keys.Escape))
        {
            Game.Exit();
        }

        controlA.UpdateState(keyboard, gamePads);
        controlB.UpdateState(keyboard, gamePads);

        UpdateCharacter(alexei, controlA);
        UpdateCharacter(boris, controlB);

        testTime += 1 / 60f;
    }

    private void UpdateCharacter(Character.Character character, IControlState control)
    {
        if (control.IsButtonDown(Buttons.X))
        {
            character.ResetTo(new Vector2(320, 180));
            return;
        }

        Vector2 moveInput = new(control.LeftThumbstick.X, 0);
        bool jumpPressed = control.IsButtonDown(Buttons.A);
        character.Update(moveInput, jumpPressed, level);
    }

    public override void Draw(GameTime gameTime)
    {
        // spriteBatch with ingame coordinates 640x360
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix(), samplerState: SamplerState.PointClamp);

        spriteBatch.Draw(castleTexture, new Vector2(), Color.Gray);

        float testX = 200 + MathF.Sin(testTime * 2f) * 80;
        float testY = 150 + MathF.Cos(testTime * 1.3f) * 50;
        spriteBatch.Draw(testTexture, new Vector2(testX, testY), Color.White);

        level.Draw(spriteBatch);
        alexei.Draw(spriteBatch);
        boris.Draw(spriteBatch);

        spriteBatch.End();

        // spriteBatch at native resolution
        spriteBatch.Begin();

        float scale = (float)GraphicsDevice.Viewport.Width / virtualScreenSize.X;
        SpriteFontBase font = Game.fontSystem.GetFont(10 * scale);
        float x = GraphicsDevice.Viewport.Width - 200 * scale;
        float y = 5 * scale;
        float lineHeight = 12 * scale;

        spriteBatch.DrawString(font, $"Alexei  vel: {alexei.Vel.X:F1}, {alexei.Vel.Y:F1}", new Vector2(x, y), Color.Yellow);
        y += lineHeight;
        spriteBatch.DrawString(font, $"Boris   vel: {boris.Vel.X:F1}, {boris.Vel.Y:F1}", new Vector2(x, y), Color.Green);
        y += lineHeight;
        if (gameTime.IsRunningSlowly)
        {
            spriteBatch.DrawString(font, "RUNNING SLOW", new Vector2(x, y), Color.Red);
        }

        spriteBatch.End();

        base.Draw(gameTime);
    }
}
