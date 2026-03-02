using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Utils.Input;

public class KeyboardControlState : IControlState
{
    private KeyboardState state;
    private readonly PlayerIndex _player;

    public KeyboardControlState(KeyboardState state, PlayerIndex player)
    {
        _player = player;
        this.state = state;
    }

    public void UpdateState(KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)
    {
        state = keyboard;
    }

    public bool IsButtonDown(Buttons button)
        => Map(button);

    public bool IsButtonUp(Buttons button)
        => !Map(button);

    public Vector2 LeftThumbstick =>
        _player switch
        {
            PlayerIndex.Two => new Vector2(
                (state.IsKeyDown(Keys.D) ? 1 : 0) -
                (state.IsKeyDown(Keys.A) ? 1 : 0),
                (state.IsKeyDown(Keys.W) ? 1 : 0) -
                (state.IsKeyDown(Keys.S) ? 1 : 0)
            ),
            PlayerIndex.One => new Vector2(
                (state.IsKeyDown(Keys.Right) ? 1 : 0) -
                (state.IsKeyDown(Keys.Left) ? 1 : 0),
                (state.IsKeyDown(Keys.Up) ? 1 : 0) -
                (state.IsKeyDown(Keys.Down) ? 1 : 0)
            ),
            _ => Vector2.Zero
        };

    private bool Map(Buttons button)
    {
        return _player switch
        {
            PlayerIndex.Two => button switch
            {
                Buttons.A => state.IsKeyDown(Keys.Space),
                Buttons.X => state.IsKeyDown(Keys.R),
                Buttons.DPadLeft => state.IsKeyDown(Keys.A),
                Buttons.DPadRight => state.IsKeyDown(Keys.D),
                Buttons.DPadUp => state.IsKeyDown(Keys.W),
                Buttons.DPadDown => state.IsKeyDown(Keys.S),
                _ => false,
            },
            PlayerIndex.One => button switch
            {
                Buttons.A => state.IsKeyDown(Keys.RightControl),
                Buttons.X => state.IsKeyDown(Keys.Enter),
                Buttons.DPadLeft => state.IsKeyDown(Keys.Left),
                Buttons.DPadRight => state.IsKeyDown(Keys.Right),
                Buttons.DPadUp => state.IsKeyDown(Keys.Up),
                Buttons.DPadDown => state.IsKeyDown(Keys.Down),
                _ => false,
            },
            _ => false
        };
    }
}