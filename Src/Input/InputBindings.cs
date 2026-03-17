using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Input;

public class InputBindings
{
    public Dictionary<InputAction, Buttons> GamePad { get; private set; } = new()
    {
        { InputAction.Pause, Buttons.Start },
        { InputAction.MoveLeft, Buttons.DPadLeft },
        { InputAction.MoveRight, Buttons.DPadRight },
        { InputAction.Jump, Buttons.A },
        { InputAction.Trigger, Buttons.RightTrigger },
        { InputAction.Equip, Buttons.X },
        { InputAction.MenuUp, Buttons.DPadUp },
        { InputAction.MenuDown, Buttons.DPadDown },
        { InputAction.MenuSelect, Buttons.A },
        { InputAction.DebugReset, Buttons.Back },
        { InputAction.DebugSwapControls, Buttons.LeftShoulder }
    };
    public Dictionary<InputAction, Keys> Keyboard0 { get; private set; } = new()
    {
        { InputAction.Pause, Keys.Escape },
        { InputAction.MoveLeft, Keys.A },
        { InputAction.MoveRight, Keys.D },
        { InputAction.Jump, Keys.Space },
        { InputAction.Trigger, Keys.LeftShift },
        { InputAction.Equip, Keys.X },
        { InputAction.MenuUp, Keys.Up },
        { InputAction.MenuDown, Keys.Down },
        { InputAction.MenuSelect, Keys.Enter },
        { InputAction.DebugReset, Keys.R },
        { InputAction.DebugSwapControls, Keys.Tab }
    };
    public Dictionary<InputAction, Keys> Keyboard1 { get; private set; } = new()
    {
        { InputAction.Pause, Keys.Escape },
        { InputAction.MoveLeft, Keys.Left },
        { InputAction.MoveRight, Keys.Right },
        { InputAction.Jump, Keys.NumPad0 },
        { InputAction.Trigger, Keys.NumPad1 },
        { InputAction.Equip, Keys.NumPad2 },
        { InputAction.MenuUp, Keys.Up },
        { InputAction.MenuDown, Keys.Down },
        { InputAction.MenuSelect, Keys.Enter },
        { InputAction.DebugReset, Keys.R },
        { InputAction.DebugSwapControls, Keys.Tab }
    };
    public static InputBindings Instance { get; } = new();
}

