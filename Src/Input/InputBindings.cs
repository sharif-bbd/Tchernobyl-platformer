using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Input;

public class InputBindings
{
    public Dictionary<InputAction, Buttons> GamePad { get; private set; } = new()
    {
        { InputAction.Reset, Buttons.Back },
        { InputAction.Pause, Buttons.Start },
        { InputAction.MoveLeft, Buttons.DPadLeft },
        { InputAction.MoveRight, Buttons.DPadRight },
        { InputAction.Jump, Buttons.A },
        { InputAction.Trigger, Buttons.RightTrigger },
        { InputAction.Equip, Buttons.X }
    };
    public Dictionary<InputAction, Keys> Keyboard0 { get; private set; } = new()
    {
        { InputAction.Reset, Keys.R },
        { InputAction.Pause, Keys.Escape },
        { InputAction.MoveLeft, Keys.A },
        { InputAction.MoveUp, Keys.W },
        { InputAction.MoveDown, Keys.S },
        { InputAction.MoveRight, Keys.D },
        { InputAction.Jump, Keys.Space },
        { InputAction.Trigger, Keys.LeftShift },
        { InputAction.Equip, Keys.X }
    };
    public Dictionary<InputAction, Keys> Keyboard1 { get; private set; } = new()
    {
        { InputAction.Reset, Keys.R },
        { InputAction.Pause, Keys.Escape },
        { InputAction.MoveLeft, Keys.Left },
        { InputAction.MoveRight, Keys.Right },
        { InputAction.MoveUp, Keys.Up },
        { InputAction.MoveDown, Keys.Down },
        { InputAction.Jump, Keys.NumPad0 },
        { InputAction.Trigger, Keys.NumPad1 },
        { InputAction.Equip, Keys.NumPad2 }
    };
    public static InputBindings Instance { get; } = new();
}

