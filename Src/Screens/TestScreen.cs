using System.Collections.Generic;
using Microsoft.Xna.Framework;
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

        if (gameTime.IsRunningSlowly)
        {
            Game.logger.Error("running slow");
        }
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
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix());

        level.Draw(spriteBatch);
        alexei.Draw(spriteBatch);
        boris.Draw(spriteBatch);

        spriteBatch.End();

        base.Draw(gameTime);
    }
}
